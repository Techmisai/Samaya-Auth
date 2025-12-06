using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.domain.Entity.Common
{
    public class Base
    {
        public DateTime Createdat { get; set; } = DateTime.UtcNow;
        public DateTime Updatedat { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
