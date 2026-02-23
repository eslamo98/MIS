using MediatR;
using MIS.Application.DTOs.UserPermissions;
using MIS.Application.Interfaces;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.UserPermissions.Queries
{
    // =========================================================================
    // GET USER PERMISSIONS QUERY
    // =========================================================================

    public class GetUserPermissionsQuery : IRequest<ApiResponse<UserWithPermissionsDto>>
    {
        public int UserId { get; set; }

        public GetUserPermissionsQuery(int userId)
        {
            UserId = userId;
        }
    }

    public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, ApiResponse<UserWithPermissionsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserPermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserWithPermissionsDto>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                var userDto = new UserWithPermissionsDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    DirectPermissions = user.UserPermissions?
                        .Select(up => new UserPermissionDetailDto
                        {
                            Id = up.Permission.Id,
                            Name = up.Permission.Name,
                            Code = up.Permission.Code,
                            Module = up.Permission?.Module?.Name ?? ""
                        })
                        .OrderBy(p => p.Module)
                        .ThenBy(p => p.Code)
                        .ToList() ?? new List<UserPermissionDetailDto>()
                };

                return new ApiResponse<UserWithPermissionsDto>(
                    userDto,
                    "User permissions retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<UserWithPermissionsDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserWithPermissionsDto>(
                    $"Error retrieving user permissions: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET ALL USER PERMISSIONS QUERY
    // =========================================================================

    public class GetAllUserPermissionsQuery : IRequest<ApiResponse<List<UserPermissionResponseDto>>>
    {
    }

    public class GetAllUserPermissionsQueryHandler : IRequestHandler<GetAllUserPermissionsQuery, ApiResponse<List<UserPermissionResponseDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUserPermissionsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<UserPermissionResponseDto>>> Handle(GetAllUserPermissionsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userPermissions = await _unitOfWork.Repository<UserPermission>()
                    .FindAsync(up => true);

                var userPermissionList = userPermissions
                    .Select(up => new UserPermissionResponseDto
                    {
                        UserId = up.UserId,
                        UserName = up.User?.UserName ?? "",
                        PermissionId = up.PermissionId,
                        PermissionName = up.Permission?.Name ?? "",
                        PermissionCode = up.Permission?.Code ?? "",
                        ModuleName = up.Permission?.Module?.Name ?? "",
                        ActionTypeName = up.Permission?.ActionType?.Name ?? ""
                    })
                    .OrderBy(up => up.UserName)
                    .ThenBy(up => up.ModuleName)
                    .ThenBy(up => up.PermissionCode)
                    .ToList();

                return new ApiResponse<List<UserPermissionResponseDto>>(
                    userPermissionList,
                    "User permissions retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<UserPermissionResponseDto>>(
                    $"Error retrieving user permissions: {ex.Message}");
            }
        }
    }
}
