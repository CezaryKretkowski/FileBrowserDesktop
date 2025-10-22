using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class SettingsToolView : UserControl
{
    public Func<Task>? OnSave { get; set; }
    public SettingsToolView()
    {
        InitializeComponent();
    }
    // TO DO style tool bar
    private async void Save(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await (OnSave?.Invoke() ?? Task.CompletedTask);
    }
}