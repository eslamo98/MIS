using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.UserPermissions;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.UserPermissions.Commands
{
    // =========================================================================
    // ASSIGN PERMISSION TO USER COMMAND
    // =========================================================================

    public class AssignPermissionToUserCommand : IRequest<ApiResponse<UserPermissionResponseDto>>
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }
    }

    public class AssignPermissionToUserCommandHandler : IRequestHandler<AssignPermissionToUserCommand, ApiResponse<UserPermissionResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignPermissionToUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserPermissionResponseDto>> Handle(AssignPermissionToUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Verify user exists
                var user = await _unitOfWork.Repository<User>().GetByIdAsync(request.UserId);
                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                // Verify permission exists
                var permission = await _unitOfWork.Repository<Permission>().GetByIdAsync(request.PermissionId);
                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {request.PermissionId} not found");
                }

                // Check if permission is already assigned to this user
                var existingUserPermission = await _unitOfWork.Repository<UserPermission>()
                    .FirstOrDefaultAsync(up => up.UserId == request.UserId && up.PermissionId == request.PermissionId);

                if (existingUserPermission != null)
                {
                    throw new BusinessException($"Permission '{permission.Code}' is already assigned to user '{user.UserName}'");
                }

                var userPermission = new UserPermission
                {
                    UserId = request.UserId,
                    PermissionId = request.PermissionId
                };

                await _unitOfWork.Repository<UserPermission>().AddAsync(userPermission);
                await _unitOfWork.SaveChangesAsync();

                var responseDto = new UserPermissionResponseDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    PermissionId = permission.Id,
                    PermissionName = permission.Name,
                    PermissionCode = permission.Code,
                    ModuleName = permission.Module?.Name ?? "",
                    ActionTypeName = permission.ActionType?.Name ?? ""
                };

                return new ApiResponse<UserPermissionResponseDto>(
                    responseDto,
                    "Permission assigned to user successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<UserPermissionResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<UserPermissionResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserPermissionResponseDto>(
                    $"Error assigning permission to user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // ASSIGN MULTIPLE PERMISSIONS TO USER COMMAND
    // =========================================================================

    public class AssignMultiplePermissionsToUserCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }
        public List<int> PermissionIds { get; set; }
    }

    public class AssignMultiplePermissionsToUserCommandHandler : IRequestHandler<AssignMultiplePermissionsToUserCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignMultiplePermissionsToUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(AssignMultiplePermissionsToUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var context = _unitOfWork.GetContext();

                // 1. Verify user exists
                var userExists = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(
                    context.Set<User>(), u => u.Id == request.UserId, cancellationToken);
                
                if (!userExists)
                    throw new NotFoundException($"User with ID {request.UserId} not found");

                // 2. Validate all requested permission IDs in one round-trip
                var requestedIds = new HashSet<int>(request.PermissionIds);

                var validPermissionIds = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToHashSetAsync(
                    context.Set<Permission>()
                    .Where(p => requestedIds.Contains(p.Id))
                    .Select(p => p.Id), cancellationToken);

                var invalidPermissionIds = new List<int>();
                foreach (var id in requestedIds)
                {
                    if (!validPermissionIds.Contains(id)) invalidPermissionIds.Add(id);
                }

                // 3. Fetch existing direct user permissions for this user in one round-trip
                var existingPermissionIds = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToHashSetAsync(
                    context.Set<UserPermission>()
                    .Where(up => up.UserId == request.UserId)
                    .Select(up => up.PermissionId), cancellationToken);

                // 4. Compute diff
                var toAddSet = new HashSet<int>(validPermissionIds);
                toAddSet.ExceptWith(existingPermissionIds);
                var toAdd = toAddSet.ToList();

                var toRemoveSet = new HashSet<int>(existingPermissionIds);
                toRemoveSet.ExceptWith(validPermissionIds);
                var toRemove = toRemoveSet.ToList();

                // 5. Bulk delete permissions no longer in the request
                if (toRemove.Count > 0)
                {
                    await context.Set<UserPermission>()
                        .Where(rp => rp.UserId == request.UserId && toRemove.Contains(rp.PermissionId))
                        .ExecuteDeleteAsync(cancellationToken);
                }

                // 6. Bulk insert new permissions
                if (toAdd.Count > 0)
                {
                    var newUserPermissions = toAdd.Select(permissionId => new UserPermission
                    {
                        UserId = request.UserId,
                        PermissionId = permissionId
                    });

                    await context.Set<UserPermission>().AddRangeAsync(newUserPermissions, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                }

                // 7. Build response message
                var message = $"User direct permissions synced. Added: {toAdd.Count}, Removed: {toRemove.Count}";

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
                return new ApiResponse($"Error syncing direct permissions for user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // REMOVE PERMISSION FROM USER COMMAND
    // =========================================================================

    public class RemovePermissionFromUserCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }
    }

    public class RemovePermissionFromUserCommandHandler : IRequestHandler<RemovePermissionFromUserCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RemovePermissionFromUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(RemovePermissionFromUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userPermission = await _unitOfWork.Repository<UserPermission>()
                    .FirstOrDefaultAsync(up => up.UserId == request.UserId && up.PermissionId == request.PermissionId);

                if (userPermission == null)
                {
                    throw new NotFoundException(
                        $"User permission mapping not found for User ID {request.UserId} and Permission ID {request.PermissionId}");
                }

                await _unitOfWork.Repository<UserPermission>().DeleteAsync(userPermission);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Permission removed from user successfully" };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error removing permission from user: {ex.Message}");
            }
        }
    }
}
