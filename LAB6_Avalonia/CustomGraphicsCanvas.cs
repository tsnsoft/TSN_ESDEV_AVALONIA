using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace LAB6_Avalonia;

// Пример программного рисования графики в Avalonia (аналог события Paint и класса Graphics в WinForms)
public class CustomGraphicsCanvas : Control
{
    private const string TextToDraw = "C# - это очень круто";

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        double cx = Bounds.Width / 2.0;
        double cy = Bounds.Height / 2.0;

        // Рисуем программный овал фиолетового цвета
        var pen = new Pen(Brushes.BlueViolet, 3);
        context.DrawEllipse(null, pen, new Point(cx, cy - 5), 190, 175);

        // Рисуем текст программным способом
        var formattedText = new FormattedText(
            TextToDraw,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold),
            16,
            Brushes.BlueViolet);

        context.DrawText(formattedText, new Point(cx - formattedText.Width / 2.0, cy - 105));
    }
}
