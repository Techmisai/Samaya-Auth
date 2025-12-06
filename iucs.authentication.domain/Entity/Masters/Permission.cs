using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Permission : Base
    {
        [Key]
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = default!;  // Values like "View", "Create", "Edit", "Delete"

        public ICollection<UserModulePermission> UserModulePermissions { get; set; } = new List<UserModulePermission>();
        public ICollection<RoleModulePermission> RoleModulePermissions { get; set; } = new List<RoleModulePermission>();
    }
}
