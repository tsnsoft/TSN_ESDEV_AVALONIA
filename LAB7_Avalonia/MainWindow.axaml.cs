using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace LAB7_Avalonia;

public partial class MainWindow : Window
{
    // Порог сдвига мыши в пикселях, чтобы клик по TextBox позволял печатать,
    // а нажатие + перемещение запускало Drag & Drop
    private const double DragThreshold = 6.0;

    private Control? _dragSource;
    private PointerPressedEventArgs? _dragPressedArgs;
    private Point _dragStartPoint;
    private bool _isDragging;

    public MainWindow()
    {
        InitializeComponent();

        TextBox1.Text = "Это \nкрутая технология \n\"Перетащи и кинь\" \nDrag & Drop";

        // Подключаем обработчики Drag & Drop ко всем компонентам формы
        Control[] controls = [TextBox1, TextBox2, TextBox3, Label1, ButtonExit];
        foreach (var ctrl in controls)
        {
            DragDrop.SetAllowDrop(ctrl, true);
            ctrl.AddHandler(DragDrop.DragOverEvent, OnDragOver);
            ctrl.AddHandler(DragDrop.DropEvent, OnDrop);

            // Начинать перетаскивание можно с любого компонента, кроме кнопки «Выход»
            if (ctrl != ButtonExit)
            {
                ctrl.AddHandler(PointerPressedEvent, OnControlPointerPressed, RoutingStrategies.Tunnel);
                ctrl.AddHandler(PointerMovedEvent, OnControlPointerMoved, RoutingStrategies.Tunnel);
                ctrl.AddHandler(PointerReleasedEvent, OnControlPointerReleased, RoutingStrategies.Tunnel);
            }
        }
    }

    private void OnControlPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // С зажатой клавишей Shift мышь не перетаскивает, а выделяет текст в TextBox как обычно
        if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) return;

        if (sender is Control ctrl && e.GetCurrentPoint(ctrl).Properties.IsLeftButtonPressed)
        {
            _dragSource = ctrl;
            _dragPressedArgs = e;
            _dragStartPoint = e.GetPosition(this);
            _isDragging = false;
        }
    }

    private async void OnControlPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_dragSource == null || _dragPressedArgs == null || _isDragging)
            return;

        if (!e.GetCurrentPoint(_dragSource).Properties.IsLeftButtonPressed)
        {
            ResetDragState();
            return;
        }

        Point currentPoint = e.GetPosition(this);
        double dx = currentPoint.X - _dragStartPoint.X;
        double dy = currentPoint.Y - _dragStartPoint.Y;

        if (Math.Sqrt(dx * dx + dy * dy) < DragThreshold)
            return;

        string text = GetControlText(_dragSource);
        if (string.IsNullOrEmpty(text))
        {
            ResetDragState();
            return;
        }

        _isDragging = true;
        var pressedArgs = _dragPressedArgs;
        ResetDragState();

        // Формируем передаваемые данные (API Avalonia 12: DataTransfer + DataTransferItem)
        var dataTransfer = new DataTransfer();
        dataTransfer.Add(DataTransferItem.CreateText(text));

        await DragDrop.DoDragDropAsync(pressedArgs, dataTransfer, DragDropEffects.Copy | DragDropEffects.Move);
    }

    private void OnControlPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        ResetDragState();
    }

    private void ResetDragState()
    {
        _dragSource = null;
        _dragPressedArgs = null;
        _isDragging = false;
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.DataTransfer.Contains(DataFormat.Text)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnDrop(object? sender, DragEventArgs e)
    {
        if (sender is not Control target) return;

        string? receivedText = e.DataTransfer.TryGetText();
        if (!string.IsNullOrEmpty(receivedText) && GetControlText(target) != receivedText)
        {
            SetControlText(target, receivedText);
        }

        e.DragEffects = DragDropEffects.Copy;
        e.Handled = true;
    }

    // Универсальные методы чтения и записи текста для разных компонентов
    private static string GetControlText(Control control) => control switch
    {
        TextBox tb => tb.Text ?? "",
        TextBlock lbl => lbl.Text ?? "",
        Button btn => btn.Content?.ToString() ?? "",
        _ => ""
    };

    private static void SetControlText(Control control, string text)
    {
        switch (control)
        {
            case TextBox tb:
                // В однострочном поле переводы строк заменяем пробелами, чтобы оно не вырастало
                tb.Text = tb.AcceptsReturn ? text : ToSingleLine(text);
                break;
            case TextBlock lbl:
                lbl.Text = text;
                break;
            case Button btn:
                btn.Content = ToSingleLine(text);
                break;
        }
    }

    private static string ToSingleLine(string text) =>
        string.Join(' ', text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
