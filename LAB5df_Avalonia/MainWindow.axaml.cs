using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;

namespace LAB5df_Avalonia;

public partial class MainWindow : Window
{
    private bool _isInitialized;
    private bool _isNavigating;

    // Свойства для передачи выбранных значений во второе окно
    public bool LikesCSharp => CheckBoxLike.IsChecked == true;
    public string SelectedCountryInfo => LabelCountry.Text ?? "";

    public MainWindow()
    {
        InitializeComponent();
        ListBoxCountries.SelectedIndex = 0;
        TimePickerMain.SelectedTime = DateTime.Now.TimeOfDay;
        RadioKnowledge.IsChecked = true;
        _isInitialized = true;
    }

    private async void CheckBoxLike_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (!_isInitialized) return;

        if (CheckBoxLike.IsChecked == true)
        {
            ComboBoxDegree.IsEnabled = true;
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

    private void ComboBoxDegree_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ComboBoxDegree.SelectedItem is ComboBoxItem item)
        {
            LabelDegree.Text = "Итак, вы любите C# " + item.Content;
        }
    }

    private async void RadioPower_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (!_isInitialized) return;

        if (sender is RadioButton rb && rb.IsChecked == true)
        {
            await MessageBoxHelper.ShowAsync(this, $"Вы выбрали \"{rb.Content}\"", "Это ваш выбор?");
        }
    }

    private async void ButtonBuy_Click(object? sender, RoutedEventArgs e)
    {
        var selected = new List<string>();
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

    private void ListBoxCountries_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ListBoxCountries.SelectedItem is ListBoxItem item)
        {
            LabelCountry.Text = "Выбран(-а): " + item.Content;
        }
    }

    private void CalendarMain_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CalendarMain.SelectedDate is DateTime dt)
        {
            LabelDateTime.Text = "Выбрана дата: " + dt.ToShortDateString();
        }
    }

    private void TimePickerMain_SelectedTimeChanged(object? sender, TimePickerSelectedValueChangedEventArgs e)
    {
        if (e.NewTime is TimeSpan ts)
        {
            LabelDateTime.Text = "Выбрано время: " + DateTime.Today.Add(ts).ToShortTimeString();
        }
    }

    private async void MainTabControl_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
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

    private void ButtonNext_Click(object? sender, RoutedEventArgs e)
    {
        _isNavigating = true;
        Hide();
        var window2 = new Window2(this);
        window2.Show();
        _isNavigating = false;
    }

    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        ShutdownApp();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        // При Shutdown() окна закрываются повторно – второй раз завершение не вызываем
        if (!_isNavigating && e.CloseReason != WindowCloseReason.ApplicationShutdown)
        {
            ShutdownApp();
        }
    }

    public static void ShutdownApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
