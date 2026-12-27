using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace LAB4_Avalonia;

public partial class MainWindow : Window
{
    private const int TableRowCount = 7;    // Количество строк в таблице
    private const int TableColumnCount = 6; // Количество столбцов в таблице

    private readonly TextBox[,] _cells = new TextBox[TableRowCount, TableColumnCount];
    private readonly Random _rnd = new();

    public MainWindow()
    {
        InitializeComponent();
        BuildTable();
        FillRandom();
    }

    // Создаём визуальную матрицу 7x6 из редактируемых ячеек TextBox
    private void BuildTable()
    {
        TableGrid.Children.Clear();

        for (int r = 0; r < TableRowCount; r++)
        {
            for (int c = 0; c < TableColumnCount; c++)
            {
                int row = r;
                int col = c;

                var cell = new TextBox
                {
                    Margin = new Thickness(2),
                    Padding = new Thickness(4, 2),
                    MinHeight = 28,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Background = Brushes.White,
                    Foreground = Brushes.Black
                };

                // При клике по ячейке показываем её значение и координаты
                cell.GotFocus += (_, _) => ShowCellInfo(row, col);
                cell.PointerPressed += (_, _) => ShowCellInfo(row, col);

                _cells[r, c] = cell;
                TableGrid.Children.Add(cell);
            }
        }
    }

    private void ShowCellInfo(int r, int c)
    {
        string value = _cells[r, c].Text ?? "";
        LabelInfo.Text = $"Элемент: {value} ({r}, {c})";
    }

    private void FillRandom()
    {
        for (int r = 0; r < TableRowCount; r++)
        {
            for (int c = 0; c < TableColumnCount; c++)
            {
                _cells[r, c].Text = _rnd.Next(-10, 101).ToString();
                _cells[r, c].Background = Brushes.White;
            }
        }
    }

    private void ButtonRandom_Click(object? sender, RoutedEventArgs e)
    {
        FillRandom();
        LabelInfo.Text = "Таблица заполнена случайными числами от -10 до 100";
    }

    private async void ButtonTask_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            int maxRow = 0, maxCol = 0;
            int minRow = 0, minCol = 0;
            int max = Convert.ToInt32(_cells[0, 0].Text);
            int min = max;

            for (int r = 0; r < TableRowCount; r++)
            {
                for (int c = 0; c < TableColumnCount; c++)
                {
                    int k = Convert.ToInt32(_cells[r, c].Text);
                    _cells[r, c].Background = Brushes.White;

                    if (k > max)
                    {
                        max = k;
                        maxRow = r;
                        maxCol = c;
                    }
                    else if (k < min)
                    {
                        min = k;
                        minRow = r;
                        minCol = c;
                    }
                }
            }

            // Меняем местами максимальный и минимальный элементы и подсвечиваем их
            _cells[minRow, minCol].Text = max.ToString();
            _cells[maxRow, maxCol].Text = min.ToString();
            _cells[minRow, minCol].Background = Brushes.LightCoral;
            _cells[maxRow, maxCol].Background = Brushes.LightCoral;

            LabelInfo.Text =
                $"Максимальный элемент: {max} ({minRow}, {minCol})\n" +
                $"Минимальный элемент: {min} ({maxRow}, {maxCol})";
        }
        catch (Exception)
        {
            await MessageBoxHelper.ShowAsync(
                this,
                "Кажется, у вас проблемные данные в таблице! Введите целые числа.",
                "Ошибка");
        }
    }

    private void ButtonExit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
