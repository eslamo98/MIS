using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.ActionTypes;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ActionTypeEntity = MIS.Domain.Entities.ActionType;

namespace MIS.Application.Features.ActionTypes.Queries
{
    // =========================================================================
    // GET ALL ACTION TYPES QUERY
    // =========================================================================

    public class GetAllActionTypesQuery : IRequest<ApiResponse<List<ActionTypeListItemDto>>>
    {
    }

    public class GetAllActionTypesQueryHandler : IRequestHandler<GetAllActionTypesQuery, ApiResponse<List<ActionTypeListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllActionTypesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ActionTypeListItemDto>>> Handle(GetAllActionTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var actionTypes = await _unitOfWork.Repository<ActionTypeEntity>()
                    .FindAsync(a => true);

                var actionTypeList = actionTypes
                    .Select(a => new ActionTypeListItemDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        DisplayName = a.DisplayName,
                        OrderIndex = a.OrderIndex,
                        PermissionCount = a.Permissions?.Count ?? 0
                    })
                    .OrderBy(a => a.OrderIndex)
                    .ThenBy(a => a.Name)
                    .ToList();

                return new ApiResponse<List<ActionTypeListItemDto>>(
                    actionTypeList,
                    "Action types retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ActionTypeListItemDto>>(
                    $"Error retrieving action types: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET ACTION TYPE BY ID QUERY
    // =========================================================================

    public class GetActionTypeByIdQuery : IRequest<ApiResponse<ActionTypeResponseDto>>
    {
        public int ActionTypeId { get; set; }

        public GetActionTypeByIdQuery(int actionTypeId)
        {
            ActionTypeId = actionTypeId;
        }
    }

    public class GetActionTypeByIdQueryHandler : IRequestHandler<GetActionTypeByIdQuery, ApiResponse<ActionTypeResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetActionTypeByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ActionTypeResponseDto>> Handle(GetActionTypeByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var actionType = await _unitOfWork.Repository<ActionTypeEntity>()
                    .GetByIdAsync(request.ActionTypeId);

                if (actionType == null)
                {
                    throw new NotFoundException($"Action Type with ID {request.ActionTypeId} not found");
                }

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
                    "Action Type retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ActionTypeResponseDto>(
                    $"Error retrieving action type: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET PAGED ACTION TYPES QUERY
    // =========================================================================

    public class GetPagedActionTypesQuery : IRequest<ApiResponse<PagedResult<ActionTypeListItemDto>>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public string SortBy { get; set; } = "OrderIndex";
    }

    public class GetPagedActionTypesQueryHandler : IRequestHandler<GetPagedActionTypesQuery, ApiResponse<PagedResult<ActionTypeListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagedActionTypesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PagedResult<ActionTypeListItemDto>>> Handle(GetPagedActionTypesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
                var pageSize = request.PageSize < 1 ? 10 : (request.PageSize > 100 ? 100 : request.PageSize);

                var query = _unitOfWork.GetContext().Set<ActionTypeEntity>().AsQueryable();

                // 1. Filter
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    var term = request.SearchTerm.ToLower();
                    query = query.Where(a => 
                        a.Name.ToLower().Contains(term) || 
                        a.DisplayName.ToLower().Contains(term));
                }

                // 2. Count before paging
                var totalCount = await query.CountAsync(cancellationToken);

                // 3. Sort
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    query = request.SortBy.ToLower() switch
                    {
                        "name" => query.OrderBy(a => a.Name),
                        "displayname" => query.OrderBy(a => a.DisplayName),
                        _ => query.OrderBy(a => a.OrderIndex)
                    };
                }
                else
                {
                    query = query.OrderBy(a => a.OrderIndex);
                }

                // 4. Paging and Projection
                var pagedActionTypes = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new ActionTypeListItemDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        DisplayName = a.DisplayName,
                        OrderIndex = a.OrderIndex,
                        PermissionCount = a.Permissions != null ? a.Permissions.Count : 0
                    })
                    .ToListAsync(cancellationToken);

                var result = new PagedResult<ActionTypeListItemDto>(pagedActionTypes, totalCount, pageIndex, pageSize);

                return new ApiResponse<PagedResult<ActionTypeListItemDto>>(
                    result,
                    "Action Types retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PagedResult<ActionTypeListItemDto>>(
                    $"Error retrieving action types: {ex.Message}");
            }
        }
    }
}
