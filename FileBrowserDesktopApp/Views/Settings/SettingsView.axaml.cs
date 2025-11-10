using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class SettingsView : UserControl, IView, INotifyPropertyChanged
{
    private object? _toolBar;
    private readonly ISecurityService _securityService;
    private readonly IDialogManager _dialogManager;
    private readonly IFileBrowserService _fileBrowserService;
    public string ServerUrl { get => _settings.ServerUrl; set => _settings.ServerUrl = value; }
    public string UserName { get => _settings.UserName; set => _settings.UserName = value; }
    public string Password { get => _settings.Password; set => _settings.Password = value; }
    public bool RememberMe { get => _settings.RememberMe; set => _settings.RememberMe = value; }
    public ObservableCollection<AdditionalHeader> AdditionalHeaders { get; set; }

    private Settings _settings;
    public Settings Settings
    {
        get => _settings;
        set
        {
            _settings = value;
            AdditionalHeaders = new ObservableCollection<AdditionalHeader>(_settings.AdditionalHeaders);
            OnPropertyChanged(nameof(ServerUrl));
            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(Password));
            OnPropertyChanged(nameof(RememberMe));
            OnPropertyChanged(nameof(AdditionalHeaders));
        }
    }
    public SettingsView()
    {
        InitializeComponent();
        _toolBar = App.Services.GetRequiredService<SettingsToolView>();
        _securityService = App.Services.GetRequiredService<ISecurityService>();
        _settings = new Settings();
        _dialogManager = App.Services.GetRequiredService<IDialogManager>();
        _fileBrowserService = App.Services.GetRequiredService<IFileBrowserService>();
        AdditionalHeaders = new ObservableCollection<AdditionalHeader>(_settings.AdditionalHeaders);
        ((SettingsToolView)_toolBar).OnSave = SaveSettings;
        DataContext = this;
    }


    private async Task<bool> Validate()
    { //to do add validation on cancel
        var stringBuilder = new System.Text.StringBuilder();
        if (AdditionalHeaders.Any(x => string.IsNullOrEmpty(x.Key) || string.IsNullOrEmpty(x.Value)))
            stringBuilder.AppendLine("All header fields must be filled.");
        if (string.IsNullOrEmpty(ServerUrl) || string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            stringBuilder.AppendLine("Server URL, Username and Password cannot be empty.");

        if (stringBuilder.Length == 0)
            return true;

        var isAutenticated = await _fileBrowserService.Login(_settings);

        if (!isAutenticated)
            stringBuilder.AppendLine("Failed to authenticate with the provided settings.");

        await _dialogManager.ShowMessageBox(stringBuilder.ToString(), InformationType.Error);
        return false;

    }
    public async Task<bool> SaveSettings()
    {
        var isValid = await Validate();
        if (!isValid)
            return false;
        foreach (var header in AdditionalHeaders)
        {
            header.IsSave = true;
        }
        _settings.AdditionalHeaders = AdditionalHeaders.ToList();
        _securityService.SaveSettings(_settings);
        AdditionalHeaders = new ObservableCollection<AdditionalHeader>(_settings.AdditionalHeaders);
        OnPropertyChanged(nameof(AdditionalHeaders));
        return true;

    }
    public object? ToolBar => _toolBar;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var window = this.GetVisualRoot() as Window;
        this.MaxHeight = window is Dialog ? 300 : double.PositiveInfinity;

    }

    private async void AddHeader(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (AdditionalHeaders.Any(x => string.IsNullOrEmpty(x.Key) || string.IsNullOrEmpty(x.Value)))
        {
            await _dialogManager.ShowMessageBox("Please fill in all existing header fields before adding a new one.", InformationType.Error);
            return;
        }
        if (AdditionalHeaders.Count < 5)
        {
            AdditionalHeaders.Add(new AdditionalHeader() { Key = "", Value = "" });
        }
        if (AdditionalHeaders.Count == 5)
        {
            this.Add.IsEnabled = false;
        }

    }

    private void DataGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (HeadersDataGrid.SelectedItems.Count > 0)
        {
            Delete.IsEnabled = true;
        }
        else
        {
            Delete.IsEnabled = false;
        }
    }

    private void DeleteHeader(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AdditionalHeaders.Remove((AdditionalHeader)HeadersDataGrid.SelectedItem);
        if (AdditionalHeaders.Count < 5)
        {
            this.Add.IsEnabled = true;
        }
    }

    #region INotifyPropertyChanged Implementation
    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

  


    #endregion  
    private void HeadersDataGrid_BeginningEdit(object? sender, DataGridBeginningEditEventArgs e)
    {
        if (e.Row.DataContext is AdditionalHeader header && header.IsSave == true) {
            header.Value = "**********";
            header.IsSave = false;
        }
    }
}