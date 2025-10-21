using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace FileBrowserDesktopApp;

public partial class MessageBox : UserControl
{
    private string _message = string.Empty;
    public string Message
    {
        get => _message;
        set { MessageTextBlock.Text = value;_message =value ; }
    }
    public MessageBox()
    {
        InitializeComponent();
    }
}