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
using MIS.Domain.Common;
using MIS.Domain.Entities;
using MIS.Infrastructure.Specifications.UserSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Auth.Commands
{
    // =========================================================================
    // COMMAND
    // =========================================================================

    public class RegisterCommand : IRequest<ApiResponse<AuthenticationResponseDto>>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public string Nickname { get; set; }
        public string IpAddress { get; set; }
    }

    // =========================================================================
    // HANDLER
    // =========================================================================

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<AuthenticationResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly JwtSettings _jwtSettings;

        public RegisterCommandHandler(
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
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            // ------------------------------------------------------------------
            // PHASE 1: Validate & read-only checks BEFORE opening a transaction
            //          No DB writes yet — fail fast and cheap
            // ------------------------------------------------------------------

            if (request.Password != request.ConfirmPassword)
                throw new ValidationException("ConfirmPassword", "Passwords do not match");

            var usernameExists = await _unitOfWork.Repository<User>()
                .AnyAsync(new EmailOrUsernameExistsSpecification(request.Username));

            if (usernameExists)
                throw new DuplicateUserException("username", request.Username);

            var emailExists = await _unitOfWork.Repository<User>()
                .AnyAsync(new EmailOrUsernameExistsSpecification(request.Email, isEmail: true));

            if (emailExists)
                throw new DuplicateUserException("email", request.Email);

            // Fetch the default role before the transaction (still read-only)
            var defaultRole = await _unitOfWork.GetContext()
                .Set<Role>()
                .FirstOrDefaultAsync(r => r.Name == MIS.Domain.Common.Roles.User, cancellationToken);

            // ------------------------------------------------------------------
            // PHASE 2: Open transaction — every write below is atomic
            //          If anything fails, RollbackTransactionAsync() undoes:
            //            ✗ User row
            //            ✗ UserRole row
            //            ✗ RefreshToken row
            //          Leaving zero partial data in the database
            // ------------------------------------------------------------------

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // --------------------------------------------------------------
                // Step 1 — Create and persist the new user
                // --------------------------------------------------------------

                var newUser = new User
                {
                    UserName = request.Username,
                    Email = request.Email,
                    HashPassword = _passwordHasher.HashPassword(request.Password),
                    PhoneNumber = request.PhoneNumber,
                    NationalId = request.NationalId,
                    Nickname = request.Nickname,
                    IsActive = true,
                    Status = StatusEnum.UnderApprove,
                    LastLogin = DateTime.UtcNow,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                await _unitOfWork.Repository<User>().AddAsync(newUser);

                // Flush to DB (still inside transaction) so newUser.Id is populated
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // --------------------------------------------------------------
                // Step 2 — Assign the default role and collect permissions
                // --------------------------------------------------------------

                var userRoles = new List<string>();
                var permissions = new List<string>();

                if (defaultRole != null)
                {
                    var userRole = new UserRole
                    {
                        UserId = (int)newUser.Id,
                        RoleId = defaultRole.Id
                    };

                    await _unitOfWork.GetContext()
                        .Set<UserRole>()
                        .AddAsync(userRole, cancellationToken);

                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    userRoles.Add(defaultRole.Name);

                    // Permissions come from the role — queried inside the transaction
                    permissions = await _unitOfWork.GetContext()
                        .Set<RolePermission>()
                        .Include(rp => rp.Permission)
                        .Where(rp => rp.RoleId == defaultRole.Id)
                        .Select(rp => rp.Permission.Code)
                        .ToListAsync(cancellationToken);
                }

                // --------------------------------------------------------------
                // Step 3 — Generate JWT access token and refresh token
                //          (pure in-memory — no DB calls)
                // --------------------------------------------------------------

                var accessToken = _jwtService.GenerateAccessToken(newUser, userRoles, permissions);
                var refreshTokenString = _jwtService.GenerateRefreshToken();
                var refreshTokenExpiration = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

                // --------------------------------------------------------------
                // Step 4 — Persist the refresh token
                // --------------------------------------------------------------

                var refreshToken = new RefreshToken
                {
                    UserId = newUser.Id,
                    Token = refreshTokenString,
                    ExpiresAt = refreshTokenExpiration,
                    CreatedAt = DateTime.UtcNow,
                    CreatedByIp = request.IpAddress,
                    IsRevoked = false
                };

                await _unitOfWork.Repository<RefreshToken>().AddAsync(refreshToken);

                // --------------------------------------------------------------
                // Step 5 — Commit
                //          CommitTransactionAsync calls SaveChangesAsync first,
                //          so the RefreshToken above is included before commit
                // --------------------------------------------------------------

                await _unitOfWork.CommitTransactionAsync();

                // --------------------------------------------------------------
                // Step 6 — Build and return the response (after commit)
                // --------------------------------------------------------------

                var response = new AuthenticationResponseDto
                {
                    UserId = newUser.Id,
                    Username = newUser.UserName,
                    Email = newUser.Email,
                    Nickname = newUser.Nickname,
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenString,
                    AccessTokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                    RefreshTokenExpiration = refreshTokenExpiration,
                    Roles = userRoles,
                    Permissions = permissions
                };

                return ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, "Registration successful");
            }
            catch
            {
                // Rolls back User + UserRole + RefreshToken in one shot.
                // GlobalExceptionMiddleware converts the re-thrown exception
                // into the appropriate HTTP error response.
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}