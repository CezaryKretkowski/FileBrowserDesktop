using Avalonia;
using Avalonia.Controls;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Model.UIModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface IFileBrowserService
    {
        public Task<bool> Login(Settings settings);
        public bool IsAutenticated();
        public Task<ResourcesResponseModel?> GetResources(Settings settings, string? path = null);
        public Task<List<MenuNode>> GetMenuNodes(Settings settings,string path);
        Task<bool> OnUploadFileTask(string path, string destinationPath, PopupNotyfication popup);
        Task<bool> OnUploadFileTask(string path, string destinationPath);
        Task<bool> DownloadFile(DownloadModel downloadModel, PopupNotyfication popup);
        Task<bool> CreateFolder(string path, string folderName);
        Task<bool> IsFolderExist(string path);
        Task<bool> RenameFile(Item item, string destinationPath, bool overwrite=false);
        Task<bool> DeleteFile(Item item);
        Task<bool> DeleteFile(string path);

    }
}
