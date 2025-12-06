using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.application.Dto.Module
{
    public class UpdateModuleDto
    {
        public string ModuleName { get; set; } = default!;

        public int ProjectId { get; set; }
    }
}
