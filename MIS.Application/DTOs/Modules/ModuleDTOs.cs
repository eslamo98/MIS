using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.Modules
{
    /// <summary>
    /// Create Module Request DTO
    /// </summary>
    public class CreateModuleRequestDto
    {
        [Required(ErrorMessage = "Module name is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Module name must be between 1 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Display name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Display name must be between 1 and 100 characters")]
        public string DisplayName { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        public int OrderIndex { get; set; }
        public bool InitializePermissions { get; set; }
    }

    /// <summary>
    /// Update Module Request DTO
    /// </summary>
    public class UpdateModuleRequestDto
    {
        [Required(ErrorMessage = "Module ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Module name is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Module name must be between 1 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Display name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Display name must be between 1 and 100 characters")]
        public string DisplayName { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        public int OrderIndex { get; set; }
    }

    /// <summary>
    /// Module Response DTO
    /// </summary>
    public class ModuleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
        public int PermissionCount { get; set; }
    }

    /// <summary>
    /// Module List Item DTO
    /// </summary>
    public class ModuleListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public int OrderIndex { get; set; }
        public int PermissionCount { get; set; }
    }
}
