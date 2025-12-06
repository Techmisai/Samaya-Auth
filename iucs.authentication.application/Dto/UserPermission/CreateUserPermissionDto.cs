using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Dto.Application;
using iucs.authentication.application.Dto.User;

namespace iucs.authentication.application.Dto.UserPermission
{
    public class CreateUserPermissionDto
    {
        public int UserId { get; set; }
        //public CreateUserDto User { get; set; } = default!;

        public int ProjectId { get; set; }
        //public CreateApplicationDto Project { get; set; } = default!;
    }
}
