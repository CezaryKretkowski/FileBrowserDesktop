using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Services.Impl;
using FileBrowserDesktopApp.Services.Impl.Windows;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace FileBrowserDesktopApp
{
    public partial class App : Application
    {
        public static ServiceProvider Services { get; private set; } = null!;
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var services = new ServiceCollection();
            services.AddSingleton<Application>(this);
            services.AddSingleton<IFileBrowserService, FileBrowserService>();
            services.AddSingleton<IDialogManager, DialogManager>();
            services.AddSingleton<IUploadService, UploadService>();
            services.AddSingleton<IDonwloadService, DownloadService>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainViewTools>();
            services.AddSingleton<MainView>();
            services.AddSingleton<SettingsView>();
            services.AddSingleton<SettingsToolView>();
            services.AddSingleton<SecondView>();
            services.AddTransient<Dialog>();
            services.AddTransient<MessageBox>();
            services.AddTransient<PopupNotyfication>();

            if (OperatingSystem.IsWindows())
            {
                services.AddSingleton<IThemeSrvice, WindowsThemeService>();
                services.AddSingleton<ISecurityService, WindowsSecurityService>();
            }
            Services = services.BuildServiceProvider();

            ActualThemeVariantChanged += (s, e) =>
            {
                UpdateTheme();
            };

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = Services.GetRequiredService<MainWindow>();
            }
            UpdateTheme();
            base.OnFrameworkInitializationCompleted();
        }

        private void UpdateTheme() {
            var themeService = Services.GetRequiredService<IThemeSrvice>();
            themeService.UpdateTheamPalet(this);
        }
    }
}