using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp.Model
{
    public enum InformationType
    {
        Info,
        Warning,
        Error
    }

    public static class InformationTypeExtensions
    {
        public static string ToCaption(this InformationType type)
        {
            return type switch
            {
                InformationType.Info => "Information",
                InformationType.Warning => "Warning",
                InformationType.Error => "Error",
                _ => "Information"
            };
        }
    }
}
