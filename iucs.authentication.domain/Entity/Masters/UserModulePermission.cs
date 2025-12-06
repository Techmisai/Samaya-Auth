using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class UserModulePermission : Base
    {
        [Key]
        public int UserModulePermissionId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = default!;

        public int ModuleId { get; set; }
        public Module Module { get; set; } = default!;

        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
    }
}
