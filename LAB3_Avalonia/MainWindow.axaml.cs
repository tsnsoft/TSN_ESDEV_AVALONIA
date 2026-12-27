using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB3_Avalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ButtonSolution_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            double a = ParseDouble(TextBoxA.Text);
            double b = ParseDouble(TextBoxB.Text);
            double c = ParseDouble(TextBoxC.Text);

            double d = b * b - 4 * a * c;
            TextBoxDiskriminant.Text = d.ToString("0.##", CultureInfo.InvariantCulture);

            try
            {
                double x1 = (-b + Math.Sqrt(d)) / (2.0 * a);
                double x2 = (-b - Math.Sqrt(d)) / (2.0 * a);

                if (double.IsNaN(x1) || double.IsInfinity(x1) ||
                    double.IsNaN(x2) || double.IsInfinity(x2))
                {
                    throw new ArithmeticException("Нет вещественных корней");
                }

                // Прибавляем 0.0, чтобы вместо «-0.00» выводилось «0.00»
                TextBoxX1.Text = (x1 + 0.0).ToString("0.00", CultureInfo.InvariantCulture);
                TextBoxX2.Text = (x2 + 0.0).ToString("0.00", CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                TextBoxX1.Text = "Нет решения";
                TextBoxX2.Text = "Нет решения";
            }
        }
        catch (Exception)
        {
            TextBoxA.Text = "???";
            TextBoxB.Text = "???";
            TextBoxC.Text = "???";
            TextBoxDiskriminant.Text = "";
            TextBoxX1.Text = "???";
            TextBoxX2.Text = "???";
        }
    }

    // Принимаем и точку, и запятую в качестве десятичного разделителя на любой ОС
    private static double ParseDouble(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException();

        return double.Parse(text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
    }
}
