using System;
using Avalonia.Data.Converters;
using AlphaTab.Synth;

namespace AlphaTab.Samples.Avalonia;

public static class Converters
{
    public static readonly IValueConverter IsPlaying =
        new FuncValueConverter<PlayerState, bool>(state => state == PlayerState.Playing);

    public static readonly IValueConverter IsNotPlaying =
        new FuncValueConverter<PlayerState, bool>(state => state != PlayerState.Playing);

    public static readonly IValueConverter Time =
        new FuncValueConverter<PositionChangedEventArgs?, string>(position =>
            position == null ? "00:00 / 00:00" : $"{Format(position.CurrentTime)} / {Format(position.EndTime)}");

    public static readonly IValueConverter Progress =
        new FuncValueConverter<PositionChangedEventArgs?, double>(position =>
            position == null || position.EndTime <= 0 ? 0 : position.CurrentTime / position.EndTime * 100);

    private static string Format(double milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
    }
}
