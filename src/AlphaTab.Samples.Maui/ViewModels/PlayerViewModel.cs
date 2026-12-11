using AlphaTab.Maui;
using AlphaTab.Model;
using AlphaTab.Synth;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaTab.Samples.Maui.ViewModels;

/// <summary>
/// The state of the app. It owns the alphaTab engine, which outlives the pages displaying it: the details page
/// and rotations keep the song loaded and playing.
/// </summary>
public partial class PlayerViewModel : ObservableObject, IDisposable
{
    public PlayerViewModel()
    {
        Api = new AlphaTabApi(ControlDefaults.CreateSettings());
        Api.ScoreLoaded.On(score =>
        {
            // The picker drops a selection which is not in its items: update the items first.
            Tracks = score.Tracks;
            SelectedTrack = score.Tracks[0];
        });
        Api.PlayerPositionChanged.On(position => Time = $"{Format(position.CurrentTime)} / {Format(position.EndTime)}");
        Api.PlayerStateChanged.On(e => PlayPauseText = e.State == PlayerState.Playing ? "Pause" : "Play");
    }

    public AlphaTabApi Api { get; }

    /// <summary>The song shown at start: a file of the app package (Resources/Raw).</summary>
    [ObservableProperty]
    public partial AlphaTabSource? Source { get; set; } = new AlphaTabSource.Asset("pachelbel-canon.gp");

    [ObservableProperty]
    public partial IList<Track> Tracks { get; set; } = [];

    [ObservableProperty]
    public partial Track? SelectedTrack { get; set; }

    [ObservableProperty]
    public partial TrackSelection TrackSelection { get; set; } = TrackSelection.Indexes(0);

    partial void OnSelectedTrackChanged(Track? value)
    {
        if (value != null)
        {
            TrackSelection = TrackSelection.Of(value);
        }
    }

    [ObservableProperty]
    public partial string Time { get; set; } = "00:00 / 00:00";

    [ObservableProperty]
    public partial string PlayPauseText { get; set; } = "Play";

    [ObservableProperty]
    public partial bool IsLooping { get; set; }

    partial void OnIsLoopingChanged(bool value)
    {
        Api.IsLooping = value;
    }

    public int[] ZoomLevels { get; } = [50, 75, 90, 100, 110, 125, 150, 200];

    [ObservableProperty]
    public partial int Zoom { get; set; } = 100;

    partial void OnZoomChanged(int value)
    {
        Api.UpdateSettings(settings => settings.Display.Scale = value / 100.0);
    }

    [RelayCommand]
    private async Task OpenFile()
    {
        var file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Open music sheet" });
        if (file != null)
        {
            // A song starts with its first track: the selection of ScoreLoaded is then equal, and the song renders once.
            TrackSelection = TrackSelection.Indexes(0);
            Source = new AlphaTabSource.Uri(new Uri(file.FullPath));
        }
    }

    [RelayCommand]
    private Task ShowDetails() => Shell.Current.GoToAsync("details");

    private static string Format(double milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(milliseconds);
        return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
    }

    public void Dispose()
    {
        Api.Destroy();
    }
}
