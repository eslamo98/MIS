
using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.Auth
{
    /// <summary>
    /// Login Request DTO
    /// </summary>
    public class LoginRequestDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    /// <summary>
    /// Refresh Token Request DTO
    /// </summary>
    public class RefreshTokenRequestDto
    {
        public string RefreshToken { get; set; }
    }

    /// <summary>
    /// Authentication Response DTO
    /// </summary>
    public class AuthenticationResponseDto
    {
        public long UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Nickname { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime AccessTokenExpiration { get; set; }
        public DateTime RefreshTokenExpiration { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Permissions { get; set; }

        public AuthenticationResponseDto()
        {
            Roles = new List<string>();
            Permissions = new List<string>();
        }
    }

    /// <summary>
    /// Register Request DTO
    /// </summary>
    public class RegisterRequestDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; }

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        //[Required]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "National ID must be 14 digits")]
        public string NationalId { get; set; }

        [MaxLength(50)]
        public string Nickname { get; set; }
    }


    /// <summary>
    /// Change Password Request DTO
    /// </summary>
    public class ChangePasswordRequestDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }

    /// <summary>
    /// User Info DTO
    /// </summary>
    public class UserInfoDto
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Nickname { get; set; }
        public string PhoneNumber { get; set; }
        public string AvatarUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastLogin { get; set; }
        public List<string> Roles { get; set; }
        public List<string> Permissions { get; set; }

        public UserInfoDto()
        {
            Roles = new List<string>();
            Permissions = new List<string>();
        }
    }

    /// <summary>
    /// Logout Request DTO
    /// </summary>
    public class LogoutRequestDto
    {
        public string RefreshToken { get; set; }
    }
}