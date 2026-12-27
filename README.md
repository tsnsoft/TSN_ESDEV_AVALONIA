# TSN_ESDEV_AVALONIA

Кроссплатформенные учебные примеры лабораторных работ на **C#**, **.NET 10 (LTS)** и **Avalonia UI 12** к дисциплине «Объектно-ориентированное программирование на C#» (автор: Талипов С.Н., ИнЕУ).

Все примеры написаны в простом стиле **code-behind** (прямой аналог классических примеров Windows Forms из курса) и работают на **Windows, macOS и Linux**.

## Запуск любого примера

Требуется [.NET 10 SDK](https://dotnet.microsoft.com/download) (или новее).

```bash
cd LAB3_Avalonia
dotnet run
```

## Примеры и скриншоты

### [LAB3_Avalonia](LAB3_Avalonia) – Тема 3. Десктопные и универсальные приложения

Решение квадратного уравнения на C# и Avalonia UI 12 (.NET 10).

![LAB3_Avalonia](LAB3_Avalonia/screenshot.png)

### [LAB4_Avalonia](LAB4_Avalonia) – Тема 4. Основы визуального интерфейса

Визуальная таблица 7×6 (UniformGrid), случайные числа от −10 до 100, обмен максимума и минимума с подсветкой ячеек и ссылка.

![LAB4_Avalonia](LAB4_Avalonia/screenshot.png)

### [LAB5df_Avalonia](LAB5df_Avalonia) – Тема 5. Элементы пользовательского интерфейса (2 окна)

Компоненты выбора (TabControl, CheckBox, ComboBox, RadioButton, список флажков, ListBox, TimePicker, Calendar) и переход между двумя окнами.

| Окно 1 – Вкладка 1 | Окно 1 – Вкладка 2 |
|---|---|
| ![Окно 1 – Вкладка 1](LAB5df_Avalonia/screenshot.png) | ![Окно 1 – Вкладка 2](LAB5df_Avalonia/screenshot_tab2.png) |

![Окно 2 – Вторая форма](LAB5df_Avalonia/screenshot_win2.png)

### [LAB5mf_Avalonia](LAB5mf_Avalonia) – Тема 5. Элементы пользовательского интерфейса (5 окон)

Многооконное приложение из пяти окон с переходами вперёд/назад, паттерном MySingleton и Avalonia.Controls.DataGrid.

| Окно 1 | Окно 2 |
|---|---|
| ![Окно 1](LAB5mf_Avalonia/screenshot_1.png) | ![Окно 2](LAB5mf_Avalonia/screenshot_2.png) |

| Окно 3 | Окно 4 |
|---|---|
| ![Окно 3](LAB5mf_Avalonia/screenshot_3.png) | ![Окно 4](LAB5mf_Avalonia/screenshot_4.png) |

![Окно 5](LAB5mf_Avalonia/screenshot_5.png)

### [LAB6_Avalonia](LAB6_Avalonia) – Тема 6. Работа с формами и графикой

Безрамочное прозрачное окно нестандартной формы, программное рисование (DrawingContext), перемещение мышью (BeginMoveDrag), дата/время и бегущая строка.

![LAB6_Avalonia](LAB6_Avalonia/screenshot.png)

### [LAB7_Avalonia](LAB7_Avalonia) – Тема 7. Технологии интерфейсов пользователя

Перетаскивание данных между компонентами с помощью технологии Drag & Drop (Avalonia 12 DataTransfer).

![LAB7_Avalonia](LAB7_Avalonia/screenshot.png)

### [LAB8_Avalonia](LAB8_Avalonia) – Тема 8. Работа с файлами и данными

Кроссплатформенный класс IniFile (UTF-8, без kernel32.dll): сохранение при выходе, восстановление при старте и очистка данных.

![LAB8_Avalonia](LAB8_Avalonia/screenshot.png)
