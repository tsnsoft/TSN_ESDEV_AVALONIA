using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB5mf_Avalonia;

public partial class Window4 : Window
{
    private readonly Window3? _window3;
    private bool _isNavigating;

    public Window4()
    {
        InitializeComponent();

        var items = new List<TableRowItem>
        {
            new() { Value = "Зима" },
            new() { Value = "Весна" },
            new() { Value = "Лето" },
            new() { Value = "Осень" },
            new() { Value = "Не знаю" }
        };

        // Запоминаем прошлый выбор до заполнения таблицы (при первом открытии – первая строка)
        string saved = MySingleton.GetInstance().GetForm4DataGrid();
        int index = items.FindIndex(row => row.Value == saved);

        DataGrid1.ItemsSource = items;
        DataGrid1.SelectedIndex = index >= 0 ? index : 0;
    }

    public Window4(Window3 window3) : this()
    {
        _window3 = window3;
    }

    private void DataGrid1_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (DataGrid1.SelectedItem is TableRowItem row)
        {
            LabelInfo.Text = "Элемент: " + row.Value;
            MySingleton.GetInstance().SetForm4DataGrid(row.Value);
        }
    }

    private void ButtonBack_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Close();
        _window3?.Show();
    }

    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window5 = new Window5(this);
        window5.Show();
        _isNavigating = false;
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // При Shutdown() окна закрываются повторно – второй раз завершение не вызываем
        if (!_isNavigating && e.CloseReason != WindowCloseReason.ApplicationShutdown)
            MainWindow.ShutdownApp();
    }
}
