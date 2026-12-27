using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB5df_Avalonia;

public partial class Window2 : Window
{
    // Ссылка на главное окно, чтобы читать его данные и вернуться к нему
    private readonly MainWindow? _mainWindow;
    // true – нажата кнопка «Назад»
    private bool _returningToMain;

    public Window2()
    {
        InitializeComponent();
    }

    // this() сначала вызывает конструктор без параметров, который создаёт компоненты
    public Window2(MainWindow mainWindow) : this()
    {
        _mainWindow = mainWindow;
        LabelSummary.Text =
            "Итак, вы любите C#? " + (mainWindow.LikesCSharp ? "Да!" : "нет...") +
            "\n" + mainWindow.SelectedCountryInfo;
    }

    // Кнопка «Назад»: закрываем это окно и показываем главное
    private void ButtonBack_Click(object? sender, RoutedEventArgs e)
    {
        _returningToMain = true;
        Close();
        _mainWindow?.Show();
    }

    // Кнопка «Выход»: завершаем всю программу
    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        MainWindow.ShutdownApp();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // Крестик возвращает в главное окно, но при общем завершении программы его не показываем
        if (!_returningToMain && _mainWindow != null &&
            e.CloseReason != WindowCloseReason.ApplicationShutdown)
        {
            _mainWindow.Show();
        }
    }
}
