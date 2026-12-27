using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB5mf_Avalonia;

public partial class Window2 : Window
{
    private readonly MainWindow? _mainWindow;
    private bool _isNavigating;

    public Window2()
    {
        InitializeComponent();

        // Восстанавливаем прошлый выбор из MySingleton (при первом открытии – первая строка)
        string saved = MySingleton.GetInstance().GetForm2ListBox();
        int index = 0;
        for (int i = 0; i < ListBox1.Items.Count; i++)
        {
            if (ListBox1.Items[i] is ListBoxItem item && item.Content?.ToString() == saved)
                index = i;
        }
        ListBox1.SelectedIndex = index;
    }

    public Window2(MainWindow mainWindow) : this()
    {
        _mainWindow = mainWindow;
    }

    private void ListBox1_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ListBox1.SelectedItem is ListBoxItem item && item.Content is string text)
        {
            Label2.Text = "Выбран(-а): " + text;
            MySingleton.GetInstance().SetForm2ListBox(text);
        }
    }

    private void ButtonBack_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Close();
        _mainWindow?.Show();
    }

    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window3 = new Window3(this);
        window3.Show();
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
