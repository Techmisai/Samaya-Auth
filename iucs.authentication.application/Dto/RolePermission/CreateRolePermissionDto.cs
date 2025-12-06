using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.application.Dto.RolePermission
{
    public class CreateRolePermissionDto
    {
        public int RoleId { get; set; }
        public int ApplicationId { get; set; }
    }
}
