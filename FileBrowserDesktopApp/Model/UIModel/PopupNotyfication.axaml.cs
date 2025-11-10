using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace FileBrowserDesktopApp;

public partial class PopupNotyfication : UserControl, INotifyPropertyChanged
{
    public PopupNotyfication()
    {
        InitializeComponent();
        var mainWindow = App.Services.GetRequiredService<MainWindow>();
        NotyficationPopup.PlacementTarget = mainWindow;
        _uploadCts = new CancellationTokenSource();
        cancelationToken = _uploadCts.Token;
    }

    public Func<Task>? OnCancelAction { get; set; }
    public Action? OnClose { get; set; }
    public CancellationToken cancelationToken { get; set; }
    private CancellationTokenSource? _uploadCts;

    private uint _index = 0;
    public int Reason { get; set; }
    public bool Closing { get; set; } = false;
    public uint Index
    {
        get => _index;
        set
        {
            var offset = -90 - (value * 90);

            NotyficationPopup.VerticalOffset = offset;
            _index = value;
            OnPropertyChanged(nameof(NotyficationPopup));

        }
    }

    public bool IsOpen { get => NotyficationPopup.IsOpen; }
    public async Task ShowPopup()
    {
        if (NotyficationPopup.IsOpen) { return; }
        PopUpContent.Opacity = 0;
        NotyficationPopup.IsOpen = true;


        await UpdateProgrsBar(0.0f);
        await UpdatePopUpMessage("Starting...");
        while (PopUpContent.Opacity < 1)
        {
            await Task.Delay(20);
            PopUpContent.Opacity += 0.05;


        }
        PopUpContent.Opacity = 1;
    }

    public async Task UpdateProgrsBar(double value)
    {
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            ProgresBarPopup.Value = value;

            OnPropertyChanged(nameof(ProgressBar));
        });
    }
    public async Task UpdatePopUpMessage(string message)
    {
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            this.TextPopup.Text = message;
            OnPropertyChanged(nameof(TextPopup));
        });
    }
    public async Task ClosePopup()
    {
        Closing = true;
        await Task.Delay(2000);
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {


            while (PopUpContent.Opacity > 0.05)
            {
                await Task.Delay(20);
                PopUpContent.Opacity -= 0.05;


            }
            PopUpContent.Opacity = 0;
            OnClose?.Invoke();
            NotyficationPopup.IsOpen = false;
        });


    }

    public new event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private async void CancelTask_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_uploadCts != null && !_uploadCts.IsCancellationRequested)
        {
            _uploadCts.Cancel();
            await UpdatePopUpMessage("The operation was canceled!");
            await ClosePopup();
           
        }
    }
}