using MediatR;
using MIS.Application.DTOs.Permissions;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Permissions.Commands
{
    // =========================================================================
    // CREATE PERMISSION COMMAND
    // =========================================================================

    public class CreatePermissionCommand : IRequest<ApiResponse<PermissionResponseDto>>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int ModuleId { get; set; }
        public int ActionTypeId { get; set; }
    }

    public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, ApiResponse<PermissionResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreatePermissionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PermissionResponseDto>> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if permission with same code already exists
                var existingPermission = await _unitOfWork.Repository<Permission>()
                    .FirstOrDefaultAsync(p => p.Code == request.Code);

                if (existingPermission != null)
                {
                    throw new BusinessException($"Permission with code '{request.Code}' already exists");
                }

                // Verify module exists
                var module = await _unitOfWork.Repository<Module>().GetByIdAsync(request.ModuleId);
                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.ModuleId} not found");
                }

                // Verify action type exists
                var actionType = await _unitOfWork.Repository<ActionType>().GetByIdAsync(request.ActionTypeId);
                if (actionType == null)
                {
                    throw new NotFoundException($"Action Type with ID {request.ActionTypeId} not found");
                }

                var permission = new Permission
                {
                    Name = request.Name,
                    Code = request.Code,
                    ModuleId = request.ModuleId,
                    ActionTypeId = request.ActionTypeId
                };

                await _unitOfWork.Repository<Permission>().AddAsync(permission);
                await _unitOfWork.SaveChangesAsync();

                var permissionDto = new PermissionResponseDto
                {
                    Id = permission.Id,
                    Name = permission.Name,
                    Code = permission.Code,
                    ModuleId = permission.ModuleId,
                    ModuleName = module.Name,
                    ActionTypeId = permission.ActionTypeId,
                    ActionTypeName = actionType.Name,
                    RoleCount = 0,
                    UserCount = 0
                };

                return new ApiResponse<PermissionResponseDto>(
                    permissionDto,
                    "Permission created successfully");
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<PermissionResponseDto>(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<PermissionResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionResponseDto>(
                    $"Error creating permission: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // UPDATE PERMISSION COMMAND
    // =========================================================================

    public class UpdatePermissionCommand : IRequest<ApiResponse<PermissionResponseDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int ModuleId { get; set; }
        public int ActionTypeId { get; set; }
    }

    public class UpdatePermissionCommandHandler : IRequestHandler<UpdatePermissionCommand, ApiResponse<PermissionResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePermissionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PermissionResponseDto>> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var permission = await _unitOfWork.Repository<Permission>()
                    .GetByIdAsync(request.Id);

                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {request.Id} not found");
                }

                // Check if another permission with the same code already exists
                var existingPermission = await _unitOfWork.Repository<Permission>()
                    .FirstOrDefaultAsync(p => p.Code == request.Code && p.Id != request.Id);

                if (existingPermission != null)
                {
                    throw new BusinessException($"Permission with code '{request.Code}' already exists");
                }

                // Verify module exists
                var module = await _unitOfWork.Repository<Module>().GetByIdAsync(request.ModuleId);
                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.ModuleId} not found");
                }

                // Verify action type exists
                var actionType = await _unitOfWork.Repository<ActionType>().GetByIdAsync(request.ActionTypeId);
                if (actionType == null)
                {
                    throw new NotFoundException($"Action Type with ID {request.ActionTypeId} not found");
                }

                permission.Name = request.Name;
                permission.Code = request.Code;
                permission.ModuleId = request.ModuleId;
                permission.ActionTypeId = request.ActionTypeId;

                await _unitOfWork.Repository<Permission>().UpdateAsync(permission);
                await _unitOfWork.SaveChangesAsync();

                var permissionDto = new PermissionResponseDto
                {
                    Id = permission.Id,
                    Name = permission.Name,
                    Code = permission.Code,
                    ModuleId = permission.ModuleId,
                    ModuleName = module.Name,
                    ActionTypeId = permission.ActionTypeId,
                    ActionTypeName = actionType.Name,
                    RoleCount = permission.RolePermissions?.Count ?? 0,
                    UserCount = permission.UserPermissions?.Count ?? 0
                };

                return new ApiResponse<PermissionResponseDto>(
                    permissionDto,
                    "Permission updated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<PermissionResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<PermissionResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionResponseDto>(
                    $"Error updating permission: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DELETE PERMISSION COMMAND
    // =========================================================================

    public class DeletePermissionCommand : IRequest<ApiResponse>
    {
        public int PermissionId { get; set; }

        public DeletePermissionCommand(int permissionId)
        {
            PermissionId = permissionId;
        }
    }

    public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeletePermissionCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var permission = await _unitOfWork.Repository<Permission>()
                    .GetByIdAsync(request.PermissionId);

                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {request.PermissionId} not found");
                }

                // Check if permission is assigned to any roles or users
                if ((permission.RolePermissions != null && permission.RolePermissions.Count > 0) ||
                    (permission.UserPermissions != null && permission.UserPermissions.Count > 0))
                {
                    var roleCount = permission.RolePermissions?.Count ?? 0;
                    var userCount = permission.UserPermissions?.Count ?? 0;
                    throw new BusinessException(
                        $"Cannot delete permission '{permission.Code}' as it is assigned to {roleCount} role(s) and {userCount} user(s)");
                }

                await _unitOfWork.Repository<Permission>().DeleteAsync(permission);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Permission deleted successfully" };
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
                return new ApiResponse($"Error deleting permission: {ex.Message}");
            }
        }
    }
}
