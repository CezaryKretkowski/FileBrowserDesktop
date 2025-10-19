using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services.Impl
{
    public class DialogManager : IDialogManager
    {
        private IServiceProvider _serviceProvider;
        public DialogManager(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task<T> ShowDialogAsync<T>(IView view, string title, Action? onOk = null, Action? onCancel = null, string? okCaption = null, string? cancelCaption = null)
        {
            var dialog = _serviceProvider.GetRequiredService<Dialog>();
            dialog.View.Content = view;

            dialog.Title = title;
            var root = _serviceProvider.GetRequiredService<MainWindow>();
            dialog.Closing += (s, e) =>
            {
                dialog.View.Content = null;
            };
            return await dialog.ShowDialog<T>(root);
        }

        public async Task ShowDialog(IView view, string title, Action? onOk = null, Action? onCancel = null, string? okCaption = null, string? cancelCaption = null)
        {
            var dialog = _serviceProvider.GetRequiredService<Dialog>();
            dialog.View.Content = view;

            dialog.Title = title;
            var root = _serviceProvider.GetRequiredService<MainWindow>();
            dialog.Closing += (s, e) =>
            {
                dialog.View.Content = null;
            };
            await dialog.ShowDialog(root);
        }
    }
}
