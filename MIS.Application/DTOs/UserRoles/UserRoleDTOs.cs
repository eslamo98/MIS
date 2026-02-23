using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MIS.Application.DTOs.UserRoles
{
    public class AssignRoleToUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role ID is required")]
        public int RoleId { get; set; }
    }

    public class AssignMultipleRolesToUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role IDs are required")]
        [MinLength(1, ErrorMessage = "At least one role must be selected")]
        public List<int> RoleIds { get; set; } = new List<int>();
    }

    public class UserRoleResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class UserWithRolesDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public List<UserRoleDetailDto> Roles { get; set; } = new List<UserRoleDetailDto>();
    }

    public class UserRoleDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
