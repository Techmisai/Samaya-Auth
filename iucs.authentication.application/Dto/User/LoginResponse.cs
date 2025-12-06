using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.application.Dto.Menu;

namespace iucs.authentication.application.Dto.User
{
    public class LoginResponse
    {
        public string Token { get; set; } = default!;
        public string RefreshToken { get; set; } = string.Empty;
        public string EmpCode { get; set; } = default!;
        public List<MenuDto> Menus { get; set; }
    }
}
