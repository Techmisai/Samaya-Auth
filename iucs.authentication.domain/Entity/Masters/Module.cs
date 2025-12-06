using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Module : Base
    {
        [Key]
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = default!;

        public int ProjectId { get; set; }
        public Application Project { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;

        public ICollection<UserModulePermission> UserModulePermissions { get; set; } = new List<UserModulePermission>();
        public ICollection<RoleModulePermission> RoleModulePermissions { get; set; } = new List<RoleModulePermission>();
    }
}
