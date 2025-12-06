using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Client : Base
    {
        [Key]
        public int ClientId { get; set; }
        public string ClientName { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string BussinesName { get; set; } = default!;
        public bool IsAttendentPurchase { get; set; }
        public bool IsKitchenPurchase { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<UserMenuPermission> UserMenuPermissions { get; set; } = new List<UserMenuPermission>();
        public ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; } = new List<RoleMenuPermission>();
        public ICollection<UserModulePermission> UserModulePermissions { get; set; } = new List<UserModulePermission>();
        public ICollection<RoleModulePermission> RoleModulePermissions { get; set; } = new List<RoleModulePermission>();
    }
}
