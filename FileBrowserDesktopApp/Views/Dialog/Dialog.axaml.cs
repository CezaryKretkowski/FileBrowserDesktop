using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using FileBrowserDesktopApp.Services;
using System;

namespace FileBrowserDesktopApp;

public partial class Dialog : Window
{
    public Action? OnOkAction { get; set; }
    public Action? OnCancelAction { get; set; }
    public Dialog()
    {
        InitializeComponent();
    }

    private void OnCancel(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        OnCancelAction?.Invoke();
        Close(true);
    }
    private void OnOk(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        OnOkAction?.Invoke();
        Close(true);
    }
    private void Border_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e); // pozwala przeci¹gaæ ca³e okno
        }
    }


}