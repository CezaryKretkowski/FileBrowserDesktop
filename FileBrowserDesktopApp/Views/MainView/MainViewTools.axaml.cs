using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;

namespace FileBrowserDesktopApp;

public partial class MainViewTools : UserControl, INotifyPropertyChanged
{
    // TO DO style tool bar and add curent path dispaly add upload and svae 
    private string _path = string.Empty;
    private IServiceProvider _serviceProvider;
    private IUploadService _uploadService;
    public MainView? MainView { get; set; }

    private readonly IFileBrowserService _fileBrowserService;
    public string Path
    {
        get
        {

            return "Home > " + _path.Replace("/", " > ");
        }
        set { _path = value; OnPropertyChanged(nameof(Path)); }
    }
    public MainViewTools()
    {
        InitializeComponent();
        _fileBrowserService = App.Services.GetRequiredService<IFileBrowserService>();
        _serviceProvider = App.Services.GetRequiredService<IServiceProvider>();
        _uploadService = App.Services.GetRequiredService<IUploadService>();
        Path = "Home";
        DataContext = this;
    }

    private async void UploadButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {

            await _uploadService.UploadFileDilog(this, _path);
            Console.WriteLine("Upload completed.");
            await MainView?.RefreashData(_path);

        }
        catch (Exception ex)
        {
            // Handle exception (e.g., log it or show a message to the user)
        }
    }

    private async void CreatFolder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await _fileBrowserService.CreateFolder( _path,"test");
    }

    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    #endregion
}