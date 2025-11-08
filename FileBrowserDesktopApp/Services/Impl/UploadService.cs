using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services.Impl
{
    public class UploadService : IUploadService
    {
        private object _lock = new object();
        private int _currentUpload = 0;
        private int _queCountUpload = 0;
        private Queue<UploadModel> UploadFiles = new Queue<UploadModel>();
        private Task? _UploadTask;
        private readonly IServiceProvider _serviceProvider;
        private readonly IFileBrowserService _fileBrowserService;

        public UploadService(IServiceProvider serviceProvider, IFileBrowserService fileBrowserService)
        {
            _serviceProvider = serviceProvider;
            _fileBrowserService = fileBrowserService;
        }
        private Dictionary<string, string> GetFileStructure(List<string> files, string mainDir)
        {
            var fileStructure = new Dictionary<string, string>();

            foreach (var item in files)
            {
                string fixedPath = item.Replace('\\', '/');
                var desinationPath = fixedPath.Substring(fixedPath.IndexOf(mainDir));
                var filName = Path.GetFileName(fixedPath);
                var dirPath = desinationPath.Substring(0, desinationPath.Length - filName.Length).TrimEnd('/');
                fileStructure.Add(fixedPath, dirPath);
            }
            return fileStructure;
        }
        private List<string> GetAllDirectoriesStructure(string path, string currentDirectoryName, List<string> files)
        {
            var directories = new List<string>();
            files.AddRange(Directory.GetFiles(path));
            foreach (var dir in Directory.GetDirectories(path))
            {
                var dirInfo = new DirectoryInfo(dir);
                var dirPath = currentDirectoryName + "/" + dirInfo.Name;
                directories.Add(dirPath);
                directories.AddRange(GetAllDirectoriesStructure(dir, dirPath,files));
            }

            return directories;
        }
        private List<string> GetAllDirsStructure(string path, List<string> files)
        {

            var currentDirectory = new DirectoryInfo(path).Name;
            var dirs = GetAllDirectoriesStructure(path, currentDirectory, files);
            dirs.Insert(0, currentDirectory);
            return dirs;
        }

        public async Task<bool> UploadFolder(string path, string destinationPath, PopupNotyfication popup)
        {
            var dirInfo = new DirectoryInfo(path);
            var dirName = dirInfo.Name;
            if (!destinationPath.EndsWith("/")) { 
                destinationPath += "/";
            }
            var isFolderExist = await _fileBrowserService.IsFolderExist(destinationPath + dirName);

            if (isFolderExist)
            {
                throw new Exception("Folder already exist!");
            }
            var files = new List<string>();
            var directories = GetAllDirsStructure(path,files);
            var fileStructure = GetFileStructure(files, dirName);
            foreach (var dirs in directories)
            {
                await _fileBrowserService.CreateFolder(destinationPath, dirs);
            }
            var progresStep = 100.0f / fileStructure.Count;
            var currentProgres = 0.0f;
            foreach (var file in fileStructure)
            {
                currentProgres += progresStep;
                var destPath = destinationPath + "/" + file.Value;
                await _fileBrowserService.OnUploadFileTask(file.Key, destinationPath+destPath);
                await popup.UpdateProgrsBar(currentProgres);
            }
            await popup.UpdateProgrsBar(100.0f);
         

            return true;
        }
        public async Task<bool> OnUploadFile(PopupNotyfication popup)
        {
            int count = UploadFiles.Count;
            UploadModel? file;


            try
            {
                while (count > 0)
                {
                    lock (_lock)
                    {
                        file = UploadFiles.Dequeue();
                    }


                    var isDir = System.IO.File.GetAttributes(file.SourcePath).HasFlag(FileAttributes.Directory);

                    if (!isDir)
                    {
                        await _fileBrowserService.OnUploadFileTask(file.SourcePath, file.DestinationPath, popup);
                    }
                    else
                    {
                        await UploadFolder(file.SourcePath, file.DestinationPath,popup);
                    }
                    lock (_lock)
                    {
                        count = UploadFiles.Count;
                        _currentUpload++;
                    }
                    popup.UpdatePopUpMessage($"Upload file {_currentUpload}/{_queCountUpload}").Wait();
                }
                await popup.UpdatePopUpMessage($"Total uploaded files {_currentUpload - 1}!");
                await popup.ClosePopup();
            }
            catch (Exception ex)
            {
                _currentUpload = 0;
                _queCountUpload = 0;
                UploadFiles.Clear();
                await popup.ClosePopup();
                throw new Exception(ex.Message, ex);
            }
            return true;
        }
        public async Task<bool> UploadFile(string path, string destinationPath)
        {

            var dialogService = _serviceProvider.GetRequiredService<IDialogManager>();
            var popup = dialogService.GetPopupNotyfication(PopupReasonEnum.Upload);
            //dodajemy do listy
            var upload = new UploadModel { SourcePath = path, DestinationPath = destinationPath };


            lock (_lock)
            {
                UploadFiles.Enqueue(upload);
            }
            if (!popup.IsOpen)
            {
                await popup.ShowPopup();
                _currentUpload = 1;
                _queCountUpload = 0;
                _UploadTask = Task.Run(() => OnUploadFile(popup));
            }
            _queCountUpload++;
            await popup.UpdatePopUpMessage($"Uploading file {_currentUpload}/{_queCountUpload}");


            return true;
        }

        public async Task<bool> UploadFileDilog(Visual sender, string destinationPath)
        {
            var topLevel = TopLevel.GetTopLevel(sender);
            if (topLevel == null)
                return false;

            var filles = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Select files to upload",
                AllowMultiple = false
           
            });
            var file = filles.FirstOrDefault();

            if (file == null)
                return false;
            var path = Uri.UnescapeDataString(file.Path.AbsolutePath);
            if (!string.IsNullOrEmpty(destinationPath) && !destinationPath.StartsWith("/"))
            {
                destinationPath = "/" + destinationPath;
            }
            return await UploadFile(path, destinationPath);
        }


        public async Task<bool> UploadFolderDilog(Visual sender, string destinationPath)
        {
            var topLevel = TopLevel.GetTopLevel(sender);
            if (topLevel == null)
                return false;

            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Select files to upload",
                AllowMultiple = false

            });
            var folder = folders.FirstOrDefault();

            if (folder == null)
                return false;
            var path = Uri.UnescapeDataString(folder.Path.AbsolutePath);
            if (!string.IsNullOrEmpty(destinationPath) && !destinationPath.StartsWith("/"))
            {
                destinationPath = "/" + destinationPath;
            }
            return await UploadFile(path, destinationPath);
        }

    }
}
