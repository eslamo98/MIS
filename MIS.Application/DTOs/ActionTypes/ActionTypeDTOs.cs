using System.ComponentModel.DataAnnotations;

namespace MIS.Application.DTOs.ActionTypes
{
    /// <summary>
    /// Create ActionType Request DTO
    /// </summary>
    public class CreateActionTypeRequestDto
    {
        [Required(ErrorMessage = "Action type name is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Action type name must be between 1 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Display name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Display name must be between 1 and 100 characters")]
        public string DisplayName { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        public int OrderIndex { get; set; }
    }

    /// <summary>
    /// Update ActionType Request DTO
    /// </summary>
    public class UpdateActionTypeRequestDto
    {
        [Required(ErrorMessage = "Action type ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Action type name is required")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Action type name must be between 1 and 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Display name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Display name must be between 1 and 100 characters")]
        public string DisplayName { get; set; }

        [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
        public string Description { get; set; }

        public int OrderIndex { get; set; }
    }

    /// <summary>
    /// ActionType Response DTO
    /// </summary>
    public class ActionTypeResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public int OrderIndex { get; set; }
        public int PermissionCount { get; set; }
    }

    /// <summary>
    /// ActionType List Item DTO
    /// </summary>
    public class ActionTypeListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public int OrderIndex { get; set; }
        public int PermissionCount { get; set; }
    }
}
