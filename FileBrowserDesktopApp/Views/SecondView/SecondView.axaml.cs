using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Views;

namespace FileBrowserDesktopApp;

public partial class SecondView : UserControl,IView
{
    public SecondView()
    {
        InitializeComponent();
    }

    public object? ToolBar => null;
}