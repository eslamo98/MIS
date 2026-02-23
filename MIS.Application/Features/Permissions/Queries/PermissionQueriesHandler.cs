using MediatR;
using MIS.Application.Common.Models;
using MIS.Application.DTOs.Permissions;
using MIS.Application.Interfaces;
using MIS.Application.Specifications.PermissionSpecifications;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Permissions.Queries
{
    // =========================================================================
    // GET ALL PERMISSIONS QUERY
    // =========================================================================

    public class GetAllPermissionsQuery : IRequest<ApiResponse<List<PermissionListItemDto>>>
    {
        public string Module { get; set; }
    }

    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery, ApiResponse<List<PermissionListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllPermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<PermissionListItemDto>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<Permission> permissions;

                if (string.IsNullOrEmpty(request.Module))
                {
                    permissions = await _unitOfWork.Repository<Permission>()
                        .FindAsync(p => true);
                }
                else
                {
                    var moduleName = request.Module.Trim().ToUpper();
                    permissions = await _unitOfWork.Repository<Permission>()
                        .FindAsync(p => p.Module.Name.ToUpper() == moduleName);
                }

                var permissionList = permissions
                    .Select(p => new PermissionListItemDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Code = p.Code,
                        ModuleId = p.ModuleId,
                        ModuleName = p.Module?.Name ?? "",
                        ActionTypeId = p.ActionTypeId,
                        ActionTypeName = p.ActionType?.Name ?? "",
                        RoleCount = p.RolePermissions?.Count ?? 0,
                        UserCount = p.UserPermissions?.Count ?? 0
                    })
                    .OrderBy(p => p.ModuleName)
                    .ThenBy(p => p.ActionTypeName)
                    .ThenBy(p => p.Code)
                    .ToList();

                return new ApiResponse<List<PermissionListItemDto>>(
                    permissionList,
                    "Permissions retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<PermissionListItemDto>>(
                    $"Error retrieving permissions: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET PERMISSION BY ID QUERY
    // =========================================================================

    public class GetPermissionByIdQuery : IRequest<ApiResponse<PermissionResponseDto>>
    {
        public int PermissionId { get; set; }

        public GetPermissionByIdQuery(int permissionId)
        {
            PermissionId = permissionId;
        }
    }

    public class GetPermissionByIdQueryHandler : IRequestHandler<GetPermissionByIdQuery, ApiResponse<PermissionResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPermissionByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PermissionResponseDto>> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var permission = await _unitOfWork.Repository<Permission>()
                    .GetByIdAsync(request.PermissionId);

                if (permission == null)
                {
                    throw new NotFoundException($"Permission with ID {request.PermissionId} not found");
                }

                var permissionDto = new PermissionResponseDto
                {
                    Id = permission.Id,
                    Name = permission.Name,
                    Code = permission.Code,
                    ModuleId = permission.ModuleId,
                    ModuleName = permission.Module?.Name ?? "",
                    ActionTypeId = permission.ActionTypeId,
                    ActionTypeName = permission.ActionType?.Name ?? "",
                    RoleCount = permission.RolePermissions?.Count ?? 0,
                    UserCount = permission.UserPermissions?.Count ?? 0
                };

                return new ApiResponse<PermissionResponseDto>(
                    permissionDto,
                    "Permission retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<PermissionResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<PermissionResponseDto>(
                    $"Error retrieving permission: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET PAGED PERMISSIONS QUERY
    // =========================================================================

    public class GetPagedPermissionsQuery : IRequest<ApiResponse<PagedResult<PermissionListItemDto>>>
    {
        public PermissionParameters Parameters { get; set; }

        public GetPagedPermissionsQuery(PermissionParameters parameters)
        {
            Parameters = parameters ?? new PermissionParameters();
        }
    }

    public class GetPagedPermissionsQueryHandler : IRequestHandler<GetPagedPermissionsQuery, ApiResponse<PagedResult<PermissionListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagedPermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PagedResult<PermissionListItemDto>>> Handle(GetPagedPermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // Create specification with all filtering, searching, sorting, and pagination
                var specification = new PermissionSearchSpecification(request.Parameters);

                // Get permissions using the specification
                var permissions = await _unitOfWork.Repository<Permission>()
                    .ListAsync(specification);

                // Get total count for pagination (without paging applied)
                var countSpecification = new PermissionSearchCountSpecification(request.Parameters);
                var totalCount = await _unitOfWork.Repository<Permission>()
                    .CountAsync(countSpecification);

                var result = new PagedResult<PermissionListItemDto>(
                    permissions,
                    totalCount,
                    request.Parameters.PageIndex,
                    request.Parameters.PageSize);

                return new ApiResponse<PagedResult<PermissionListItemDto>>(
                    result,
                    "Permissions retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PagedResult<PermissionListItemDto>>(
                    $"Error retrieving permissions: {ex.Message}");
            }
        }
    }
}

