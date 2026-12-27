using System;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace LAB6_Avalonia;

public partial class MainWindow : Window
{
    private string _textForTicker = "    Это окно можно перемещать мышкой! А также вписать текст в верхнее окошко! ";
    private StringBuilder _tickerString;
    private int _tickerLetterIndex;
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();
        _tickerString = new StringBuilder(_textForTicker);

        UpdateClock();

        // Таймер для бегущей строки и обновления текущих даты и времени
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(150)
        };
        _timer.Tick += Timer_Tick;
        _timer.Start();
    }

    // Кроссплатформенное перемещение безрамочного окна мышью (без Win32 WndProc)
    private void Root_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void ButtonMinimize_Click(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void ButtonMaximize_Click(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void ButtonClose_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void TextBoxTicker_TextChanged(object? sender, TextChangedEventArgs e)
    {
        string input = TextBoxTicker.Text ?? "";
        _textForTicker = string.IsNullOrEmpty(input)
            ? "    Это окно можно перемещать мышкой! "
            : " " + input + "   ";
        _tickerLetterIndex = 0;
        _tickerString = new StringBuilder(_textForTicker);
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdateClock();

        if (_textForTicker.Length == 0) return;

        LabelTicker.Text = _tickerString.ToString();
        _tickerString.Remove(0, 1).Append(_textForTicker[_tickerLetterIndex]);
        _tickerLetterIndex = (_tickerLetterIndex + 1) % _textForTicker.Length;
    }

    private void UpdateClock()
    {
        LabelDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        base.OnClosed(e);
    }
}
