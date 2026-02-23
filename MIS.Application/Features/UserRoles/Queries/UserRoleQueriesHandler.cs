using MediatR;
using MIS.Application.DTOs.UserRoles;
using MIS.Application.Interfaces;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.UserRoles.Queries
{
    public class GetUserRolesQuery : IRequest<ApiResponse<UserWithRolesDto>>
    {
        public int UserId { get; set; }
        public GetUserRolesQuery(int userId) { UserId = userId; }
    }

    public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, ApiResponse<UserWithRolesDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserRolesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserWithRolesDto>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>().GetByIdAsync(request.UserId);
                if (user == null) return new ApiResponse<UserWithRolesDto>("User not found");

                var userRoles = await _unitOfWork.Repository<UserRole>()
                    .FindAsync(ur => ur.UserId == request.UserId);

                // Manual include-like logic if needed, but assuming repository returns related entities if configured
                // Or we fetch roles separately
                var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
                var roles = await _unitOfWork.Repository<Role>().FindAsync(r => roleIds.Contains(r.Id));

                var result = new UserWithRolesDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = roles.Select(r => new UserRoleDetailDto
                    {
                        Id = r.Id,
                        Name = r.Name
                    }).ToList()
                };

                return new ApiResponse<UserWithRolesDto>(result, "User roles retrieved successfully");
            }
            catch (Exception ex) { return new ApiResponse<UserWithRolesDto>(ex.Message); }
        }
    }
}
