using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB5mf_Avalonia;

public partial class Window3 : Window
{
    private readonly Window2? _window2;
    private bool _isNavigating;

    public Window3()
    {
        InitializeComponent();

        // Восстанавливаем прошлый выбор из MySingleton (при первом открытии – первая строка)
        string saved = MySingleton.GetInstance().GetForm3ComboBox();
        int index = 0;
        for (int i = 0; i < ComboBox1.Items.Count; i++)
        {
            if (ComboBox1.Items[i] is ComboBoxItem item && item.Content?.ToString() == saved)
                index = i;
        }
        ComboBox1.SelectedIndex = index;
    }

    public Window3(Window2 window2) : this()
    {
        _window2 = window2;
    }

    private void ComboBox1_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ComboBox1.SelectedItem is ComboBoxItem item && item.Content is string text)
        {
            Label1.Text = text;
            MySingleton.GetInstance().SetForm3ComboBox(text);
        }
    }

    private void ButtonBack_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Close();
        _window2?.Show();
    }

    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window4 = new Window4(this);
        window4.Show();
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
