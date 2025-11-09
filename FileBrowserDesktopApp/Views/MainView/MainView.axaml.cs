using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia.VisualTree;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class MainView : UserControl, IView, INotifyPropertyChanged
{
    //to do add Scroller
    private object? _toolBar;
    private string _currentPath = string.Empty;
    private string CurrentPath => _currentPath;
    private readonly IFileBrowserService _fileBrowserService;
    private readonly ISecurityService _securityService;
    private readonly IDonwloadService _donwloadService;
    private readonly IDialogManager _dialogManager;

    public Item? SelectedItem { get; set; }
    public bool IsBlock { get => DataGrid.IsEnabled; set { DataGrid.IsEnabled = !value; OnPropertyChanged(nameof(DataGrid)); } }
    public ObservableCollection<Item> Items { get; set; } = new ObservableCollection<Item>();
    public async Task RefreashData(string path)
    {
        _currentPath = path;
        if (_toolBar != null && _toolBar is MainViewTools tools)
        {
            tools.Path = path;
        }
        Console.WriteLine($"Refreshing data for path: {path}");
        var items = await _fileBrowserService.GetResources(_securityService.CurrentSetings!, path);
        Items.Clear();
        if (items != null)
        {
            Items = new ObservableCollection<Item>(items.Items);
        }

        OnPropertyChanged(nameof(Items));
    }


    public MainView()
    {
        InitializeComponent();
        _toolBar = App.Services.GetRequiredService<MainViewTools>();
        _fileBrowserService = App.Services.GetRequiredService<IFileBrowserService>();
        _securityService = App.Services.GetRequiredService<ISecurityService>();
        _dialogManager = App.Services.GetRequiredService<IDialogManager>();
        _donwloadService = App.Services.GetRequiredService<IDonwloadService>();
        ((MainViewTools)_toolBar).MainView = this;
        DataContext = this;
    }

    public object? ToolBar => _toolBar;


    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    #endregion
    private void ContextMenu_Opening(object? sender, CancelEventArgs e)
    {

        if (SelectedItem != null)
        {
            OpenMenuItem.IsVisible = SelectedItem.IsDir;
        }

    }

    public async Task OpenFolder()
    {
        if (SelectedItem != null && SelectedItem.IsDir)
        {
            await RefreashData(SelectedItem.Path);
        }
    }

    public async Task TryRefreash()
    {
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
           await RefreashData(CurrentPath);
        });
    }

    private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        var control = e.Source as Control;
        var raw = control.FindAncestorOfType<DataGridRow>();
        if (raw != null && SelectedItem != null && SelectedItem.IsDir)
        {
            await OpenFolder();
        }
    }

    private async void OpenMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await OpenFolder();
    }

    private async void DownlaoadMenuItem_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        await _donwloadService.SaveFileDialog(this, SelectedItem!);
    }
}