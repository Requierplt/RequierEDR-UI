using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using RequierEDR_X.Services.Scanning;

namespace RequierEDR_X.Converters;

public sealed class SeverityToBrushConverter : IValueConverter
{
    private static readonly IBrush Critical = Brush.Parse("#FF6B6B");
    private static readonly IBrush Medium = Brush.Parse("#FFB020");
    private static readonly IBrush Low = Brush.Parse("#7FB6D0");
    private static readonly IBrush Info = Brush.Parse("#3DDC97");

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Severity s
            ? s switch
            {
                Severity.Critical or Severity.High => Critical,
                Severity.Medium => Medium,
                Severity.Low => Low,
                _ => Info
            }
            : Info;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class SeverityToTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Severity s ? s.ToRuLabel() : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
