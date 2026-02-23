using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.Auth;
using MIS.Application.Interfaces;
using MIS.Application.Interfaces.Services;
using MIS.Common.Exceptions;
using MIS.Common.Interfaces;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Auth.Queries.GetCurrentUser
{
    /// <summary>
    /// Get Current User Query
    /// </summary>
    public class GetCurrentUserQuery : IRequest<ApiResponse<UserInfoDto>>
    {
    }

    /// <summary>
    /// Get Current User Query Handler
    /// </summary>
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, ApiResponse<UserInfoDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetCurrentUserQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<ApiResponse<UserInfoDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            {
                throw new UnauthorizedException("User is not authenticated");
            }

            var userId = _currentUserService.UserId.Value;

            // Get user with roles and permissions
            var user = await _unitOfWork.Repository<User>()
                .GetByIdAsync(userId);

            if (user == null)
            {
                throw new UserNotFoundException(userId.ToString());
            }

            if (!user.IsActive)
            {
                throw new UserInactiveException();
            }

            // Get user roles
            var roles = await _unitOfWork.GetContext()
                .Set<UserRole>()
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.Name)
                .ToListAsync(cancellationToken);

            // Get permissions
            var roleIds = await _unitOfWork.GetContext()
                .Set<UserRole>()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToListAsync(cancellationToken);

            var rolePermissions = await _unitOfWork.GetContext()
                .Set<RolePermission>()
                .Include(rp => rp.Permission)
                .Where(rp => roleIds.Contains(rp.RoleId))
                .Select(rp => rp.Permission.Code)
                .ToListAsync(cancellationToken);

            var directPermissions = await _unitOfWork.GetContext()
                .Set<UserPermission>()
                .Include(up => up.Permission)
                .Where(up => up.UserId == userId)
                .Select(up => up.Permission.Code)
                .ToListAsync(cancellationToken);

            var permissions = rolePermissions.Union(directPermissions).Distinct().ToList();

            var userInfo = new UserInfoDto
            {
                Id = user.Id,
                Username = user.UserName,
                Email = user.Email,
                Nickname = user.Nickname,
                PhoneNumber = user.PhoneNumber,
                AvatarUrl = user.AvatarUrl,
                IsActive = user.IsActive,
                LastLogin = user.LastLogin,
                Roles = roles,
                Permissions = permissions
            };

            return ApiResponse<UserInfoDto>.SuccessResponse(userInfo);
        }
    }
}