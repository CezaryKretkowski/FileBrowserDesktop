using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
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
using System.IO;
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
    private readonly IUploadService _uploadService;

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
        _uploadService = App.Services.GetRequiredService<IUploadService>();
        ((MainViewTools)_toolBar).MainView = this;
        DataContext = this;
        DockPanel.AddHandler(DragDrop.DragEnterEvent,OnDrageEnter);
        DockPanel.AddHandler(DragDrop.DropEvent,OnDrop);
        DockPanel.AddHandler(DragDrop.DragLeaveEvent,OnDrageLeve);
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

    #region DragEndDrop 

    private async Task OnDrop(object? sender, DragEventArgs args) {
        if (args.Data.Contains(DataFormats.Files))
        {
            var files = args.Data.GetFiles();
            if (files != null)
            {
                foreach (var file in files)
                {
                    var path = file.Path.LocalPath;
                    await _uploadService.UploadFile(path, CurrentPath);
                }
            }
        }
        OnDrageLeve(this, args);
    }
    private void OnDrageEnter(object? sender, DragEventArgs args) { 
        DropZone.IsVisible = true;
        DataGrid.IsVisible = false;

        OnPropertyChanged(nameof(DataGrid));
        OnPropertyChanged(nameof(DataGrid));
    }

    private void OnDrageLeve(object? sender, DragEventArgs args)
    {
        DropZone.IsVisible = false;
        DataGrid.IsVisible = true;

        OnPropertyChanged(nameof(DataGrid));
        OnPropertyChanged(nameof(DataGrid));
    }

    #endregion
}