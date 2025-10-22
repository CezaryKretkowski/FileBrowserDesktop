using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class MainView : UserControl,IView,INotifyPropertyChanged
{
    //to do add Scroller
    private object? _toolBar;
    private string _currentPath = string.Empty;
    private readonly IFileBrowserService _fileBrowserService;
    private readonly ISecurityService _securityService;
    public ObservableCollection<Item> Items { get; set; } = new ObservableCollection<Item>();
    public async Task RefreashData(string path) { 


        _currentPath = path;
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
        DataContext = this;
    }

    public object? ToolBar => _toolBar;


    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    #endregion
}