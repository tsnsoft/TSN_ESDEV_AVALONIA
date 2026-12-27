using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace LAB5df_Avalonia;

public partial class App : Application
{
    // Загружаем разметку App.axaml: тему оформления и общие стили
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Avalonia готова к работе: создаём и показываем главное окно
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
