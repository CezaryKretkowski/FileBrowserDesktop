using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class MainViewTools : UserControl, INotifyPropertyChanged
{
    // TO DO style tool bar and add curent path dispaly add upload and svae 
    private string _path = string.Empty;
    private IServiceProvider _serviceProvider;
    private IUploadService _uploadService;
    private IDialogManager _dialogService;
    public MainView MainView { get; set; }

    private readonly IFileBrowserService _fileBrowserService;
    public string Path
    {
        get
        {

            return "Home" + _path.Replace("/", " > ");
        }
        set { _path = value; OnPropertyChanged(nameof(Path)); }
    }
    public MainViewTools()
    {
        InitializeComponent();
        _fileBrowserService = App.Services.GetRequiredService<IFileBrowserService>();
        _serviceProvider = App.Services.GetRequiredService<IServiceProvider>();
        _uploadService = App.Services.GetRequiredService<IUploadService>();
        _dialogService = App.Services.GetRequiredService<IDialogManager>();
      // falild   MainView = _serviceProvider.GetRequiredService<MainView>();
        Path = "Home";
        DataContext = this;
    }

    private async void UploadButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
           
            await _uploadService.UploadFileDilog(this, _path);
          

        }
        catch (Exception ex)
        {
            
            await _dialogService.ShowDialog(MainView, ex.Message);
        }
    }

    private async void CreatFolder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dilog = new StringValueDialog();
        var refresh = await _dialogService.ShowDialog(dilog, "Create folder", async (x) => {
            if (string.IsNullOrEmpty(dilog.Value.Text)) {
                x.PreventClose = true;
                await _dialogService.ShowMessageBox("Folder name canot be null!", Model.InformationType.Error);
                return;
            }
            var name = dilog.Value.Text;
            //if (name.Contains(" "))
            //{
            //    x.PreventClose = true;
            //    await _dialogService.ShowMessageBox("Folder name cannot have spaces!", Model.InformationType.Error);
            //    return;
            //}

            if (MainView.Items.Any(x => x.Name == name)) {
                x.PreventClose = true;
                await _dialogService.ShowMessageBox($"Folder called: {name} already exist!", Model.InformationType.Error);
                return;
            }
            x.PreventClose = false;
            try
            {
                
                await _fileBrowserService.CreateFolder(_path, name);
            }
            catch (Exception ex) {
                x.PreventClose = true;
                await _dialogService.ShowMessageBox(ex.Message, Model.InformationType.Error);
            }

        });
        if (refresh)
        {
            await MainView.RefreashData(_path);
            await MainView.MainWindow.RefreshNodes();
        }
    }

    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private async void UploaFolderButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
         await _uploadService.UploadFolderDilog(this, _path);
    }


    #endregion
}