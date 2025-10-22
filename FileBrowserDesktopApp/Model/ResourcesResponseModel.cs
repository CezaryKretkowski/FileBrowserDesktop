using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class ResourcesResponseModel
    {
        public List<Item> Items { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public bool IsDir { get; set; }
        public long Size { get; set; }
        public DateTime Modified { get; set; }
        public string Extension { get; set; }
        public bool IsSymlink { get; set; }
        public string Type { get; set; }
        public long Mode { get; set; }
        public int NumDirs { get; set; }
        public int NumFiles { get; set; }
        public Sorting Sorting { get; set; }
    }
}
