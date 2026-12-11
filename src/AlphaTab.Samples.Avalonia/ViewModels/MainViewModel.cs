using System;
using Avalonia;
using Avalonia.Styling;
using AlphaTab.Avalonia;
using AlphaTab.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaTab.Samples.Avalonia.ViewModels;

/// <summary>
/// The state of the application. It owns the alphaTab engine, which outlives every view displaying it:
/// switching between the score and the details page keeps the song loaded and playing.
/// </summary>
public partial class MainViewModel : ObservableObject, IDisposable
{
    private static readonly Uri BundledSong = new("avares://AlphaTab.Samples.Avalonia/Assets/pachelbel-canon.gp");

    public MainViewModel()
    {
        Api = new AlphaTabApi(ControlDefaults.CreateSettings());
        Api.ScoreLoaded.On(score => SelectedTrack = score.Tracks[0]);
        ScorePage = new ScorePageViewModel(this);
        DetailsPage = new DetailsPageViewModel(this);
        CurrentPage = ScorePage;
        OpenFile(BundledSong);
    }

    public AlphaTabApi Api { get; }

    public ScorePageViewModel ScorePage { get; }

    public DetailsPageViewModel DetailsPage { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDetailsPage))]
    public partial object CurrentPage { get; set; }

    public bool IsDetailsPage => CurrentPage == DetailsPage;

    [ObservableProperty]
    public partial AlphaTabSource? Source { get; set; }

    [ObservableProperty]
    public partial Track? SelectedTrack { get; set; }

    [ObservableProperty]
    public partial TrackSelection TrackSelection { get; set; } = TrackSelection.First;

    partial void OnSelectedTrackChanged(Track? value)
    {
        if (value != null)
        {
            TrackSelection = TrackSelection.Of(value);
        }
    }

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

    [ObservableProperty]
    public partial bool IsDarkTheme { get; set; }

    partial void OnIsDarkThemeChanged(bool value)
    {
        // The cursor and background brushes of AlphaTabView follow the theme variant.
        Application.Current!.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    [RelayCommand]
    private void ToggleDetails()
    {
        CurrentPage = CurrentPage == DetailsPage ? ScorePage : DetailsPage;
    }

    public void OpenFile(Uri file)
    {
        // A song starts with its first track: the selection of ScoreLoaded is then equal, and the song renders once.
        TrackSelection = TrackSelection.Indexes(0);
        Source = new AlphaTabSource.Uri(file);
    }

    public void Dispose()
    {
        Api.Destroy();
    }
}

/// <summary>The page with the music sheet.</summary>
public sealed class ScorePageViewModel(MainViewModel main)
{
    public MainViewModel Main { get; } = main;
}

/// <summary>The page with the song information and the tracks, shown while the song keeps playing.</summary>
public sealed class DetailsPageViewModel(MainViewModel main)
{
    public MainViewModel Main { get; } = main;
}
