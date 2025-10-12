using Avalonia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface IThemeSrvice
    {
        public void UpdateTheamPalet(Application application);
        public bool IsDarkMode { get; }
    }
}
