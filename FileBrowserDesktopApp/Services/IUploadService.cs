using Avalonia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Services
{
    public interface IUploadService
    {
        Task<bool> UploadFileDilog(Visual sender, string destinationPath);
        Task<bool> UploadFile(string path, string destinationPath);

        Task<bool> UploadFolderDilog(Visual sender, string destinationPath);
        bool IsTaskCompleted { get; }

    }
}
