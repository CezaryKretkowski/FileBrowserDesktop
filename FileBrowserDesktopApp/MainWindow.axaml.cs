using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using FileBrowserDesktopApp.Model;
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
        private readonly IThemeSrvice _themeService;
        private ObservableCollection<MenuNode> _nodes;
        private ObservableCollection<MenuNode> _staticNodes;
        public IEnumerable<MenuNode>? Nodes => _nodes.Concat(_staticNodes);


        private MenuNode? _currentNode;
        public MenuNode? CurrentNode
        {
            get => _currentNode; set
            {
                _currentNode = value;
                OnCurrentItemChanged();
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            _securityService = App.Services.GetRequiredService<ISecurityService>();
            _dialogManager = App.Services.GetRequiredService<IDialogManager>();
            _themeService = App.Services.GetRequiredService<IThemeSrvice>();
            _views.Add("MainView", App.Services.GetRequiredService<MainView>());
            _views.Add("Settings", App.Services.GetRequiredService<SettingsView>());
            ContentHost.Content = _views["MainView"];
            ToolHost.Content = _views["MainView"].ToolBar;
            SizeChanged += OnSizeChanged;

            _nodes = new ObservableCollection<MenuNode>
            {
                new MenuNode("Animals",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))), new ObservableCollection<MenuNode>
                {
                    new MenuNode("Mammals",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))), new ObservableCollection<MenuNode>
                    {
                        new MenuNode("Lion",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png")))) ,
                        new MenuNode("cat",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png")))) ,
                        new MenuNode("puma",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))))
                    })
                })
            };
            _staticNodes = new ObservableCollection<MenuNode> {
                new MenuNode("Settings",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/settings.png"))) ),
        }
            ;
            this.DataContext = this;

        }

        protected override async void OnOpened(EventArgs e)
        {

            base.OnOpened(e);
            try
            {   var settingsView = (SettingsView)_views["Settings"];
                if (_securityService.IsSettingsFileExists())
                {
                    settingsView.Settings =_securityService.LoadSettings();
                }

                await Refreash();
            }
            catch(Exception ex)
            {
                await _dialogManager.ShowMessageBox($"Error opening settings dialog: {ex.Message}", InformationType.Error);
            }

            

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

        }

        public void OnCurrentItemChanged()
        {
            if (_currentNode?.Title == "Settings")
            {
                ContentHost.Content = _views["Settings"];
                ToolHost.Content = _views["Settings"].ToolBar;
            }
            else
            {
                ContentHost.Content = _views["MainView"];
                ToolHost.Content = _views["MainView"].ToolBar;
            }
        }
        private void OnSecondFrameClick()
        {
            ContentHost.Content = _views["SecondView"];
            ToolHost.Content = _views["SecondView"].ToolBar;
        }

        private async Task Refreash()
        {
            if (!_securityService.IsSettingsFileExists() || !_securityService.IsLoginDataExist())
            {
                try
                {
                    var settingsView = (SettingsView)_views["Settings"];
                    await _dialogManager.ShowDialog(_views["Settings"], "Settings", async (x) =>
                    {

                        x.PreventClose = !await settingsView.SaveSettings();
                    }, null, "Save");
                }
                catch (Exception ex)
                {
                    await _dialogManager.ShowMessageBox($"Error opening settings dialog: {ex.Message}", InformationType.Error);
                }
            }
        }
        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            await Refreash();
        }
        #region INotifyPropertyChanged Implementation
        public new event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


        #endregion
    }
}