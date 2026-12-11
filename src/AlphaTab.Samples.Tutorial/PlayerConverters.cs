using System;
using Avalonia.Data.Converters;
using AlphaTab.Synth;

namespace AlphaTabTutorial;

public static class PlayerConverters
{
    public static readonly IValueConverter IsPlaying =
        new FuncValueConverter<PlayerState, bool>(state => state == PlayerState.Playing);

    public static readonly IValueConverter IsNotPlaying =
        new FuncValueConverter<PlayerState, bool>(state => state != PlayerState.Playing);

    public static readonly IValueConverter Time =
        new FuncValueConverter<PositionChangedEventArgs?, string>(position =>
            position == null ? "" : $"{FormatTime(position.CurrentTime)} / {FormatTime(position.EndTime)}");

    private static string FormatTime(double milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
    }
}
