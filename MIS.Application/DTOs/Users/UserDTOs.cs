using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.Users
{
    /// <summary>
    /// Create User Request DTO
    /// </summary>
    public class CreateUserRequestDto
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [StringLength(50, ErrorMessage = "Nickname must not exceed 50 characters")]
        public string Nickname { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number must not exceed 20 characters")]
        public string PhoneNumber { get; set; }

        [RegularExpression(@"^\d{14}$", ErrorMessage = "National ID must be 14 digits")]
        public string NationalId { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        public MIS.Common.Models.FilePayload ImagePayload { get; set; }
    }

    /// <summary>
    /// Update User Request DTO
    /// </summary>
    public class UpdateUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int Id { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
        public string UserName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        public string Email { get; set; }

        [StringLength(50, ErrorMessage = "Nickname must not exceed 50 characters")]
        public string Nickname { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number must not exceed 20 characters")]
        public string PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        [Url(ErrorMessage = "Invalid URL format")]
        public string? AvatarUrl { get; set; }

        public MIS.Common.Models.FilePayload ImagePayload { get; set; }
    }

    /// <summary>
    /// Change Password Request DTO
    /// </summary>
    public class ChangePasswordRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Current password is required")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "New password is required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New password must be between 8 and 100 characters")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }

    /// <summary>
    /// User Response DTO
    /// </summary>
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Nickname { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public string AvatarUrl { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public DateTime LastLogin { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    /// <summary>
    /// User List Item DTO
    /// </summary>
    public class UserListItemDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Nickname { get; set; }
        public string PhoneNumber { get; set; }
        public string NationalId { get; set; }
        public string AvatarUrl { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public DateTime LastLogin { get; set; }
        public int RoleCount { get; set; }
    }
}
