using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.Common.Models;
using MIS.Application.DTOs.Roles;
using MIS.Application.Interfaces;
using MIS.Application.Specifications.RoleSpecifications;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Roles.Queries
{
    // =========================================================================
    // GET ALL ROLES QUERY
    // =========================================================================

    public class GetAllRolesQuery : IRequest<ApiResponse<List<RoleListItemDto>>>
    {
    }

    public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, ApiResponse<List<RoleListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllRolesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<RoleListItemDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var roles = await _unitOfWork.Repository<Role>()
                    .FindAsync(r => true);

                var roleList = roles
                    .Select(r => new RoleListItemDto
                    {
                        Id = r.Id,
                        Name = r.Name,
                        PermissionCount = r.RolePermissions?.Count ?? 0,
                        UserCount = r.UserRoles?.Count ?? 0
                    })
                    .OrderBy(r => r.Name)
                    .ToList();

                return new ApiResponse<List<RoleListItemDto>>
                {
                    IsSuccess = true,
                    Message = "Roles retrieved successfully",
                    Data = roleList
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<RoleListItemDto>>
                {
                    IsSuccess = false,
                    Message = $"Error retrieving roles: {ex.Message}"
                };
            }
        }
    }

    // =========================================================================
    // GET ROLE BY ID QUERY
    // =========================================================================

    public class GetRoleByIdQuery : IRequest<ApiResponse<RoleResponseDto>>
    {
        public int RoleId { get; set; }

        public GetRoleByIdQuery(int roleId)
        {
            RoleId = roleId;
        }
    }

    public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, ApiResponse<RoleResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetRoleByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<RoleResponseDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var role = await _unitOfWork.Repository<Role>()
                    .GetByIdAsync(request.RoleId);

                if (role == null)
                {
                    throw new NotFoundException($"Role with ID {request.RoleId} not found");
                }

                var roleDto = new RoleResponseDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    PermissionCount = role.RolePermissions?.Count ?? 0,
                    UserCount = role.UserRoles?.Count ?? 0,
                    Permissions = role.RolePermissions?
                        .Select(rp => rp.Permission?.Name ?? "")
                        .Where(p => !string.IsNullOrEmpty(p))
                        .ToList() ?? new List<string>()
                };

                return new ApiResponse<RoleResponseDto>
                {
                    IsSuccess = true,
                    Message = "Role retrieved successfully",
                    Data = roleDto
                };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<RoleResponseDto>
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<RoleResponseDto>
                {
                    IsSuccess = false,
                    Message = $"Error retrieving role: {ex.Message}"
                };
            }
        }
    }

    // =========================================================================
    // GET PAGED ROLES QUERY
    // =========================================================================

    public class GetPagedRolesQuery : IRequest<ApiResponse<PagedResult<RoleListItemDto>>>
    {
        public RoleParameters Parameters { get; set; }

        public GetPagedRolesQuery(RoleParameters parameters)
        {
            Parameters = parameters ?? new RoleParameters();
        }
    }

    public class GetPagedRolesQueryHandler : IRequestHandler<GetPagedRolesQuery, ApiResponse<PagedResult<RoleListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagedRolesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PagedResult<RoleListItemDto>>> Handle(GetPagedRolesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // Create specification with all filtering, searching, sorting, and pagination
                var specification = new RoleSearchSpecification(request.Parameters);

                // Get roles using the specification
                var roles = await _unitOfWork.Repository<Role>()
                    .ListAsync(specification);

                // Get total count for pagination (without paging applied)
                var countSpecification = new RoleSearchCountSpecification(request.Parameters);
                var totalCount = await _unitOfWork.Repository<Role>()
                    .CountAsync(countSpecification);

                var result = new PagedResult<RoleListItemDto>(
                    roles,
                    totalCount,
                    request.Parameters.PageIndex,
                    request.Parameters.PageSize);

                return new ApiResponse<PagedResult<RoleListItemDto>>(
                    result,
                    "Roles retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PagedResult<RoleListItemDto>>(
                    $"Error retrieving roles: {ex.Message}");
            }
        }
    }
}

