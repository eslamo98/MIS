using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MIS.Application.DTOs.Auth;
using MIS.Application.Interfaces;
using MIS.Application.Interfaces.Services;
using MIS.Common.Exceptions;
using MIS.Common.Interfaces;
using MIS.Common.Models;
using MIS.Common.Services;
using MIS.Common.Settings;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Auth.Commands
{
    /// <summary>
    /// Login Command
    /// </summary>
    public class LoginCommand : IRequest<ApiResponse<AuthenticationResponseDto>>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string IpAddress { get; set; }
    }

    // 1-Revoke All Strategy
    /// <summary>
    /// Login Command Handler
    /// </summary>
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<AuthenticationResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly JwtSettings _jwtSettings;

        public LoginCommandHandler(
            IUnitOfWork unitOfWork,
            IJwtService jwtService,
            IPasswordHasherService passwordHasher,
            IOptions<JwtSettings> jwtSettings)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<ApiResponse<AuthenticationResponseDto>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            // ------------------------------------------------------------------
            // PHASE 1: Validate credentials — read-only, no transaction needed
            // ------------------------------------------------------------------

            var user = await _unitOfWork.Repository<User>()
                .FirstOrDefaultAsync(u => u.UserName == request.Username
                                       || u.Email == request.Username);

            if (user == null)
                throw new InvalidCredentialsException();

            if (!_passwordHasher.VerifyPassword(request.Password, user.HashPassword))
                throw new InvalidCredentialsException();

            if (!user.IsActive)
                throw new UserInactiveException(user.UserName);

            // Get user roles
            var userRoles = await _unitOfWork.GetContext()
                .Set<UserRole>()
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => new { ur.Role.Name, ur.RoleId, ur.UserId })
                .ToListAsync(cancellationToken);

            var userRolesNames = userRoles.Select(ur => ur.Name).ToList();
            // Get role-based permissions
            //var roleIds = await _unitOfWork.GetContext()
            //    .Set<UserRole>()
            //    .Where(ur => ur.UserId == user.Id)
            //    .Select(ur => ur.RoleId)
            //    .ToListAsync(cancellationToken);

            var roleIds = userRoles.Select(ur => ur.RoleId);

            var rolePermissions = await _unitOfWork.GetContext()
                .Set<RolePermission>()
                .Include(rp => rp.Permission)
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(rp => rp.Permission.Code)
                .ToListAsync(cancellationToken);

            var directPermissions = await _unitOfWork.GetContext()
                .Set<UserPermission>()
                .Include(up => up.Permission)
                .Where(up => up.UserId == user.Id)
                .Select(up => up.Permission.Code)
                .ToListAsync(cancellationToken);

            var permissions = rolePermissions
                .Union(directPermissions)
                .Distinct()
                .ToList();

            // ------------------------------------------------------------------
            // PHASE 2: Generate tokens in memory — no DB calls needed
            // ------------------------------------------------------------------

            var accessToken = _jwtService.GenerateAccessToken(user, userRolesNames, permissions);
            var refreshTokenString = _jwtService.GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

            // ------------------------------------------------------------------
            // PHASE 3: Atomic write — revoke old tokens + save new one + update
            //          user in a single transaction so the DB is never left in
            //          a state where ZERO valid tokens exist for this user
            // ------------------------------------------------------------------

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // --------------------------------------------------------------
                // Step 1 — Revoke all existing active refresh tokens.
                //
                //          WHY: prevents a stolen token from the previous session
                //               (e.g. the one issued at register) from being reused.
                //
                //          A token is "active" when it is:
                //            - not yet revoked  (!IsRevoked)
                //            - not yet expired  (ExpiresAt > now)
                // --------------------------------------------------------------

                var activeTokens = await _unitOfWork.GetContext()
                    .Set<RefreshToken>()
                    .Where(rt => rt.UserId == user.Id
                              && !rt.IsRevoked
                              && rt.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync(cancellationToken);

                foreach (var token in activeTokens)
                {
                    token.IsRevoked = true;
                    token.RevokedAt = DateTime.UtcNow;
                    token.RevokedByIp = request.IpAddress;
                }

                // --------------------------------------------------------------
                // Step 2 — Persist the brand-new refresh token
                // --------------------------------------------------------------

                var newRefreshToken = new RefreshToken
                {
                    UserId = user.Id,
                    Token = refreshTokenString,
                    ExpiresAt = refreshTokenExpiration,
                    CreatedAt = DateTime.UtcNow,
                    CreatedByIp = request.IpAddress,
                    IsRevoked = false
                };

                await _unitOfWork.Repository<RefreshToken>().AddAsync(newRefreshToken);

                // --------------------------------------------------------------
                // Step 3 — Update last login timestamp on the user row
                // --------------------------------------------------------------

                user.LastLogin = DateTime.UtcNow;
                await _unitOfWork.Repository<User>().UpdateAsync(user);

                // --------------------------------------------------------------
                // Step 4 — Commit atomically
                //          CommitTransactionAsync calls SaveChangesAsync first,
                //          so revoked tokens + new token + LastLogin are all
                //          flushed in a single DB commit
                // --------------------------------------------------------------

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                // Nothing partial is written — old tokens stay valid,
                // new token is discarded, LastLogin is unchanged
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            // ------------------------------------------------------------------
            // PHASE 4: Build response — always after a successful commit
            // ------------------------------------------------------------------

            var response = new AuthenticationResponseDto
            {
                UserId = user.Id,
                Username = user.UserName,
                Email = user.Email,
                Nickname = user.Nickname,
                AccessToken = accessToken,
                RefreshToken = refreshTokenString,
                AccessTokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                RefreshTokenExpiration = refreshTokenExpiration,
                Roles = userRolesNames,
                Permissions = permissions
            };

            return ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, "Login successful");
        }
    }
}