using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.RolePermissions;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.RolePermissions.Commands
{
    // =========================================================================
    // ASSIGN PERMISSION TO ROLE COMMAND
    // =========================================================================

    public class AssignPermissionToRoleCommand : IRequest<ApiResponse<RolePermissionResponseDto>>
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }

    public class AssignPermissionToRoleCommandHandler : IRequestHandler<AssignPermissionToRoleCommand, ApiResponse<RolePermissionResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignPermissionToRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<RolePermissionResponseDto>> Handle(AssignPermissionToRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Verify role exists
                var role = await _unitOfWork.Repository<Role>().GetByIdAsync(request.RoleId);
                if (role == null)
                {
                    throw new NotFoundException($"Role with ID {request.RoleId} not found");
                }

                // Verify permission exists
                var permission = await _unitOfWork.Repository<Permission>().GetByIdAsync(request.PermissionId);
                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {request.PermissionId} not found");
                }

                // Check if permission is already assigned to this role
                var existingRolePermission = await _unitOfWork.Repository<RolePermission>()
                    .FirstOrDefaultAsync(rp => rp.RoleId == request.RoleId && rp.PermissionId == request.PermissionId);

                if (existingRolePermission != null)
                {
                    throw new BusinessException($"Permission '{permission.Code}' is already assigned to role '{role.Name}'");
                }

                var rolePermission = new RolePermission
                {
                    RoleId = request.RoleId,
                    PermissionId = request.PermissionId
                };

                await _unitOfWork.Repository<RolePermission>().AddAsync(rolePermission);
                await _unitOfWork.SaveChangesAsync();

                var responseDto = new RolePermissionResponseDto
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    PermissionId = permission.Id,
                    PermissionName = permission.Name,
                    PermissionCode = permission.Code,
                    ModuleName = permission.Module?.Name ?? "",
                    ActionTypeName = permission.ActionType?.Name ?? ""
                };

                return new ApiResponse<RolePermissionResponseDto>(
                    responseDto,
                    "Permission assigned to role successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<RolePermissionResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<RolePermissionResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RolePermissionResponseDto>(
                    $"Error assigning permission to role: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // ASSIGN MULTIPLE PERMISSIONS TO ROLE COMMAND
    // =========================================================================

    public class AssignMultiplePermissionsToRoleCommand : IRequest<ApiResponse>
    {
        public int RoleId { get; set; }
        public List<int> PermissionIds { get; set; }
    }

    public class AssignMultiplePermissionsToRoleCommandHandler : IRequestHandler<AssignMultiplePermissionsToRoleCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignMultiplePermissionsToRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(AssignMultiplePermissionsToRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var context = _unitOfWork.GetContext();

                // 1. Verify role exists
                var roleExists = await context.Set<Role>()
                    .AnyAsync(r => r.Id == request.RoleId, cancellationToken);

                if (!roleExists)
                    throw new NotFoundException($"Role with ID {request.RoleId} not found");

                // 2. Validate all requested permission IDs in one round-trip
                var requestedIds = request.PermissionIds.Distinct().ToHashSet();

                var validPermissionIds = await context.Set<Permission>()
                    .Where(p => requestedIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToHashSetAsync(cancellationToken);

                var invalidPermissionIds = requestedIds.Except(validPermissionIds).ToList();

                // 3. Fetch existing role permissions for this role in one round-trip
                var existingPermissionIds = await context.Set<RolePermission>()
                    .Where(rp => rp.RoleId == request.RoleId)
                    .Select(rp => rp.PermissionId)
                    .ToHashSetAsync(cancellationToken);

                // 4. Compute diff
                var toAdd = validPermissionIds.Except(existingPermissionIds).ToList();
                var toRemove = existingPermissionIds.Except(validPermissionIds).ToList();

                // 5. Bulk delete permissions no longer in the request
                if (toRemove.Count > 0)
                {
                    await context.Set<RolePermission>()
                        .Where(rp => rp.RoleId == request.RoleId && toRemove.Contains(rp.PermissionId))
                        .ExecuteDeleteAsync(cancellationToken);
                }

                // 6. Bulk insert new permissions
                if (toAdd.Count > 0)
                {
                    var newRolePermissions = toAdd.Select(permissionId => new RolePermission
                    {
                        RoleId = request.RoleId,
                        PermissionId = permissionId
                    });

                    await context.Set<RolePermission>().AddRangeAsync(newRolePermissions, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                }

                // 7. Build response message
                var message = $"Role permissions synced. Added: {toAdd.Count}, Removed: {toRemove.Count}, Unchanged: {existingPermissionIds.Intersect(validPermissionIds).Count()}";

                if (invalidPermissionIds.Count > 0)
                    message += $". Invalid permission IDs skipped: {string.Join(", ", invalidPermissionIds)}";

                return new ApiResponse { IsSuccess = true, Message = message };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error syncing permissions for role: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // REMOVE PERMISSION FROM ROLE COMMAND
    // =========================================================================

    public class RemovePermissionFromRoleCommand : IRequest<ApiResponse>
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }

    public class RemovePermissionFromRoleCommandHandler : IRequestHandler<RemovePermissionFromRoleCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemovePermissionFromRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(RemovePermissionFromRoleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var rolePermission = await _unitOfWork.Repository<RolePermission>()
                    .FirstOrDefaultAsync(rp => rp.RoleId == request.RoleId && rp.PermissionId == request.PermissionId);

                if (rolePermission == null)
                {
                    throw new NotFoundException(
                        $"Role permission mapping not found for Role ID {request.RoleId} and Permission ID {request.PermissionId}");
                }

                await _unitOfWork.Repository<RolePermission>().DeleteAsync(rolePermission);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Permission removed from role successfully" };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error removing permission from role: {ex.Message}");
            }
        }
    }
}
