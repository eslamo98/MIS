using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.Modules;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ModuleEntity = MIS.Domain.Entities.Module;

namespace MIS.Application.Features.Modules.Commands
{
    // =========================================================================
    // CREATE MODULE COMMAND
    // =========================================================================

    public class CreateModuleCommand : IRequest<ApiResponse<ModuleResponseDto>>
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
        public bool InitializePermissions { get; set; }
    }

    public class CreateModuleCommandHandler : IRequestHandler<CreateModuleCommand, ApiResponse<ModuleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateModuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ModuleResponseDto>> Handle(CreateModuleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if module with same name already exists
                var existingModule = await _unitOfWork.Repository<ModuleEntity>()
                    .FirstOrDefaultAsync(m => m.Name == request.Name);

                if (existingModule != null)
                {
                    throw new BusinessException($"Module with name '{request.Name}' already exists");
                }

                var module = new ModuleEntity
                {
                    Name = request.Name,
                    DisplayName = request.DisplayName,
                    Description = request.Description,
                    OrderIndex = request.OrderIndex
                };

                await _unitOfWork.Repository<ModuleEntity>().AddAsync(module);
                await _unitOfWork.SaveChangesAsync();

                if (request.InitializePermissions)
                {
                    await InitializePermissions(module.Id, module.Name, module.DisplayName, cancellationToken);
                }

                var moduleDto = new ModuleResponseDto
                {
                    Id = module.Id,
                    Name = module.Name,
                    DisplayName = module.DisplayName,
                    Description = module.Description,
                    OrderIndex = module.OrderIndex,
                    PermissionCount = 0
                };

                return new ApiResponse<ModuleResponseDto>(
                    moduleDto,
                    "Module created successfully");
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<ModuleResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ModuleResponseDto>(
                    $"Error creating module: {ex.Message}");
            }
        }

        private async Task InitializePermissions(int moduleId, string moduleName, string moduleDisplayName, CancellationToken cancellationToken)
        {
            var context = _unitOfWork.GetContext();

            var actionTypes = await context.Set<ActionType>().AsNoTracking().ToListAsync(cancellationToken);
            var permissionRepo = _unitOfWork.Repository<Permission>();

            // Load all existing permissions for this module in one query (avoid N+1)
            var existingPermissions = await context.Set<Permission>()
                .AsNoTracking()
                .Where(p => p.ModuleId == moduleId)
                .Select(p => p.ActionTypeId)
                .ToListAsync(cancellationToken);

            var existingActionTypeIds = new HashSet<int>(existingPermissions);

            foreach (var action in actionTypes)
            {
                // Skip if a permission for this module + action already exists (regardless of code)
                if (existingActionTypeIds.Contains(action.Id))
                    continue;

                var code = $"{action.Name}.{moduleName}".Replace(" ", "").ToUpper();

                var permission = new Permission
                {
                    Name = $"{action.DisplayName} {moduleDisplayName}",
                    Code = code,
                    ModuleId = moduleId,
                    ActionTypeId = action.Id
                };
                await permissionRepo.AddAsync(permission);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }

    // =========================================================================
    // UPDATE MODULE COMMAND
    // =========================================================================

    public class UpdateModuleCommand : IRequest<ApiResponse<ModuleResponseDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
    }

    public class UpdateModuleCommandHandler : IRequestHandler<UpdateModuleCommand, ApiResponse<ModuleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateModuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ModuleResponseDto>> Handle(UpdateModuleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var module = await _unitOfWork.Repository<ModuleEntity>()
                    .GetByIdAsync(request.Id);

                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.Id} not found");
                }

                // Check if another module with the same name already exists
                var existingModule = await _unitOfWork.Repository<ModuleEntity>()
                    .FirstOrDefaultAsync(m => m.Name == request.Name && m.Id != request.Id);

                if (existingModule != null)
                {
                    throw new BusinessException($"Module with name '{request.Name}' already exists");
                }

                module.Name = request.Name;
                module.DisplayName = request.DisplayName;
                module.Description = request.Description;
                module.OrderIndex = request.OrderIndex;

                await _unitOfWork.Repository<ModuleEntity>().UpdateAsync(module);
                await _unitOfWork.SaveChangesAsync();

                var moduleDto = new ModuleResponseDto
                {
                    Id = module.Id,
                    Name = module.Name,
                    DisplayName = module.DisplayName,
                    Description = module.Description,
                    OrderIndex = module.OrderIndex,
                    PermissionCount = module.Permissions?.Count ?? 0
                };

                return new ApiResponse<ModuleResponseDto>(
                    moduleDto,
                    "Module updated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<ModuleResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<ModuleResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ModuleResponseDto>(
                    $"Error updating module: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DELETE MODULE COMMAND
    // =========================================================================

    public class DeleteModuleCommand : IRequest<ApiResponse>
    {
        public int ModuleId { get; set; }

        public DeleteModuleCommand(int moduleId)
        {
            ModuleId = moduleId;
        }
    }

    public class DeleteModuleCommandHandler : IRequestHandler<DeleteModuleCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteModuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(DeleteModuleCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var module = await _unitOfWork.Repository<ModuleEntity>()
                    .GetByIdAsync(request.ModuleId);

                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.ModuleId} not found");
                }

                // Check if module has any permissions assigned
                if (module.Permissions != null && module.Permissions.Count > 0)
                {
                    throw new BusinessException(
                        $"Cannot delete module '{module.Name}' as it has {module.Permissions.Count} permission(s) assigned");
                }

                await _unitOfWork.Repository<ModuleEntity>().DeleteAsync(module);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Module deleted successfully" };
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
                return new ApiResponse($"Error deleting module: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // INITIALIZE MODULE PERMISSIONS COMMAND
    // =========================================================================

    public class InitializeModulePermissionsCommand : IRequest<ApiResponse>
    {
        public int ModuleId { get; set; }

        public InitializeModulePermissionsCommand(int moduleId)
        {
            ModuleId = moduleId;
        }
    }

    public class InitializeModulePermissionsCommandHandler : IRequestHandler<InitializeModulePermissionsCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public InitializeModulePermissionsCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(InitializeModulePermissionsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var module = await _unitOfWork.Repository<ModuleEntity>().GetByIdAsync(request.ModuleId);
                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.ModuleId} not found");
                }

                var context = _unitOfWork.GetContext();

                var actionTypes = await context.Set<ActionType>().AsNoTracking().ToListAsync(cancellationToken);
                var permissionRepo = _unitOfWork.Repository<Permission>();

                // Load all existing action type IDs already covered for this module — single query
                var existingActionTypeIds = new HashSet<int>(
                    await context.Set<Permission>()
                        .AsNoTracking()
                        .Where(p => p.ModuleId == module.Id)
                        .Select(p => p.ActionTypeId)
                        .ToListAsync(cancellationToken)
                );

                int createdCount = 0;
                int skippedCount = 0;

                foreach (var action in actionTypes)
                {
                    // Skip if this module already has a permission for this action type
                    if (existingActionTypeIds.Contains(action.Id))
                    {
                        skippedCount++;
                        continue;
                    }

                    var code = $"{action.Name}.{module.Name}".Replace(" ", "").ToUpper();

                    var permission = new Permission
                    {
                        Name = $"{action.DisplayName} {module.DisplayName}",
                        Code = code,
                        ModuleId = module.Id,
                        ActionTypeId = action.Id
                    };
                    await permissionRepo.AddAsync(permission);
                    createdCount++;
                }

                if (createdCount > 0)
                {
                    await _unitOfWork.SaveChangesAsync();
                }

                var message = createdCount > 0
                    ? $"Successfully created {createdCount} new permission(s) for module '{module.DisplayName}'" +
                      (skippedCount > 0 ? $" ({skippedCount} already existed and were skipped)" : "")
                    : $"All permissions for module '{module.DisplayName}' already exist — nothing to create.";

                return new ApiResponse { IsSuccess = true, Message = message };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error initializing permissions: {ex.Message}");
            }
        }
    }
}
