using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class Settings
    {
        public string ServerUrl { get; set; } = string.Empty;
        public string UserName { get; set; } = "admin";
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; } = false;
        public List<AdditionalHeader> AdditionalHeaders { get; set; } = new List<AdditionalHeader>();

    }
}
