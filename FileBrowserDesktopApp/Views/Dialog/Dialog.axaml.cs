using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using FileBrowserDesktopApp.Model;
using FileBrowserDesktopApp.Services;
using System;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class Dialog : Window
{
    private bool _isMassgeBox = false;
    public bool PreventClose { get; set; } = false;
    public bool IsMassgeBox { get => _isMassgeBox; set { _isMassgeBox = value; DialogButons.IsVisible = !value; MessegeBoxOk.IsVisible = value; } }
    public Func<Dialog, Task>? OnOkAction { get; set; }
    public Func<Dialog, Task>? OnCancelAction { get; set; }

    public void SetTitleColor(InformationType informationType)
    {

        switch (informationType)
        {
            case InformationType.Info:
                TitleBox.Foreground = this.FindResource("PrimaryText") as IBrush;
                break;
            case InformationType.Warning:
                TitleBox.Foreground = Brushes.Orange;
                break;
            case InformationType.Error:
                TitleBox.Foreground = Brushes.Red;
                break;
            default:
                TitleBox.Foreground = this.FindResource("PrimaryText") as IBrush;
                break;
        }
    }
    public Dialog()
    {
        InitializeComponent();
    }

    private async void OnCancel(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    { // to do prevent close 


        await (OnCancelAction?.Invoke(this) ?? Task.CompletedTask);
        Close(false);
    }
    private async void OnOk(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        await (OnOkAction?.Invoke(this) ?? Task.CompletedTask);

        if (!PreventClose)
            Close(true);


    }
    private void Border_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e); // pozwala przeci¹gaæ ca³e okno
        }
    }

    private async void MessegeBoxOk_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await (OnOkAction?.Invoke(this) ?? Task.CompletedTask);

        if (!PreventClose)
            Close(true);
    }
}