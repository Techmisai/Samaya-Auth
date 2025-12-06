using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.application.Dto.ModulePermission
{
    public class ModulePermissionDto
    {
        public int UserModulePermissionId { get; set; }

        public int UserId { get; set; }

        public int ModuleId { get; set; }

        public int PermissionId { get; set; }
    }
}
