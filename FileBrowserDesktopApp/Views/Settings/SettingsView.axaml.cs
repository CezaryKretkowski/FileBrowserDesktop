using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Services;
using FileBrowserDesktopApp.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace FileBrowserDesktopApp;

public partial class SettingsView : UserControl, IView
{
    private object? _toolBar;
    private readonly ISecurityService _securityService;
    public string ServerUrl { get => _settings.ServerUrl; set => _settings.ServerUrl = value; }
    public string UserName { get => _settings.UserName; set => _settings.UserName = value; }
    public string Password { get => _settings.Password; set => _settings.Password = value; }
    public bool RememberMe { get => _settings.RememberMe; set => _settings.RememberMe = value; }
    public ObservableCollection<AdditionalHeader> AdditionalHeaders { get; set; }

    private readonly Settings _settings;
    public SettingsView()
    {
        InitializeComponent();
        _toolBar = App.Services.GetRequiredService<SettingsToolView>();
        _securityService = App.Services.GetRequiredService<ISecurityService>();
        _settings = _securityService.IsSettingsFileExists() ? _securityService.LoadSettings() : new Settings();

        AdditionalHeaders = new ObservableCollection<AdditionalHeader>(_settings.AdditionalHeaders);

        DataContext = this;
    }
    public void SaveSettings()
    {
        _settings.AdditionalHeaders = new List<AdditionalHeader>(AdditionalHeaders);
        _securityService.SaveSettings(_settings);
        //TODO do zrobienia validcaj psutych headerow
    }
    public object? ToolBar => _toolBar;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var window = this.GetVisualRoot() as Window;
        this.MaxHeight = window is Dialog ? 300 : double.PositiveInfinity;

    }

    private void AddHeader(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        if (AdditionalHeaders.Count < 5)
        {
            AdditionalHeaders.Add(new AdditionalHeader() { Key = "", Value = "" });
        }
        if (AdditionalHeaders.Count == 5) {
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
}