using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class RoleMenuPermission :  Base
    {
        [Key]
        public int RoleMenuPermissionId { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;

        public int MenuId { get; set; }
        public Menu Menu { get; set; } = default!;

        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
    }
}
