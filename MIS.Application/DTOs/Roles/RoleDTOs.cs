using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MIS.Application.DTOs.Roles
{
    /// <summary>
    /// Create Role Request DTO
    /// </summary>
    public class CreateRoleRequestDto
    {
        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters")]
        public string Name { get; set; }
    }

    /// <summary>
    /// Update Role Request DTO
    /// </summary>
    public class UpdateRoleRequestDto
    {
        [Required(ErrorMessage = "Role ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 100 characters")]
        public string Name { get; set; }
    }

    /// <summary>
    /// Role Response DTO
    /// </summary>
    public class RoleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PermissionCount { get; set; }
        public int UserCount { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }

    /// <summary>
    /// Role List Item DTO
    /// </summary>
    public class RoleListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PermissionCount { get; set; }
        public int UserCount { get; set; }
    }
}
