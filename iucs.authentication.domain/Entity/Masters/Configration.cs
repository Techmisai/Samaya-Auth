using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iucs.authentication.domain.Entity.Common;

namespace iucs.authentication.domain.Entity.Masters
{
    public class Configration : Base
    {
        public int Id { get; set; }
        public string PrimaryColor { get; set; } = string.Empty;
        public string SecondaryColor { get; set; } = string.Empty;
        public string BackGround { get; set; } = string.Empty;
        public string BodyBackGround { get; set; } = string.Empty;
        public string AButton { get; set; } = string.Empty;
        public string SelectedColor { get; set; } = string.Empty;
        public string Button { get; set; } = string.Empty;
        public string Elevated { get; set; } = string.Empty;
        public string CheckIn { get; set; } = string.Empty;
        public string Check { get; set; } = string.Empty;
        public string CheckOut { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string AppName { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;
        public bool IsApproved { get; set; }
    }
}
