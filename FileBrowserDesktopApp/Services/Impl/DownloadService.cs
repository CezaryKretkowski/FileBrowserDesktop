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

namespace FileBrowserDesktopApp.Services.Impl
{
    public  class DownloadService:IDonwloadService
    {
        private object _lock = new object();
        private Queue<DownloadModel> StorageFiles = new Queue<DownloadModel>();
        private List<DownloadModel> Downloads = new List<DownloadModel>();
        private int _currentDownland = 0;
        private int _queCountDownland = 0;
        private Task? _dowlandTask;
        private readonly IServiceProvider _serviceProvider;
        private readonly IFileBrowserService _fileBrowserService;

        public bool IsTaskCompleted => _dowlandTask==null?true:_dowlandTask.IsCompleted;

        public DownloadService(IServiceProvider serviceProvider, IFileBrowserService fileBrowserService)
        {
            _serviceProvider = serviceProvider;
            _fileBrowserService = fileBrowserService;
        }

        public async Task OnDownloadFile(PopupNotyfication popup)
        {
            int count = StorageFiles.Count;
            DownloadModel? file;
            try
            {
                while (count > 0)
                {
                    lock (_lock)
                    {
                        file = StorageFiles.Dequeue();

                    }
                    Downloads.Add(file);
                    await _fileBrowserService.DownloadFile(file, popup);
                    lock (_lock)
                    {
                        count = StorageFiles.Count;
                        _currentDownland++;

                    }
                    await popup.UpdatePopUpMessage($"Download file {_currentDownland}/{_queCountDownland}");

                }

                await popup.UpdatePopUpMessage($"Total downloaded files {_currentDownland - 1}!");
                await popup.ClosePopup();
                Downloads.Clear();
            }
            catch (OperationCanceledException ) {
                foreach (var item in Downloads)
                {
                    var filePath = item.StorageFile.Path.LocalPath;
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath); 
                    }
        
                }
                Downloads.Clear();
            }
        }
        public async Task<bool> SaveFileDialog(Visual sender, Item item)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            var dialogManager = _serviceProvider.GetRequiredService<IDialogManager>();
            var topLevel = TopLevel.GetTopLevel(sender);
            if (topLevel == null)
                return false;

            var sugestedFileName = item.Name;
            if (item.IsDir == true)
            {
                sugestedFileName += ".zip";
            }

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save File",
                SuggestedFileName = $"{sugestedFileName}"

            });

            if (file is not null)
            {
                lock (_lock)
                {

                    StorageFiles.Enqueue(new DownloadModel { StorageFile = file, Item = item });

                }
                var popUp = dialogManager.GetPopupNotyfication(PopupReasonEnum.Download);
                if (!popUp.IsOpen)
                {
                    await popUp.ShowPopup();
                    _currentDownland = 1;
                    _queCountDownland = 0;
                    _dowlandTask = Task.Run(() => OnDownloadFile(popUp));

                }
                _queCountDownland++;
                await popUp.UpdatePopUpMessage($"Download file {_currentDownland}/{_queCountDownland}");
                return true;
            }
            return false;
        }
    }
}
