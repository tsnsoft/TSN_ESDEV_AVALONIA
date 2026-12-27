using System;
using Avalonia;

namespace LAB5df_Avalonia;

internal sealed class Program
{
    // Точка входа в программу: запускаем приложение как обычную оконную программу
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Настройка Avalonia: класс App, автоматический выбор платформы (Windows, macOS, Linux),
    // шрифт Inter и вывод сообщений журнала в отладчик
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
