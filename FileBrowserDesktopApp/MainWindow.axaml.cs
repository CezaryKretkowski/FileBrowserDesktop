using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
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
        //To Do snackerbar
        private Dictionary<string, IView> _views = new Dictionary<string, IView>();
        private readonly ISecurityService _securityService;
        private readonly IDialogManager _dialogManager;
        private readonly IThemeSrvice _themeService;
        private readonly IFileBrowserService _fileBrowserService;
        private readonly IServiceProvider _serviceProvider;
        private ObservableCollection<MenuNode> _nodes;
        private ObservableCollection<MenuNode> _staticNodes;
        public IEnumerable<MenuNode>? Nodes => _nodes.Concat(_staticNodes);
        // public bool IsPopupOpen => NotyficationPopup.IsOpen;

        private MenuNode? _currentNode;
        public MenuNode? CurrentNode
        {
            get => _currentNode; set
            {
                _currentNode = value;

            }
        }
        public MainWindow()
        {
            InitializeComponent();

            _securityService = App.Services.GetRequiredService<ISecurityService>();
            _dialogManager = App.Services.GetRequiredService<IDialogManager>();
            _themeService = App.Services.GetRequiredService<IThemeSrvice>();
            _fileBrowserService = App.Services.GetRequiredService<IFileBrowserService>();
            _views.Add("MainView", App.Services.GetRequiredService<MainView>());
            _views.Add("Settings", App.Services.GetRequiredService<SettingsView>());
            _serviceProvider = App.Services.GetRequiredService<IServiceProvider>();
            ContentHost.Content = _views["MainView"];
            ToolHost.Content = _views["MainView"].ToolBar;
            SizeChanged += OnSizeChanged;


            _nodes = new ObservableCollection<MenuNode>
            {
                new MenuNode("Home",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))))

            };
            _staticNodes = new ObservableCollection<MenuNode> {
                new MenuNode("Settings",new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/settings.png"))) ),
        }
            ;
            this.DataContext = this;
            TreeView.AddHandler(TreeViewItem.ExpandedEvent, TreeViewItem_Expanded);

            this.Closing += OnClose;

        }

        public async void OnClose(object? sender,WindowClosingEventArgs args) { 
            var uploadTask = _serviceProvider.GetRequiredService<IUploadService>().IsTaskCompleted;
            var downloadTask = _serviceProvider.GetRequiredService<IDonwloadService>().IsTaskCompleted;

            if (uploadTask && downloadTask)
            {
                return;
            }
            args.Cancel = true;
            var cancelTask = await _dialogManager.ShowYesOrNoMessageBox("There are tasks running in the background, are you sure you want to close the application?");
            if (cancelTask) { 
                Close();
            }      
        }
        protected override async void OnOpened(EventArgs e)
        {

            base.OnOpened(e);
            try
            {
                this.IsEnabled = false;
                var settingsView = (SettingsView)_views["Settings"];
                if (_securityService.IsSettingsFileExists())
                {
                    settingsView.Settings = _securityService.LoadSettings();
                }

                await Refreash();
                this.IsEnabled = true;
            }
            catch (Exception ex)
            {
                this.IsEnabled = true;
                await _dialogManager.ShowMessageBox($"Error opening settings dialog: {ex.Message}", InformationType.Error);
                this.Close();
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

        private async Task Refreash()
        {
            if (!_securityService.IsSettingsFileExists() || !_securityService.IsLoginDataExist())
            {
                await ShowSettingsDialog();
            }

            if (_securityService.IsLoginDataExist() && _securityService.CurrentSetings != null && !_fileBrowserService.IsAutenticated())
            {
                var login = await _fileBrowserService.Login(_securityService.CurrentSetings);
                if (!login)
                {
                    await ShowSettingsDialog();
                }

            }
            _currentNode = null;
            await RefreshNodes();
            await RefreshData();

        }

        private async Task RefreshData()
        {

            if (_currentNode?.Title != "Settings" && _views["MainView"] != null)
            {
                var view = (MainView)_views["MainView"];
                await view.RefreashData(_currentNode?.Path ?? string.Empty);
            }
        }

        public async Task RefreshNodes()
        {
            try
            {
                var resources = await _fileBrowserService.GetResources(_securityService.CurrentSetings!);
                if (resources != null)
                {
                    _nodes.Clear();
                    
                    var homeNode = new MenuNode("Home", new Bitmap(AssetLoader.Open(new Uri("avares://FileBrowserDesktopApp/Assets/Icons/folder.png"))));
                    if (resources.NumDirs > 0)
                    {
                        homeNode.AddDummy();
                    }
                    _nodes.Add(homeNode);
                    OnPropertyChanged(nameof(Nodes));
                }
            }
            catch (Exception e)
            {
                await _dialogManager.ShowMessageBox($"Error geting data: {e.Message}", InformationType.Error);
            }

        }

        private async void TreeViewItem_Expanded(object? sender, RoutedEventArgs e)
        {
           // Console.WriteLine("OnExpand"+e.Source);
            if (e.Source is TreeViewItem treeViewItem && treeViewItem.DataContext is MenuNode node)
            {
                var nodes = await _fileBrowserService.GetMenuNodes(_securityService.CurrentSetings!,node.Path);

                if (!node.IsLoaded)
                {
                    node.SubNodes.Clear();
                    foreach (var item in nodes)
                    {
                        node.SubNodes.Add(item);
                    }
                    node.IsLoaded = true;
                }

                //OnPropertyChanged(nameof(Nodes));
            }
        }

        private async Task ShowSettingsDialog()
        {
            try
            {
                var settingsView = (SettingsView)_views["Settings"];
                await _dialogManager.ShowDialog(_views["Settings"], "Settings", async (x) =>
                {

                    x.PreventClose = !await settingsView.SaveSettings();

                }, (x) => { this.Close(); return Task.CompletedTask; }, "Save");

            }
            catch (Exception ex)
            {
                await _dialogManager.ShowMessageBox($"Error opening settings dialog: {ex.Message}", InformationType.Error);
            }

        }
        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
     
            this.IsEnabled = false;

            await Refreash();

     
            this.IsEnabled = true;
        }
        #region INotifyPropertyChanged Implementation
        public new event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private async void TreeView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {

            if (e.AddedItems.Count == 0)
                return;
            var node = e.AddedItems[0] as MenuNode;
            if (node != null)
            {
                _currentNode = node;
                OnCurrentItemChanged();
                await RefreshData();
            }

        }
        #endregion
        //TO do zrobić zanika nie snack bara i ogrnać d jakoś uploadowanie. dodatkowa dopilnoać zavijanie zadaniń przy zamyknaiu okna jakiś message box czy napenow 



    }
}