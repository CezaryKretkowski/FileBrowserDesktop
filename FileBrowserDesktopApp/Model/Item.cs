using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class Item
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public bool IsDir { get; set; }
        public long Size { get; set; }
        public DateTime Modified { get; set; }
        public string Extension { get; set; }
        public bool IsSymlink { get; set; }
        public string Type { get; set; }
        public long Mode { get; set; }

        public Bitmap Bitmap
        {
            get
            {

                var folder = new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png")));
                var file = new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/file.png")));

                return IsDir ? folder : file;

            }
        }
    }
}
