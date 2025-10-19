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
        public ObservableCollection<MenuNode>? SubNodes { get; }
        public string Title { get; }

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
    }
}
