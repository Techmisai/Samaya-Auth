using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class User : Base
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string EmpCode { get; set; } = default!;
        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public ICollection<UserModulePermission> UserModulePermissions { get; set; } = new List<UserModulePermission>();
        public ICollection<UserMenuPermission> UserMenuPermissions { get; set; } = new List<UserMenuPermission>();
    }
}
