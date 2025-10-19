using Avalonia;
using Avalonia.Controls;
using FileBrowserDesktopApp.Model.UIModel;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace FileBrowserDesktopApp
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        private Dictionary<string, IView> _views = new Dictionary<string, IView>();
        private readonly ISecurityService _securityService;
        private readonly IDialogManager _dialogManager;
        private ObservableCollection<MenuNode> _nodes;
        private ObservableCollection<MenuNode> _staticNodes = new ObservableCollection<MenuNode> { 
            new MenuNode("Settings"),
        };
        public IEnumerable<MenuNode>? Nodes => _nodes.Concat(_staticNodes);


        private MenuNode? _currentNode;
        public MenuNode? CurrentNode
        {
            get => _currentNode; set
            {
                _currentNode = value;
                Console.WriteLine($"CurrentNode changed to: {_currentNode?.Title}");
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            _securityService = App.Services.GetRequiredService<ISecurityService>();
            _dialogManager = App.Services.GetRequiredService<IDialogManager>();
            _views.Add("MainView", App.Services.GetRequiredService<MainView>());
            _views.Add("Settings", App.Services.GetRequiredService<SettingsView>());
            ContentHost.Content = _views["MainView"];
            ToolHost.Content = _views["MainView"].ToolBar;
            SizeChanged += OnSizeChanged;

            _nodes = new ObservableCollection<MenuNode>
            {
                new MenuNode("Animals", new ObservableCollection<MenuNode>
                {
                    new MenuNode("Mammals", new ObservableCollection<MenuNode>
                    {
                        new MenuNode("Lion"), new MenuNode("Cat"), new MenuNode("Zebra")
                    })
                })
            };
            this.DataContext = this;
            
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

        private async void Refreash(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {

           await _dialogManager.ShowDialog(_views["Settings"], "Settings");
        }

        #region INotifyPropertyChanged Implementation
        public new event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion
    }
}