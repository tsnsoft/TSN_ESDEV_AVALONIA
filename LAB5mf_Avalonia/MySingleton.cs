namespace LAB5mf_Avalonia;

// Класс-одиночка (Singleton) для хранения выбранных значений между окнами
public class MySingleton
{
    private static MySingleton? _instance;

    private string _form2ListBox = "";
    private string _form3ComboBox = "";
    private string _form4DataGrid = "";

    public void SetForm2ListBox(string value) => _form2ListBox = value;
    public string GetForm2ListBox() => _form2ListBox;

    public void SetForm3ComboBox(string value) => _form3ComboBox = value;
    public string GetForm3ComboBox() => _form3ComboBox;

    public void SetForm4DataGrid(string value) => _form4DataGrid = value;
    public string GetForm4DataGrid() => _form4DataGrid;

    public static MySingleton GetInstance()
    {
        _instance ??= new MySingleton();
        return _instance;
    }
}

// Простая модель строки для отображения в DataGrid
public class TableRowItem
{
    public string Value { get; set; } = "";
}
