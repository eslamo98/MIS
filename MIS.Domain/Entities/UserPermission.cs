using System;
using System.Collections.Generic;
using System.Text;

namespace MIS.Domain.Entities
{
    public class UserPermission
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
    }
}
