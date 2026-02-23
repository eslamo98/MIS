using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MIS.Application.DTOs.Auth;
using MIS.Application.Interfaces;
using MIS.Application.Interfaces.Services;
using MIS.Common.Exceptions;
using MIS.Common.Interfaces;
using MIS.Common.Models;
using MIS.Common.Settings;
using MIS.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Auth.Commands
{
    /// <summary>
    /// Refresh Token Command
    /// </summary>
    public class RefreshTokenCommand : IRequest<ApiResponse<AuthenticationResponseDto>>
    {
        public string RefreshToken { get; set; }
        public string IpAddress { get; set; }
    }

    /// <summary>
    /// Refresh Token Command Handler
    /// </summary>
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthenticationResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly JwtSettings _jwtSettings;

        public RefreshTokenCommandHandler(
            IUnitOfWork unitOfWork,
            IJwtService jwtService,
            IOptions<JwtSettings> jwtSettings)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<ApiResponse<AuthenticationResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // Find refresh token
            var refreshToken = await _unitOfWork.GetContext()
                .Set<RefreshToken>()
                .Include(rt => rt.User)
                    .ThenInclude(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

            if (refreshToken == null)
            {
                throw new InvalidTokenException("Invalid refresh token");
            }

            // Check if token is revoked
            if (refreshToken.IsRevoked)
            {
                throw new InvalidTokenException("Refresh token has been revoked");
            }

            // Check if token is expired
            if (refreshToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new InvalidTokenException("Refresh token has expired");
            }

            var user = refreshToken.User;

            // Check if user is still active
            if (!user.IsActive)
            {
                throw new UserInactiveException();
            }

            // Get user roles
            var userRoles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

            // Get user permissions
            var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();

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

            var permissions = rolePermissions.Union(directPermissions).Distinct().ToList();

            // Generate new access token
            var newAccessToken = _jwtService.GenerateAccessToken(user, userRoles, permissions);

            // Generate new refresh token
            var newRefreshTokenString = _jwtService.GenerateRefreshToken();
            var newRefreshTokenExpiration = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

            // Revoke old refresh token
            refreshToken.IsRevoked = true;
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.RevokedByIp = request.IpAddress;
            refreshToken.ReplacedByToken = newRefreshTokenString;

            await _unitOfWork.Repository<RefreshToken>().UpdateAsync(refreshToken);

            // Create new refresh token
            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenString,
                ExpiresAt = newRefreshTokenExpiration,
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = request.IpAddress,
                IsRevoked = false
            };

            await _unitOfWork.Repository<RefreshToken>().AddAsync(newRefreshToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Build response
            var response = new AuthenticationResponseDto
            {
                UserId = user.Id,
                Username = user.UserName,
                Email = user.Email,
                Nickname = user.Nickname,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenString,
                AccessTokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                RefreshTokenExpiration = newRefreshTokenExpiration,
                Roles = userRoles,
                Permissions = permissions
            };

            return ApiResponse<AuthenticationResponseDto>.SuccessResponse(response, "Token refreshed successfully");
        }
    }
}