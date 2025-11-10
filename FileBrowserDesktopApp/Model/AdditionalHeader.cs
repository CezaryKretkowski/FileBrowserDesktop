using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public class AdditionalHeader
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Key { get; set; } = string.Empty;
        private string _value= string.Empty;
        public string Value { get{ return _value; } set=>_value = value; }
        public string ListValue { get { return IsSave ? "**********" : _value; } set => _value = value; }
        public bool IsSave { get; set; }
    }
}
