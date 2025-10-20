using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using FileBrowserDesktopApp.Services;
using System;

namespace FileBrowserDesktopApp.Services.Impl.Windows
{
    public class WindowsThemeService : IThemeSrvice
    {
        public bool IsDarkMode { get; set; } = false;

        public void UpdateTheamPalet(Application application)
        {
            var theme = Application.Current?.ActualThemeVariant;

            if (theme == null)
            {
                SetDarkTheme(application);
                return;
            }

            if (theme == ThemeVariant.Dark)
            {
                SetDarkTheme(application);
                IsDarkMode = true;
            }
            else
            {
                SetLightTheme(application);
                IsDarkMode = false;
            }
        }

        private void SetDarkTheme(Application application)
        {
            application.Resources["PrimaryBackground"] = new SolidColorBrush(Color.Parse("#191919"));
            application.Resources["PrimaryText"] = new SolidColorBrush(Colors.White);
            application.Resources["ButtonBackground"] = new SolidColorBrush(Color.Parse("#2D2D2D"));
            application.Resources["ButtonText"] = new SolidColorBrush(Colors.White);
            application.Resources["Spliter"] = new SolidColorBrush(Color.Parse("#2b2b2b"));


        }

        private void SetLightTheme(Application application)
        {
            application.Resources["PrimaryBackground"] = new SolidColorBrush(Colors.White);
            application.Resources["PrimaryText"] = new SolidColorBrush(Colors.Black);
            application.Resources["ButtonBackground"] = new SolidColorBrush(Color.Parse("#E0E0E0"));
            application.Resources["ButtonText"] = new SolidColorBrush(Colors.Black);
            application.Resources["Spliter"] = new SolidColorBrush(Color.Parse("#d6d6d6"));
        }
    }
}