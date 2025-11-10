using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services.Impl
{
    public class DialogManager : IDialogManager
    {
        private IServiceProvider _serviceProvider;
        private List<PopupNotyfication> _popups = new List<PopupNotyfication>();

        public DialogManager(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<bool> ShowDialog(IView view, string title, Func<Dialog, Task>? onOk = null, Func<Dialog, Task>? onCancel = null, string? okCaption = null, string? cancelCaption = null)
        {
            var dialog = _serviceProvider.GetRequiredService<Dialog>();
            dialog.View.Content = view;
            dialog.Title = title;
            dialog.OnOkAction = onOk;
            dialog.OnCancelAction = onCancel;
            dialog.OkButton.Content = okCaption ?? "Ok";
            dialog.CancelButton.Content = cancelCaption ?? "Cancel";
            var root = _serviceProvider.GetRequiredService<MainWindow>();
            dialog.Closing += (s, e) =>
            {
                dialog.View.Content = null;
            };
            return await dialog.ShowDialog<bool>(root);
        }

        public async Task ShowMessageBox(string text,InformationType informationType= InformationType.Info)
        {
            var dialog = _serviceProvider.GetRequiredService<Dialog>();
            var messagebox = _serviceProvider.GetRequiredService<MessageBox>();
            messagebox.Message = text;
            dialog.View.Content = messagebox;
            dialog.Title = informationType.ToCaption();
            dialog.IsMassgeBox = true;
            dialog.SetTitleColor(informationType);
            var root = _serviceProvider.GetRequiredService<MainWindow>();
            await dialog.ShowDialog(root);
        }
        private void ReaordePopUps(uint index) { 
            var list = _popups.Where(x=>x.Index > index);
            list.ToList().ForEach(x=>x.Index -=1);
        }
        public PopupNotyfication GetPopupNotyfication(int reason)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
           
            var x = _popups.SingleOrDefault(x => x.Reason == reason && x.Closing!=true);
            if (x != null) {
                return x;
            }
            
            var popup = _serviceProvider.GetRequiredService<PopupNotyfication>(); 
            popup.Index =(uint)_popups.Count();
            popup.Reason = reason;
            _popups.Add(popup);
            mainWindow.PopUpHost.Children.Add(popup);
            popup.OnClose = () =>
            {
                mainWindow.PopUpHost.Children.Remove(popup);
                _popups.Remove(popup);
                ReaordePopUps(popup.Index);
               
            };
            
            return popup;

        }


        public PopupNotyfication GetPopupNotyfication(PopupReasonEnum reason)
        {
            return  GetPopupNotyfication((int)reason);
        }

        public async Task<bool> ShowYesOrNoMessageBox(string text, InformationType informationType = InformationType.Warning)
        {
            var dialog = _serviceProvider.GetRequiredService<Dialog>();
            var messagebox = _serviceProvider.GetRequiredService<MessageBox>();
            messagebox.Message = text;
            dialog.View.Content = messagebox;
            dialog.Title = informationType.ToCaption();
            
            dialog.SetTitleColor(informationType);
            dialog.OkButton.Content = "Yes";
            dialog.CancelButton.Content = "No";
            var root = _serviceProvider.GetRequiredService<MainWindow>();
            return await dialog.ShowDialog<bool>(root);
            
        }

        
    }
}
