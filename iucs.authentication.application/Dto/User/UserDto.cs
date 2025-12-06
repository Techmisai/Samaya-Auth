using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Dto.Role;
using iucs.authentication.application.Dto.UserPermission;
using iucs.authentication.domain.Entity;
using iucs.authentication.domain.Entity.Masters;

namespace iucs.authentication.application.Dto.User
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = default!;
        public string EmpCode { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int RoleId { get; set; }
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public RoleDto Role { get; set; } = default!;
        public ICollection<UserPermissionDto> UserPermissions { get; set; } = new List<UserPermissionDto>();
    }
}
