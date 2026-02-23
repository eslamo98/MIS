using MediatR;
using MIS.Application.DTOs.ActionTypes;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using ActionTypeEntity = MIS.Domain.Entities.ActionType;

namespace MIS.Application.Features.ActionTypes.Commands
{
    // =========================================================================
    // CREATE ACTION TYPE COMMAND
    // =========================================================================

    public class CreateActionTypeCommand : IRequest<ApiResponse<ActionTypeResponseDto>>
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
    }

    public class CreateActionTypeCommandHandler : IRequestHandler<CreateActionTypeCommand, ApiResponse<ActionTypeResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateActionTypeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ActionTypeResponseDto>> Handle(CreateActionTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if action type with same name already exists
                var existingActionType = await _unitOfWork.Repository<ActionTypeEntity>()
                    .FirstOrDefaultAsync(a => a.Name == request.Name);

                if (existingActionType != null)
                {
                    throw new BusinessException($"Action Type with name '{request.Name}' already exists");
                }

                var actionType = new ActionTypeEntity
                {
                    Name = request.Name,
                    DisplayName = request.DisplayName,
                    Description = request.Description,
                    OrderIndex = request.OrderIndex
                };

                await _unitOfWork.Repository<ActionTypeEntity>().AddAsync(actionType);
                await _unitOfWork.SaveChangesAsync();

                var actionTypeDto = new ActionTypeResponseDto
                {
                    Id = actionType.Id,
                    Name = actionType.Name,
                    DisplayName = actionType.DisplayName,
                    Description = actionType.Description,
                    OrderIndex = actionType.OrderIndex,
                    PermissionCount = 0
                };

                return new ApiResponse<ActionTypeResponseDto>(
                    actionTypeDto,
                    "Action Type created successfully");
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(
                    $"Error creating action type: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // UPDATE ACTION TYPE COMMAND
    // =========================================================================

    public class UpdateActionTypeCommand : IRequest<ApiResponse<ActionTypeResponseDto>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
    }

    public class UpdateActionTypeCommandHandler : IRequestHandler<UpdateActionTypeCommand, ApiResponse<ActionTypeResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateActionTypeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ActionTypeResponseDto>> Handle(UpdateActionTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var actionType = await _unitOfWork.Repository<ActionTypeEntity>()
                    .GetByIdAsync(request.Id);

                if (actionType == null)
                {
                    throw new NotFoundException($"Action Type with ID {request.Id} not found");
                }

                // Check if another action type with the same name already exists
                var existingActionType = await _unitOfWork.Repository<ActionTypeEntity>()
                    .FirstOrDefaultAsync(a => a.Name == request.Name && a.Id != request.Id);

                if (existingActionType != null)
                {
                    throw new BusinessException($"Action Type with name '{request.Name}' already exists");
                }

                actionType.Name = request.Name;
                actionType.DisplayName = request.DisplayName;
                actionType.Description = request.Description;
                actionType.OrderIndex = request.OrderIndex;

                await _unitOfWork.Repository<ActionTypeEntity>().UpdateAsync(actionType);
                await _unitOfWork.SaveChangesAsync();

                var actionTypeDto = new ActionTypeResponseDto
                {
                    Id = actionType.Id,
                    Name = actionType.Name,
                    DisplayName = actionType.DisplayName,
                    Description = actionType.Description,
                    OrderIndex = actionType.OrderIndex,
                    PermissionCount = actionType.Permissions?.Count ?? 0
                };

                return new ApiResponse<ActionTypeResponseDto>(
                    actionTypeDto,
                    "Action Type updated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(
                    $"Error updating action type: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DELETE ACTION TYPE COMMAND
    // =========================================================================

    public class DeleteActionTypeCommand : IRequest<ApiResponse>
    {
        public int ActionTypeId { get; set; }

        public DeleteActionTypeCommand(int actionTypeId)
        {
            ActionTypeId = actionTypeId;
        }
    }

    public class DeleteActionTypeCommandHandler : IRequestHandler<DeleteActionTypeCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteActionTypeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(DeleteActionTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var actionType = await _unitOfWork.Repository<ActionTypeEntity>()
                    .GetByIdAsync(request.ActionTypeId);

                if (actionType == null)
                {
                    throw new NotFoundException($"Action Type with ID {request.ActionTypeId} not found");
                }

                // Check if action type has any permissions assigned
                if (actionType.Permissions != null && actionType.Permissions.Count > 0)
                {
                    throw new BusinessException(
                        $"Cannot delete action type '{actionType.Name}' as it has {actionType.Permissions.Count} permission(s) assigned");
                }

                await _unitOfWork.Repository<ActionTypeEntity>().DeleteAsync(actionType);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "Action Type deleted successfully" };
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
                return new ApiResponse($"Error deleting action type: {ex.Message}");
            }
        }
    }
}
