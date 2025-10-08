using Avalonia.Controls;
using System.Collections.Generic;


namespace FileBrowserDesktopApp
{
    public partial class MainWindow : Window
    {
       

        private Dictionary<string, object> _views = new Dictionary<string, object>();
        public MainWindow()
        {
            InitializeComponent();
            _views.Add("MainView", new MainView());
            _views.Add("SecondView", new SecondView());
            ContentHost.Content = _views["MainView"];
        }

        private void OnMainFrameClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ContentHost.Content = _views["MainView"];
        }

        private void OnSecondFrameClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            ContentHost.Content = _views["SecondView"];
        }
    }
}