using MediatR;
using MIS.Application.Common.Models;
using MIS.Application.DTOs.Users;
using MIS.Application.Interfaces;
using MIS.Application.Specifications.UserSpecifications;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Domain.Common;
using MIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Users.Queries
{
    // =========================================================================
    // GET USER BY ID QUERY
    // =========================================================================

    public class GetUserByIdQuery : IRequest<ApiResponse<UserResponseDto>>
    {
        public int UserId { get; set; }

        public GetUserByIdQuery(int userId)
        {
            UserId = userId;
        }
    }

    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, ApiResponse<UserResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserResponseDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                var userDto = new UserResponseDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Nickname = user.Nickname,
                    PhoneNumber = user.PhoneNumber,
                    NationalId = user.NationalId,
                    AvatarUrl = user.AvatarUrl,
                    Description = user.Description,
                    IsActive = user.IsActive,
                    Status = user.Status.ToString(),
                    LastLogin = user.LastLogin,
                    Roles = user.UserRoles?
                        .Select(ur => ur.Role?.Name ?? "")
                        .Where(r => !string.IsNullOrEmpty(r))
                        .ToList() ?? new List<string>()
                };

                return new ApiResponse<UserResponseDto>(
                    userDto,
                    "User retrieved successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>(
                    $"Error retrieving user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET ALL USERS QUERY
    // =========================================================================

    public class GetAllUsersQuery : IRequest<ApiResponse<List<UserListItemDto>>>
    {
    }

    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, ApiResponse<List<UserListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<UserListItemDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var users = await _unitOfWork.Repository<User>()
                    .FindAsync(u => true);

                var userList = users
                    .Select(u => new UserListItemDto
                    {
                        Id = u.Id,
                        UserName = u.UserName,
                        Email = u.Email,
                        Nickname = u.Nickname,
                        IsActive = u.IsActive,
                        Status = u.Status.ToString(),
                        LastLogin = u.LastLogin,
                        RoleCount = u.UserRoles?.Count ?? 0
                    })
                    .OrderBy(u => u.UserName)
                    .ToList();

                return new ApiResponse<List<UserListItemDto>>(
                    userList,
                    "Users retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<UserListItemDto>>(
                    $"Error retrieving users: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // GET PAGED USERS QUERY
    // =========================================================================

    public class GetPagedUsersQuery : IRequest<ApiResponse<PagedResult<UserListItemDto>>>
    {
        public UserParameters Parameters { get; set; }

        public GetPagedUsersQuery(UserParameters parameters)
        {
            Parameters = parameters ?? new UserParameters();
        }
    }

    public class GetPagedUsersQueryHandler : IRequestHandler<GetPagedUsersQuery, ApiResponse<PagedResult<UserListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPagedUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<PagedResult<UserListItemDto>>> Handle(GetPagedUsersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // Create specification with all filtering, searching, sorting, and pagination
                var specification = new UserSearchSpecification(request.Parameters);

                // Get users using the specification
                var users = await _unitOfWork.Repository<User>()
                    .ListAsync(specification);

                // Get total count for pagination (without paging applied)
                var countSpecification = new UserSearchCountSpecification(request.Parameters);
                var totalCount = await _unitOfWork.Repository<User>()
                    .CountAsync(countSpecification);

                var result = new PagedResult<UserListItemDto>(
                    users,
                    totalCount,
                    request.Parameters.PageIndex,
                    request.Parameters.PageSize);

                return new ApiResponse<PagedResult<UserListItemDto>>(
                    result,
                    "Users retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PagedResult<UserListItemDto>>(
                    $"Error retrieving users: {ex.Message}");
            }
        }
    }
}
