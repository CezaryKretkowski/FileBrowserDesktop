using Avalonia;
using Avalonia.Controls;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;


namespace FileBrowserDesktopApp
{
    public partial class MainWindow : Window
    {


        private Dictionary<string, IView> _views = new Dictionary<string, IView>();
        public MainWindow()
        {
            InitializeComponent();
            _views.Add("MainView", App.Services.GetRequiredService<MainView>());
            _views.Add("SecondView", App.Services.GetRequiredService<SecondView>());
            ContentHost.Content = _views["MainView"];
            ToolHost.Content = _views["MainView"].ToolBar;
            SizeChanged += OnSizeChanged;
        }

        private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
        {
            var totalWidth = this.Bounds.Width;
            var target = totalWidth * 0.3; 

            if (target < 150) target = 150;
            if (target > 400) target = 400;

            MainGrid.ColumnDefinitions[0].Width = new GridLength(target);
        }

        private void OnMainFrameClick()
        {
            ContentHost.Content = _views["MainView"];
            ToolHost.Content = _views["MainView"].ToolBar;
        }

        private void OnSecondFrameClick()
        {
            ContentHost.Content = _views["SecondView"];
            ToolHost.Content = _views["SecondView"].ToolBar;
        }

        private void TreeView_SelectionChanged(object? sender, Avalonia.Controls.SelectionChangedEventArgs e)
        {
           
        }
    }
}