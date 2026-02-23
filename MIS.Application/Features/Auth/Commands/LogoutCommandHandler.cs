using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Auth.Commands
{
    /// <summary>
    /// Logout Command
    /// </summary>
    public class LogoutCommand : IRequest<ApiResponse>
    {
        public string RefreshToken { get; set; }
        public string IpAddress { get; set; }
    }

    /// <summary>
    /// Logout Command Handler
    /// </summary>
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogoutCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                throw new ValidationException("RefreshToken", "Refresh token is required");
            }

            // Find refresh token
            var refreshToken = await _unitOfWork.GetContext()
                .Set<RefreshToken>()
                .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken, cancellationToken);

            if (refreshToken == null)
            {
                throw new InvalidTokenException("Invalid refresh token");
            }

            // Revoke the refresh token
            if (!refreshToken.IsRevoked)
            {
                refreshToken.IsRevoked = true;
                refreshToken.RevokedAt = DateTime.UtcNow;
                refreshToken.RevokedByIp = request.IpAddress;

                await _unitOfWork.Repository<RefreshToken>().UpdateAsync(refreshToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return ApiResponse.Success("Logged out successfully");
        }
    }
}