using MediatR;
using MIS.Application.DTOs.Roles;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Roles.Commands
{
    // =========================================================================
    // CREATE ROLE COMMAND
    // =========================================================================

    public class CreateRoleCommand : IRequest<ApiResponse<RoleResponseDto>>
    {
        public string Name { get; set; }
    }

    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, ApiResponse<RoleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<RoleResponseDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if role with same name already exists
                var existingRole = await _unitOfWork.Repository<Role>()
                    .FirstOrDefaultAsync(r => r.Name == request.Name);

                if (existingRole != null)
                {
                    throw new BusinessException($"Role with name '{request.Name}' already exists");
                }

                var role = new Role
                {
                    Name = request.Name
                };

                await _unitOfWork.Repository<Role>().AddAsync(role);
                await _unitOfWork.SaveChangesAsync();

                var roleDto = new RoleResponseDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    PermissionCount = 0,
                    UserCount = 0,
                    Permissions = new System.Collections.Generic.List<string>()
                };

                return new ApiResponse<RoleResponseDto>(roleDto, "Role created successfully");
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<RoleResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RoleResponseDto>($"Error creating role: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // UPDATE ROLE COMMAND
    // =========================================================================

    public class UpdateRoleCommand : IRequest<ApiResponse<RoleResponseDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, ApiResponse<RoleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<RoleResponseDto>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var role = await _unitOfWork.Repository<Role>()
                    .GetByIdAsync(request.Id);

                if (role == null)
                {
                    throw new NotFoundException($"Role with ID {request.Id} not found");
                }

                // Check if another role with the same name already exists
                var existingRole = await _unitOfWork.Repository<Role>()
                    .FirstOrDefaultAsync(r => r.Name == request.Name && r.Id != request.Id);

                if (existingRole != null)
                {
                    throw new BusinessException($"Role with name '{request.Name}' already exists");
                }

                role.Name = request.Name;

                await _unitOfWork.Repository<Role>().UpdateAsync(role);
                await _unitOfWork.SaveChangesAsync();

                var roleDto = new RoleResponseDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    PermissionCount = role.RolePermissions?.Count ?? 0,
                    UserCount = role.UserRoles?.Count ?? 0,
                    Permissions = new System.Collections.Generic.List<string>()
                };

                return new ApiResponse<RoleResponseDto>(roleDto, "Role updated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<RoleResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<RoleResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RoleResponseDto>($"Error updating role: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DELETE ROLE COMMAND
    // =========================================================================

    public class DeleteRoleCommand : IRequest<ApiResponse>
    {
        public int RoleId { get; set; }

        public DeleteRoleCommand(int roleId)
        {
            RoleId = roleId;
        }
    }

    public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var role = await _unitOfWork.Repository<Role>()
                    .GetByIdAsync(request.RoleId);

                if (role == null)
                {
                    throw new NotFoundException($"Role with ID {request.RoleId} not found");
                }

                // Check if role is assigned to any users
                if (role.UserRoles != null && role.UserRoles.Count > 0)
                {
                    throw new BusinessException($"Cannot delete role '{role.Name}' as it is assigned to {role.UserRoles.Count} user(s)");
                }

                await _unitOfWork.Repository<Role>().DeleteAsync(role);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Role deleted successfully" };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error deleting role: {ex.Message}");
            }
        }
    }
}
