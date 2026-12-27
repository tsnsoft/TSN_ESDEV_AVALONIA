using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB5mf_Avalonia;

public partial class Window5 : Window
{
    private readonly Window4? _window4;
    private bool _isNavigating;

    public Window5()
    {
        InitializeComponent();

        var data = MySingleton.GetInstance();
        DataGrid1.ItemsSource = new List<TableRowItem>
        {
            new() { Value = data.GetForm2ListBox() },
            new() { Value = data.GetForm3ComboBox() },
            new() { Value = data.GetForm4DataGrid() }
        };
    }

    public Window5(Window4 window4) : this()
    {
        _window4 = window4;
    }

    private void ButtonBack_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Close();
        _window4?.Show();
    }

    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        MainWindow.ShutdownApp();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // При Shutdown() окна закрываются повторно – второй раз завершение не вызываем
        if (!_isNavigating && e.CloseReason != WindowCloseReason.ApplicationShutdown)
            MainWindow.ShutdownApp();
    }
}
