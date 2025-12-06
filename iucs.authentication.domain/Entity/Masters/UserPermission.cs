using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class UserPermission : Base
    {
        public int UserId { get; set; }
        public User User { get; set; } = default!;

        public int ProjectId { get; set; }
        public Application Project { get; set; } = default!;

        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
    }
}
