using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MIS.Application.DTOs.Permissions
{
    /// <summary>
    /// Create Permission Request DTO
    /// </summary>
    public class CreatePermissionRequestDto
    {
        [Required(ErrorMessage = "Permission name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission name must be between 2 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Permission code is required")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Permission code must be between 1 and 20 characters")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Module ID is required")]
        public int ModuleId { get; set; }

        [Required(ErrorMessage = "Action Type ID is required")]
        public int ActionTypeId { get; set; }
    }

    /// <summary>
    /// Update Permission Request DTO
    /// </summary>
    public class UpdatePermissionRequestDto
    {
        [Required(ErrorMessage = "Permission ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Permission name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Permission name must be between 2 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Permission code is required")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Permission code must be between 1 and 20 characters")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Module ID is required")]
        public int ModuleId { get; set; }

        [Required(ErrorMessage = "Action Type ID is required")]
        public int ActionTypeId { get; set; }
    }

    /// <summary>
    /// Permission Response DTO
    /// </summary>
    public class PermissionResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ActionTypeId { get; set; }
        public string ActionTypeName { get; set; }
        public int RoleCount { get; set; }
        public int UserCount { get; set; }
    }

    /// <summary>
    /// Permission List Item DTO
    /// </summary>
    public class PermissionListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int ActionTypeId { get; set; }
        public string ActionTypeName { get; set; }
        public int RoleCount { get; set; }
        public int UserCount { get; set; }
    }
}
