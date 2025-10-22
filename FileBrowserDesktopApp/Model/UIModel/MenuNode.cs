using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FileBrowserDesktopApp.Model.UIModel
{
    public class MenuNode
    {
        public ObservableCollection<MenuNode>? SubNodes { get; set; }
        public string Title { get; }
        public string Path { get; set; } = string.Empty;
        public Bitmap IconBitmap{ get; set; } = new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/file.png")));

        public MenuNode(string title)
        {
            Title = title;
            SubNodes = new ObservableCollection<MenuNode>();
        }

        public MenuNode(string title, ObservableCollection<MenuNode> subNodes)
        {
            Title = title;
            SubNodes = subNodes;
        }

        public MenuNode(string title,Bitmap bitmap ,ObservableCollection<MenuNode> subNodes)
        {
            Title = title;
            SubNodes = subNodes;
            IconBitmap = bitmap;
        }
        public MenuNode(string title, Bitmap bitmap)
        {
            Title = title;
            SubNodes = new ObservableCollection<MenuNode>();
            IconBitmap = bitmap;
        }
    }
}
