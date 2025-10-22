using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.ComponentModel;

namespace FileBrowserDesktopApp;

public partial class MainViewTools : UserControl, INotifyPropertyChanged
{
    // TO DO style tool bar and add curent path dispaly add upload and svae 
    private string _path = string.Empty;
    public string Path
    {
        get
        {
            
            return "Home > " + _path.Replace("/"," > ");
        }
        set { _path = value; OnPropertyChanged(nameof(Path)); }
    }
    public MainViewTools()
    {
        InitializeComponent();
        Path = "Home";
        DataContext = this;
    }


    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    #endregion
}