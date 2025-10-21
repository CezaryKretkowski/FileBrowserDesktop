using FileBrowserDesktopApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface ISecurityService
    {
        public Settings LoadSettings();
        public Settings? CurrentSetings { get; }
        public void SaveSettings(Settings settings);
        public bool IsSettingsFileExists();
        public bool IsLoginDataExist();
    }
}
