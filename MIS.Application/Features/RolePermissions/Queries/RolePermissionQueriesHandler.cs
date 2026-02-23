using MediatR;
using Microsoft.EntityFrameworkCore;
using MIS.Application.DTOs.RolePermissions;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.RolePermissions.Queries
{
    // =========================================================================
    // GET ROLE PERMISSIONS QUERY
    // =========================================================================

    public class GetRolePermissionsQuery : IRequest<ApiResponse<RoleWithPermissionsDto>>
    {
        public int RoleId { get; set; }

        public GetRolePermissionsQuery(int roleId)
        {
            RoleId = roleId;
        }
    }

    public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, ApiResponse<RoleWithPermissionsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetRolePermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<RoleWithPermissionsDto>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var roleDto = await _unitOfWork.GetContext().Set<Role>()
                        .Where(r => r.Id == request.RoleId)
                        .Select(role => new RoleWithPermissionsDto
                        {
                            RoleId = role.Id,
                            RoleName = role.Name,
                            Permissions = role.RolePermissions
                                .Select(rp => new RolePermissionDetailDto
                                {
                                    Id = rp.Permission.Id,
                                    Name = rp.Permission.Name,
                                    Code = rp.Permission.Code,
                                    Module = rp.Permission.Module.Name
                                })
                                .OrderBy(p => p.Module)
                                .ThenBy(p => p.Code)
                                .ToList()
                        })
                        .FirstOrDefaultAsync();

                if (roleDto == null)
                {
                    throw new NotFoundException($"Role with ID {request.RoleId} not found");
                }

                return new ApiResponse<RoleWithPermissionsDto>(
                    roleDto,
                    "Role permissions retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<RoleWithPermissionsDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RoleWithPermissionsDto>(
                    $"Error retrieving role permissions: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET ALL ROLE PERMISSIONS QUERY
    // =========================================================================

    public class GetAllRolePermissionsQuery : IRequest<ApiResponse<List<RolePermissionResponseDto>>>
    {
    }

    public class GetAllRolePermissionsQueryHandler : IRequestHandler<GetAllRolePermissionsQuery, ApiResponse<List<RolePermissionResponseDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllRolePermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<RolePermissionResponseDto>>> Handle(GetAllRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var rolePermissions = await _unitOfWork.Repository<RolePermission>()
                    .FindAsync(rp => true);

                var rolePermissionList = rolePermissions
                    .Select(rp => new RolePermissionResponseDto
                    {
                        RoleId = rp.RoleId,
                        RoleName = rp.Role?.Name ?? "",
                        PermissionId = rp.PermissionId,
                        PermissionName = rp.Permission?.Name ?? "",
                        PermissionCode = rp.Permission?.Code ?? "",
                        ModuleName = rp.Permission?.Module?.Name ?? "",
                        ActionTypeName = rp.Permission?.ActionType?.Name ?? ""
                    })
                    .OrderBy(rp => rp.RoleName)
                    .ThenBy(rp => rp.ModuleName)
                    .ThenBy(rp => rp.PermissionCode)
                    .ToList();

                return new ApiResponse<List<RolePermissionResponseDto>>(
                    rolePermissionList,
                    "Role permissions retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<RolePermissionResponseDto>>(
                    $"Error retrieving role permissions: {ex.Message}");
            }
        }
    }
}
