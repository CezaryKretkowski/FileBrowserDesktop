using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;

namespace FileBrowserDesktopApp;

public partial class MainView : UserControl,IView
{
    private object? _toolBar;
    public MainView()
    {
        InitializeComponent();
        _toolBar = App.Services.GetRequiredService<MainViewTools>();
    }

    public object? ToolBar => _toolBar;
}