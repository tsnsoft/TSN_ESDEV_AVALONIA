using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;

namespace LAB5df_Avalonia;

public partial class MainWindow : Window
{
    // true – начальные значения уже заданы, и на события можно показывать сообщения
    private bool _isInitialized;
    // true – идёт переход между окнами, а не выход из программы
    private bool _isNavigating;

    // Свойства для передачи выбранных значений во второе окно
    public bool LikesCSharp => CheckBoxLike.IsChecked == true;
    public string SelectedCountryInfo => LabelCountry.Text ?? "";

    public MainWindow()
    {
        InitializeComponent();
        // Задаём начальные значения; сообщения при этом не показываем, пока _isInitialized = false
        ListBoxCountries.SelectedIndex = 0;
        TimePickerMain.SelectedTime = DateTime.Now.TimeOfDay;
        RadioKnowledge.IsChecked = true;
        _isInitialized = true;
    }

    // Флажок «Вы любите C#?»: включает или отключает выпадающий список и надпись
    private async void CheckBoxLike_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (!_isInitialized) return;

        if (CheckBoxLike.IsChecked == true)
        {
            ComboBoxDegree.IsEnabled = true;
            // Если в списке ещё ничего не выбрано, выбираем первый пункт
            if (ComboBoxDegree.SelectedIndex == -1)
                ComboBoxDegree.SelectedIndex = 0;
            LabelDegree.IsVisible = true;
            await MessageBoxHelper.ShowAsync(this, "Ну здорово!", "Спасибо");
        }
        else
        {
            ComboBoxDegree.IsEnabled = false;
            LabelDegree.IsVisible = false;
            await MessageBoxHelper.ShowAsync(this, "Да, Java рулит!", "Чистая правда");
        }
    }

    // Выбор пункта в выпадающем списке
    private void ComboBoxDegree_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ComboBoxDegree.SelectedItem is ComboBoxItem item)
        {
            LabelDegree.Text = "Итак, вы любите C# " + item.Content;
        }
    }

    // Общий обработчик всех переключателей: sender – тот, который изменился
    private async void RadioPower_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (!_isInitialized) return;

        if (sender is RadioButton rb && rb.IsChecked == true)
        {
            await MessageBoxHelper.ShowAsync(this, $"Вы выбрали \"{rb.Content}\"", "Это ваш выбор?");
        }
    }

    // Кнопка «Купить»: собираем отмеченные товары в нумерованный список
    private async void ButtonBuy_Click(object? sender, RoutedEventArgs e)
    {
        var selected = new List<string>();
        // Просматриваем все флажки на панели магазина
        foreach (var child in ShopPanel.Children)
        {
            if (child is CheckBox cb && cb.IsChecked == true && cb.Content is string name)
            {
                selected.Add(name);
            }
        }

        if (selected.Count > 0)
        {
            string text = "";
            for (int i = 0; i < selected.Count; i++)
            {
                text += $"{i + 1}) {selected[i]}\n";
            }
            await MessageBoxHelper.ShowAsync(this, text.TrimEnd(), "Вы купили:");
        }
        else
        {
            await MessageBoxHelper.ShowAsync(this, "У вас нет денег...", "Жаль");
        }
    }

    // Выбор страны в списке
    private void ListBoxCountries_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ListBoxCountries.SelectedItem is ListBoxItem item)
        {
            LabelCountry.Text = "Выбран(-а): " + item.Content;
        }
    }

    // Выбор даты в календаре
    private void CalendarMain_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CalendarMain.SelectedDate is DateTime dt)
        {
            LabelDateTime.Text = "Выбрана дата: " + dt.ToShortDateString();
        }
    }

    // Выбор времени
    private void TimePickerMain_SelectedTimeChanged(object? sender, TimePickerSelectedValueChangedEventArgs e)
    {
        if (e.NewTime is TimeSpan ts)
        {
            LabelDateTime.Text = "Выбрано время: " + DateTime.Today.Add(ts).ToShortTimeString();
        }
    }

    // Переключение вкладок
    private async void MainTabControl_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Это же событие приходит и от списков внутри вкладок, поэтому проверяем источник
        if (!_isInitialized || !ReferenceEquals(e.Source, MainTabControl))
            return;

        if (MainTabControl.SelectedIndex == 0)
        {
            await MessageBoxHelper.ShowAsync(this, "Вы снова перешли на вкладку 1", "Внимание");
        }
        else if (MainTabControl.SelectedIndex == 1 && TimePickerMain.SelectedTime is TimeSpan ts)
        {
            LabelDateTime.Text = "Выбрано время: " + DateTime.Today.Add(ts).ToShortTimeString();
        }
    }

    // Кнопка «Вперёд»: скрываем это окно и открываем второе, передав ему ссылку на себя
    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window2 = new Window2(this);
        window2.Show();
        _isNavigating = false;
    }

    // Кнопка «Выход»
    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        ShutdownApp();
    }

    // Окно закрывают крестиком: завершаем всю программу
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // При Shutdown() окна закрываются повторно – второй раз завершение не вызываем
        if (!_isNavigating && e.CloseReason != WindowCloseReason.ApplicationShutdown)
        {
            ShutdownApp();
        }
    }

    // Завершение программы: закрывает все окна, в том числе скрытые
    public static void ShutdownApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
