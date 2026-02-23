using MediatR;
using MIS.Application.DTOs.UserRoles;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.UserRoles.Commands
{
    public class AssignRoleToUserCommand : IRequest<ApiResponse<UserRoleResponseDto>>
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }

    public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, ApiResponse<UserRoleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignRoleToUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserRoleResponseDto>> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>().GetByIdAsync(request.UserId);
                if (user == null) throw new NotFoundException($"User with ID {request.UserId} not found");

                var role = await _unitOfWork.Repository<Role>().GetByIdAsync(request.RoleId);
                if (role == null) throw new NotFoundException($"Role with ID {request.RoleId} not found");

                var existing = await _unitOfWork.Repository<UserRole>()
                    .FirstOrDefaultAsync(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId);

                if (existing != null)
                    throw new BusinessException($"Role '{role.Name}' is already assigned to user '{user.UserName}'");

                var userRole = new UserRole { UserId = request.UserId, RoleId = request.RoleId };
                await _unitOfWork.Repository<UserRole>().AddAsync(userRole);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse<UserRoleResponseDto>(new UserRoleResponseDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    RoleId = role.Id,
                    RoleName = role.Name
                }, "Role assigned successfully");
            }
            catch (Exception ex) { return new ApiResponse<UserRoleResponseDto>(ex.Message); }
        }
    }

    public class AssignMultipleRolesToUserCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }
        public List<int> RoleIds { get; set; }
    }

    public class AssignMultipleRolesToUserCommandHandler : IRequestHandler<AssignMultipleRolesToUserCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignMultipleRolesToUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(AssignMultipleRolesToUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>().GetByIdAsync(request.UserId);
                if (user == null) throw new NotFoundException($"User with ID {request.UserId} not found");

                var userRolesToAdd = new List<UserRole>();
                foreach (var roleId in request.RoleIds)
                {
                    var existing = await _unitOfWork.Repository<UserRole>()
                        .FirstOrDefaultAsync(ur => ur.UserId == request.UserId && ur.RoleId == roleId);

                    if (existing == null)
                    {
                        userRolesToAdd.Add(new UserRole { UserId = request.UserId, RoleId = roleId });
                    }
                }

                if (userRolesToAdd.Any())
                {
                    await _unitOfWork.Repository<UserRole>().AddRangeAsync(userRolesToAdd);
                    await _unitOfWork.SaveChangesAsync();
                }

                return new ApiResponse { IsSuccess = true, Message = $"Successfully assigned {userRolesToAdd.Count} role(s)" };
            }
            catch (Exception ex) { return new ApiResponse(ex.Message); }
        }
    }

    public class RemoveRoleFromUserCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }

    public class RemoveRoleFromUserCommandHandler : IRequestHandler<RemoveRoleFromUserCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemoveRoleFromUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userRole = await _unitOfWork.Repository<UserRole>()
                    .FirstOrDefaultAsync(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId);

                if (userRole == null) throw new NotFoundException("User-Role mapping not found");

                await _unitOfWork.Repository<UserRole>().DeleteAsync(userRole);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Role removed from user successfully" };
            }
            catch (Exception ex) { return new ApiResponse(ex.Message); }
        }
    }
}
