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

namespace MIS.Application.Features.Modules.Queries
{
    // =========================================================================
    // GET ALL MODULES QUERY
    // =========================================================================

    public class GetAllModulesQuery : IRequest<ApiResponse<List<ModuleListItemDto>>>
    {
    }

    public class GetAllModulesQueryHandler : IRequestHandler<GetAllModulesQuery, ApiResponse<List<ModuleListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllModulesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ModuleListItemDto>>> Handle(GetAllModulesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var modules = await _unitOfWork.Repository<ModuleEntity>()
                    .FindAsync(m => true);

                var moduleList = modules
                    .Select(m => new ModuleListItemDto
                    {
                        Id = m.Id,
                        Name = m.Name,
                        DisplayName = m.DisplayName,
                        OrderIndex = m.OrderIndex,
                        PermissionCount = m.Permissions?.Count ?? 0
                    })
                    .OrderBy(m => m.OrderIndex)
                    .ThenBy(m => m.Name)
                    .ToList();

                return new ApiResponse<List<ModuleListItemDto>>(
                    moduleList,
                    "Modules retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ModuleListItemDto>>(
                    $"Error retrieving modules: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET MODULE BY ID QUERY
    // =========================================================================

    public class GetModuleByIdQuery : IRequest<ApiResponse<ModuleResponseDto>>
    {
        public int ModuleId { get; set; }

        public GetModuleByIdQuery(int moduleId)
        {
            ModuleId = moduleId;
        }
    }

    public class GetModuleByIdQueryHandler : IRequestHandler<GetModuleByIdQuery, ApiResponse<ModuleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetModuleByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ModuleResponseDto>> Handle(GetModuleByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var module = await _unitOfWork.Repository<ModuleEntity>()
                    .GetByIdAsync(request.ModuleId);

                if (module == null)
                {
                    throw new NotFoundException($"Module with ID {request.ModuleId} not found");
                }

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
                    "Module retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<ModuleResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ModuleResponseDto>(
                    $"Error retrieving module: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET PAGED MODULES QUERY
    // =========================================================================

    public class GetPagedModulesQuery : IRequest<ApiResponse<PagedResult<ModuleListItemDto>>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public string SortBy { get; set; } = "OrderIndex";
    }

    public class GetPagedModulesQueryHandler : IRequestHandler<GetPagedModulesQuery, ApiResponse<PagedResult<ModuleListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagedModulesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PagedResult<ModuleListItemDto>>> Handle(GetPagedModulesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
                var pageSize = request.PageSize < 1 ? 10 : (request.PageSize > 100 ? 100 : request.PageSize);

                var query = _unitOfWork.GetContext().Set<ModuleEntity>().AsQueryable();

                // 1. Filter
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    var term = request.SearchTerm.ToLower();
                    query = query.Where(m => 
                        m.Name.ToLower().Contains(term) || 
                        m.DisplayName.ToLower().Contains(term));
                }

                // 2. Count before paging
                var totalCount = await query.CountAsync(cancellationToken);

                // 3. Sort
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    query = request.SortBy.ToLower() switch
                    {
                        "name" => query.OrderBy(m => m.Name),
                        "displayname" => query.OrderBy(m => m.DisplayName),
                        _ => query.OrderBy(m => m.OrderIndex)
                    };
                }
                else
                {
                    query = query.OrderBy(m => m.OrderIndex);
                }

                // 4. Paging and Projection
                var pagedModules = await query
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Select(m => new ModuleListItemDto
                    {
                        Id = m.Id,
                        Name = m.Name,
                        DisplayName = m.DisplayName,
                        OrderIndex = m.OrderIndex,
                        PermissionCount = m.Permissions != null ? m.Permissions.Count : 0
                    })
                    .ToListAsync(cancellationToken);

                var result = new PagedResult<ModuleListItemDto>(pagedModules, totalCount, pageIndex, pageSize);

                return new ApiResponse<PagedResult<ModuleListItemDto>>(
                    result,
                    "Modules retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PagedResult<ModuleListItemDto>>(
                    $"Error retrieving modules: {ex.Message}");
            }
        }
    }
}
