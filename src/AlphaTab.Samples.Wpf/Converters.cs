using System;
using System.Globalization;
using System.Windows.Data;
using AlphaTab.Synth;

namespace AlphaTab.Samples.Wpf;

/// <summary>Formats the player position as "mm:ss / mm:ss".</summary>
public sealed class PositionToTimeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is PositionChangedEventArgs position
            ? $"{Format(position.CurrentTime)} / {Format(position.EndTime)}"
            : "00:00 / 00:00";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }

    private static string Format(double milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
    }
}

/// <summary>Converts the player position into a percentage of the song.</summary>
public sealed class PositionToProgressConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is PositionChangedEventArgs { EndTime: > 0 } position
            ? position.CurrentTime / position.EndTime * 100
            : 0.0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
