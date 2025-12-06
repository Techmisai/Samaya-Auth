using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Application : Base
    {
        [Key]
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}
