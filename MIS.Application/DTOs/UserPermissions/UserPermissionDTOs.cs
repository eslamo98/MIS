using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.UserPermissions
{
    /// <summary>
    /// Assign Permission to User Request DTO
    /// </summary>
    public class AssignPermissionToUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public int PermissionId { get; set; }
    }

    /// <summary>
    /// Assign Multiple Permissions to User Request DTO
    /// </summary>
    public class AssignMultiplePermissionsToUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Permission IDs are required")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }

    /// <summary>
    /// Remove Permission from User Request DTO
    /// </summary>
    public class RemovePermissionFromUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public int PermissionId { get; set; }
    }

    /// <summary>
    /// User Permission Response DTO
    /// </summary>
    public class UserPermissionResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int PermissionId { get; set; }
        public string PermissionName { get; set; }
        public string PermissionCode { get; set; }
        public string ModuleName { get; set; }
        public string ActionTypeName { get; set; }
    }

    /// <summary>
    /// User with Permissions DTO
    /// </summary>
    public class UserWithPermissionsDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public List<UserPermissionDetailDto> DirectPermissions { get; set; } = new List<UserPermissionDetailDto>();
    }

    /// <summary>
    /// User Permission Detail DTO
    /// </summary>
    public class UserPermissionDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Module { get; set; }
    }
}
