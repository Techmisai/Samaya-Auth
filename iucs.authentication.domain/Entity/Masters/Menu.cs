using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Menu : Base
    {
        [Key]
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? Url { get; set; }
        public int? ParentId { get; set; }
        public int OrderNo { get; set; }
        public Menu? Parent { get; set; }
        public int ApplicationId { get; set; }
        public string? SubHeading { get; set; }
        public ICollection<Menu> Children { get; set; } = new List<Menu>();
    }
}
