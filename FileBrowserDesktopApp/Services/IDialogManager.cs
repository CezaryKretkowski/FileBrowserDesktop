using FileBrowserDesktopApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface IDialogManager
    {
       
        Task<bool> ShowDialog(IView view, string title, Action? onOk = null, Action? onCancel = null, string? okCaption = null, string? cancelCaption = null);
    }
}
