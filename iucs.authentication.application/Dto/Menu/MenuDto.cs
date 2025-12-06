using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iucs.authentication.application.Dto.Menu
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? Url { get; set; }
        public int? ParentId { get; set; }
        public int ApplicationId { get; set; }
        public string? SubHeading { get; set; }
        public int OrderNo { get; set; }
        public List<MenuDto> Children { get; set; } = new();
    }
}
