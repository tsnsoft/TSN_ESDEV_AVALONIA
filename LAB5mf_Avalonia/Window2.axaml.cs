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
        ListBox1.SelectedIndex = 0;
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
        if (!_isNavigating)
            MainWindow.ShutdownApp();
    }
}
