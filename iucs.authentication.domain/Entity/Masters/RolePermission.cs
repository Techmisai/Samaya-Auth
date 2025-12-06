using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class RolePermission : Base
    {
        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
    }
}
