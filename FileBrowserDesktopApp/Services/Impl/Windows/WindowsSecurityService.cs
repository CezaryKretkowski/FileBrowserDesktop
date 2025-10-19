using FileBrowserDesktopApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace FileBrowserDesktopApp.Services.Impl.Windows
{
    public class WindowsSecurityService : ISecurityService
    {
        private const string SettingsFileName = "Settings.bin";
        public bool IsSettingsFileExists()
        {
            return Path.Exists(SettingsFileName);
        }
        public Settings LoadSettings()
        {
            var hashString = File.ReadAllText(SettingsFileName);
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) 
                throw new PlatformNotSupportedException("WindowsSecurityService is only supported on Windows.");
            
            var json = ProtectedData.Unprotect(
                Convert.FromBase64String(hashString),
                null,
                DataProtectionScope.LocalMachine);

            var jsonString = Encoding.UTF8.GetString(json);

            var settings = JsonSerializer.Deserialize<Settings>(jsonString);
            
            if(settings == null)
                throw new Exception("Failed to deserialize settings.");

            return settings;
        }

        public void SaveSettings(Settings settings)
        {
            var jsonString = JsonSerializer.Serialize(settings);

            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                throw new PlatformNotSupportedException("WindowsSecurityService is only supported on Windows.");

            var protectedJson  = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(jsonString),
                null,
                DataProtectionScope.LocalMachine);

            var hashString = Convert.ToBase64String(protectedJson);

            File.WriteAllText(SettingsFileName, hashString);
        }
    }
}
