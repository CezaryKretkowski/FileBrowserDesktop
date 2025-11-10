using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
   
    public class AdditionalHeader
    {   private const  string SecretValue = "**********";
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Key { get; set; } = string.Empty;
        private string _value= string.Empty;
        public string Value { get{ return _value; } set=>_value = value; }
        public string ListValue { get { return IsSave ? SecretValue : _value; } set{ if (!value.Equals(SecretValue) && !value.Contains("**")) _value = value; } }
        public bool IsSave { get; set; }
    }
}
