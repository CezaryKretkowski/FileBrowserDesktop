using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Views;

namespace FileBrowserDesktopApp;

public partial class StringValueDialog : UserControl,IView
{
    public StringValueDialog()
    {
        InitializeComponent();
    }

    public object? ToolBar => null;
}