using Avalonia;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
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
        Task ShowMessageBox(string text, InformationType type = InformationType.Info);
        Task<bool> ShowYesOrNoMessageBox(string text, InformationType informationType = InformationType.Warning);
        Task<bool> ShowDialog(IView view, string title, Func<Dialog, Task>? onOk = null, Func<Dialog, Task>? onCancel = null, string? okCaption = null, string? cancelCaption = null);
        PopupNotyfication GetPopupNotyfication(int reason);
        PopupNotyfication GetPopupNotyfication(PopupReasonEnum reason);
    }
}
