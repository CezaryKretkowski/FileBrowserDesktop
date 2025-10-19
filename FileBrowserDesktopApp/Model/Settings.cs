using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class Settings
    {
        public string ServerUrl { get; set; } = "http://";
        public string UserName { get; set; } = "admin";
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; } = false;
        public Dictionary<string,string> AdditionalHeaders { get; set; } = new Dictionary<string, string>();

    }
}
