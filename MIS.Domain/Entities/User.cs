using MIS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MIS.Domain.Entities
{
    public class User : BaseEntity<int>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string HashPassword { get; set; }
        public StatusEnum Status { get; set; }
        public bool IsActive { get; set; }
        public string Nickname { get; set; }
        public DateTime LastLogin { get; set; }
        public string? AvatarUrl { get; set; } = null;
        public string? PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public string? Description { get; set; }
        public string? SecurityStamp { get; set; }

        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
