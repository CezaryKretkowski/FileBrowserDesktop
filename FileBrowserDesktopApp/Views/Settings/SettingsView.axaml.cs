using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;

namespace FileBrowserDesktopApp;

public partial class SettingsView : UserControl,IView
{
    private object? _toolBar;
    private readonly ISecurityService _securityService;
    public SettingsView()
    {
        InitializeComponent();
        _toolBar = App.Services.GetRequiredService<SettingsToolView>();
        _securityService = App.Services.GetRequiredService<ISecurityService>();
    }

    public object? ToolBar => _toolBar;
}