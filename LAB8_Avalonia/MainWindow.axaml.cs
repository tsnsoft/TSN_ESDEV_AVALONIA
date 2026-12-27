using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LAB8_Avalonia;

public partial class MainWindow : Window
{
    public const string FileName = "Settings.ini"; // Имя файла настроек

    private const string DefaultDescription =
        "C# (произносится си шарп) – объектно-ориентированный язык программирования общего назначения. " +
        "Разработан в 1998–2001 годах группой инженеров компании Microsoft под руководством Андерса Хейлсберга " +
        "и Скотта Вильтаумота как язык разработки приложений для платформы Microsoft .NET Framework и .NET Core. " +
        "Впоследствии был стандартизирован как ECMA-334 и ISO/IEC 23270.\n\n" +
        "C# относится к семье языков с C-подобным синтаксисом, из них его синтаксис наиболее близок к C++ и Java. " +
        "Язык имеет статическую типизацию, поддерживает полиморфизм, перегрузку операторов (в том числе операторов " +
        "явного и неявного приведения типа), делегаты, атрибуты, события, переменные, свойства, обобщённые типы и методы, " +
        "итераторы, анонимные функции с поддержкой замыканий, LINQ, исключения, комментарии в формате XML.\n\n" +
        "Переняв многое от своих предшественников – языков C++, Delphi, Модула, Smalltalk и, в особенности, Java – C#, " +
        "опираясь на практику их использования, исключает некоторые модели, зарекомендовавшие себя как проблематичные при " +
        "разработке программных систем, например, C# в отличие от C++ не поддерживает множественное наследование классов " +
        "(между тем допускается множественная реализация интерфейсов).";

    public MainWindow()
    {
        InitializeComponent();
        RichTextBox1.Text = DefaultDescription;
        LoadFromIni();
    }

    // Чтение и восстановление данных из ini-файла при старте
    private void LoadFromIni()
    {
        var myIni = new IniFile(FileName);

        if (myIni.KeyExists("Text", "textBox1"))
        {
            TextBox1.Text = myIni.ReadKey("Text", "textBox1");
        }

        if (myIni.KeyExists("Checked", "checkBox1"))
        {
            if (bool.TryParse(myIni.ReadKey("Checked", "checkBox1"), out bool isChecked))
            {
                CheckBox1.IsChecked = isChecked;
            }
        }

        if (myIni.KeyExists("Length", "richTextBox1"))
        {
            // Читаем только реально существующие строки: испорченное значение Length не уронит программу
            if (int.TryParse(myIni.ReadKey("Length", "richTextBox1"), out int count) && count > 0)
            {
                var lines = new List<string>();
                for (int i = 0; i < count && myIni.KeyExists("Lines_" + i, "richTextBox1"); i++)
                {
                    lines.Add(myIni.ReadKey("Lines_" + i, "richTextBox1"));
                }
                RichTextBox1.Text = string.Join(Environment.NewLine, lines);
            }
        }
    }

    // Запись данных из компонент в ini-файл при закрытии окна
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);

        try
        {
            SaveToIni();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Нет прав на запись в папку программы – сообщаем в консоль и спокойно закрываемся
            Console.Error.WriteLine("Не удалось сохранить " + FileName + ": " + ex.Message);
        }
    }

    private void SaveToIni()
    {
        var myIni = new IniFile(FileName);
        if (CheckBoxReset.IsChecked == true)
        {
            myIni.DeleteFile();
        }
        else
        {
            myIni.WriteKey("Text", TextBox1.Text ?? "", "textBox1");
            myIni.WriteKey("Checked", (CheckBox1.IsChecked == true).ToString(), "checkBox1");

            // Перезаписываем секцию richTextBox1 целиком, чтобы не оставалось «хвостов» от старых строк
            myIni.DeleteSection("richTextBox1");
            string[] lines = (RichTextBox1.Text ?? "").Replace("\r\n", "\n").Split('\n');
            myIni.WriteKey("Length", lines.Length.ToString(), "richTextBox1");
            for (int i = 0; i < lines.Length; i++)
            {
                myIni.WriteKey("Lines_" + i, lines[i], "richTextBox1");
            }
        }
    }

    private void ButtonClear_Click(object? sender, RoutedEventArgs e)
    {
        TextBox1.Text = "";
        CheckBox1.IsChecked = false;
        RichTextBox1.Text = "";
    }
}
