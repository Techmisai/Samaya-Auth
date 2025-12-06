using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.application.Dto.UserMenuPermission
{
    public class UserMenuPermissionDto
    {
        public int UserMenuPermissionId { get; set; }
        public int UserId { get; set; }
        public int MenuId { get; set; }
        public int PermissionId { get; set; }
    }
}
