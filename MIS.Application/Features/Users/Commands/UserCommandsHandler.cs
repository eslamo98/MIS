using MediatR;
using MIS.Application.DTOs.Users;
using MIS.Application.Interfaces;
using MIS.Application.Interfaces.Services;
using MIS.Common.Exceptions;
using MIS.Common.Models;
using MIS.Common.Services;
using MIS.Domain.Common;
using MIS.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MIS.Application.Features.Users.Commands
{
    using MIS.Common.Constants;

    public class CreateUserCommand : IRequest<ApiResponse<UserResponseDto>>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Nickname { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public string Description { get; set; }
        public MIS.Common.Models.FilePayload ImagePayload { get; set; }
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ApiResponse<UserResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasherService _passwordHasher;
        private readonly IFileUploadService _fileUploadService;

        public CreateUserCommandHandler(IUnitOfWork unitOfWork, IPasswordHasherService passwordHasher, IFileUploadService fileUploadService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _fileUploadService = fileUploadService;
        }

        public async Task<ApiResponse<UserResponseDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var existingUser = await _unitOfWork.Repository<User>()
                    .FirstOrDefaultAsync(u => u.UserName == request.UserName);

                if (existingUser != null)
                {
                    throw new BusinessException(UserMessages.DuplicateUserName);
                }

                existingUser = await _unitOfWork.Repository<User>()
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser != null)
                {
                    throw new BusinessException(UserMessages.DuplicateEmail);
                }

                string avatarUrl = null;
                if (request.ImagePayload != null)
                {
                    avatarUrl = await _fileUploadService.HandleImageAsync(request.ImagePayload, null, "users/avatars");
                }

                var user = new User
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    HashPassword = _passwordHasher.HashPassword(request.Password),
                    Nickname = request.Nickname,
                    PhoneNumber = request.PhoneNumber,
                    NationalId = request.NationalId,
                    Description = request.Description,
                    AvatarUrl = avatarUrl,
                    IsActive = true,
                    Status = StatusEnum.UnderApprove,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<User>().AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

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
                    LastLogin = user.LastLogin
                };

                return new ApiResponse<UserResponseDto>(userDto, UserMessages.CreateSuccess);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>($"Error creating user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // UPDATE USER COMMAND
    // =========================================================================

    public class UpdateUserCommand : IRequest<ApiResponse<UserResponseDto>>
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Nickname { get; set; }
        public string PhoneNumber { get; set; }
        public string Description { get; set; }
        public string AvatarUrl { get; set; }
        public MIS.Common.Models.FilePayload ImagePayload { get; set; }
    }

    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ApiResponse<UserResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService _fileUploadService;

        public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IFileUploadService fileUploadService)
        {
            _unitOfWork = unitOfWork;
            _fileUploadService = fileUploadService;
        }

        public async Task<ApiResponse<UserResponseDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.Id);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.Id} not found");
                }

                // Check if username is already taken by another user
                if (!string.IsNullOrEmpty(request.UserName) && request.UserName != user.UserName)
                {
                    var existingUser = await _unitOfWork.Repository<User>()
                        .FirstOrDefaultAsync(u => u.UserName == request.UserName);

                    if (existingUser != null)
                    {
                        throw new BusinessException($"Username '{request.UserName}' is already taken");
                    }
                }

                // Check if email is already taken by another user
                if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
                {
                    var existingUser = await _unitOfWork.Repository<User>()
                        .FirstOrDefaultAsync(u => u.Email == request.Email);

                    if (existingUser != null)
                    {
                        throw new BusinessException($"Email '{request.Email}' is already in use");
                    }
                }

                // Update user properties
                if (!string.IsNullOrEmpty(request.UserName))
                    user.UserName = request.UserName;

                if (!string.IsNullOrEmpty(request.Email))
                    user.Email = request.Email;

                if (!string.IsNullOrEmpty(request.Nickname))
                    user.Nickname = request.Nickname;

                if (!string.IsNullOrEmpty(request.PhoneNumber))
                    user.PhoneNumber = request.PhoneNumber;

                if (!string.IsNullOrEmpty(request.Description))
                    user.Description = request.Description;

                if (request.ImagePayload != null)
                {
                    user.AvatarUrl = await _fileUploadService.HandleImageAsync(request.ImagePayload, user.AvatarUrl, "users/avatars");
                }
                else if (!string.IsNullOrEmpty(request.AvatarUrl))
                {
                    user.AvatarUrl = request.AvatarUrl;
                }

                await _unitOfWork.Repository<User>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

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
                    LastLogin = user.LastLogin
                };

                return new ApiResponse<UserResponseDto>(
                    userDto,
                    "User updated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>(
                    $"Error updating user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DEACTIVATE USER COMMAND
    // =========================================================================

    public class DeactivateUserCommand : IRequest<ApiResponse<UserResponseDto>>
    {
        public int UserId { get; set; }

        public DeactivateUserCommand(int userId)
        {
            UserId = userId;
        }
    }

    public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, ApiResponse<UserResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeactivateUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UserResponseDto>> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                if (!user.IsActive)
                {
                    throw new BusinessException($"User '{user.UserName}' is already deactivated");
                }

                user.IsActive = false;
                user.Status = StatusEnum.Freezed;

                await _unitOfWork.Repository<User>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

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
                    LastLogin = user.LastLogin
                };

                return new ApiResponse<UserResponseDto>(
                    userDto,
                    "User deactivated successfully");
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (BusinessException ex)
            {
                return new ApiResponse<UserResponseDto>(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>(
                    $"Error deactivating user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // DELETE USER COMMAND
    // =========================================================================

    public class DeleteUserCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }

        public DeleteUserCommand(int userId)
        {
            UserId = userId;
        }
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteUserCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                await _unitOfWork.Repository<User>().DeleteAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse { IsSuccess = true, Message = "User deleted successfully" };
            }
            catch (NotFoundException ex)
            {
                return new ApiResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return new ApiResponse($"Error deleting user: {ex.Message}");
            }
        }
    }

    // =========================================================================
    // CHANGE PASSWORD COMMAND
    // =========================================================================

    public class ChangePasswordCommand : IRequest<ApiResponse>
    {
        public int UserId { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ApiResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasherService _passwordHasher;

        public ChangePasswordCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasherService passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<ApiResponse> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _unitOfWork.Repository<User>()
                    .GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new NotFoundException($"User with ID {request.UserId} not found");
                }

                // Verify current password
                var isPasswordValid = _passwordHasher.VerifyPassword(request.CurrentPassword, user.HashPassword);
                if (!isPasswordValid)
                {
                    throw new BusinessException("Current password is incorrect");
                }

                // Hash new password
                var hashedPassword = _passwordHasher.HashPassword(request.NewPassword);

                // Update password
                user.HashPassword = hashedPassword;

                await _unitOfWork.Repository<User>().UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return new ApiResponse
                {
                    IsSuccess = true,
                    Message = "Password changed successfully"
                };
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
                return new ApiResponse($"Error changing password: {ex.Message}");
            }
        }
    }
}
