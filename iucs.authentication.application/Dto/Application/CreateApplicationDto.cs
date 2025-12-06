using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Dto.UserPermission;

namespace iucs.authentication.application.Dto.Application
{
    public class CreateApplicationDto
    {
        public string ProjectName { get; set; } = default!;
    }
}
