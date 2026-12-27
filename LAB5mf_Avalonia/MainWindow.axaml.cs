using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;

namespace LAB5mf_Avalonia;

public partial class MainWindow : Window
{
    private bool _isNavigating;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        ShutdownApp();
    }

    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window2 = new Window2(this);
        window2.Show();
        _isNavigating = false;
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // При Shutdown() окна закрываются повторно – второй раз завершение не вызываем
        if (!_isNavigating && e.CloseReason != WindowCloseReason.ApplicationShutdown)
            ShutdownApp();
    }

    public static void ShutdownApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
