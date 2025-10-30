using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class DownloadModel
    {
        public Item Item { get; set; }
        public IStorageFile StorageFile { get; set; }
    }
}
