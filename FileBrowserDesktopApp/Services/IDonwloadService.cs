using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface IDonwloadService
    {
        Task OnDownloadFile(PopupNotyfication popup);
        
        Task<bool> SaveFileDialog(Visual sender, Item item);
        
        bool IsTaskCompleted { get; }
    }
}
