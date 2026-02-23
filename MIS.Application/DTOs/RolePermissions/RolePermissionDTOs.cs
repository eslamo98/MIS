using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.RolePermissions
{
    /// <summary>
    /// Assign Permission to Role Request DTO
    /// </summary>
    public class AssignPermissionToRoleRequestDto
    {
        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public int PermissionId { get; set; }
    }

    /// <summary>
    /// Assign Multiple Permissions to Role Request DTO
    /// </summary>
    public class AssignMultiplePermissionsToRoleRequestDto
    {
        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Permission IDs are required")]
        [MinLength(1, ErrorMessage = "At least one permission must be selected")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }

    /// <summary>
    /// Remove Permission from Role Request DTO
    /// </summary>
    public class RemovePermissionFromRoleRequestDto
    {
        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Permission ID is required")]
        public int PermissionId { get; set; }
    }

    /// <summary>
    /// Role Permission Response DTO
    /// </summary>
    public class RolePermissionResponseDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int PermissionId { get; set; }
        public string PermissionName { get; set; }
        public string PermissionCode { get; set; }
        public string ModuleName { get; set; }
        public string ActionTypeName { get; set; }
    }

    /// <summary>
    /// Role with Permissions DTO
    /// </summary>
    public class RoleWithPermissionsDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public List<RolePermissionDetailDto> Permissions { get; set; } = new List<RolePermissionDetailDto>();
    }

    /// <summary>
    /// Role Permission Detail DTO
    /// </summary>
    public class RolePermissionDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Module { get; set; }
    }
}
