
namespace MIS.Domain.Entities
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }

        // Foreign Keys
        public int ModuleId { get; set; }
        public int ActionTypeId { get; set; }

        // Navigation Properties
        public virtual Module Module { get; set; }
        public virtual ActionType ActionType { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public virtual ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    }
}
