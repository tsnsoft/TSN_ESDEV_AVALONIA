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
        ComboBox1.SelectedIndex = 0;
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
        if (!_isNavigating)
            MainWindow.ShutdownApp();
    }
}
