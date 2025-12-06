using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.User;

namespace iucs.authentication.application.Dto.UserPermission
{
    public class UpdateUserPermissionDto
    {
        public int UserId { get; set; }
        //public UpdateUserDto User { get; set; } = default!;

        public int ProjectId { get; set; }
        //public UpdateApplicationDto Project { get; set; } = default!;
    }
}
