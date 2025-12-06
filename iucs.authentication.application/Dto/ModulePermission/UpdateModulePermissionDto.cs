using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Masters;

namespace iucs.authentication.application.Dto.ModulePermission
{
    public class UpdateModulePermissionDto
    {
        public int UserId { get; set; }

        public int ModuleId { get; set; }

        public int PermissionId { get; set; }
    }
}
