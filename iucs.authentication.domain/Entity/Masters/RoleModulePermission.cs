using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class RoleModulePermission : Base
    {
        [Key]
        public int RoleModulePermissionId { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;

        public int ModuleId { get; set; }
        public Module Module { get; set; } = default!;

        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
    }
}
