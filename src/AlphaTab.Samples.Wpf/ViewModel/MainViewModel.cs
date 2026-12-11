using System;
using System.Collections.Generic;
using System.Linq;
using AlphaTab.Model;
using AlphaTab.Samples.Wpf.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfAlphaTab = AlphaTab.Wpf.AlphaTab;

namespace AlphaTab.Samples.Wpf.ViewModel;

/// <summary>
/// The state of the application. It owns the alphaTab engine, which outlives every view displaying it:
/// switching between the score and the details page keeps the song loaded and playing.
/// </summary>
public partial class MainViewModel : ObservableObject, IDisposable
{
    private static readonly Uri BundledSong = new("pack://application:,,,/Assets/pachelbel-canon.gp");

    private readonly IDialogService _dialogService;

    public MainViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
        Api = WpfAlphaTab.CreateApi(ControlDefaults.CreateSettings());
        State = Api.GetState();
        Api.ScoreLoaded.On(score =>
        {
            Tracks = score.Tracks.Select(track => new TrackViewModel(track)).ToArray();
            SelectedTrack = score.Tracks[0];
        });
        ScorePage = new ScorePageViewModel(this);
        DetailsPage = new DetailsPageViewModel(this);
        CurrentPage = ScorePage;
        Open(new AlphaTabSource.Uri(BundledSong));
    }

    public AlphaTabApiBase<WpfAlphaTab> Api { get; }

    public AlphaTabState State { get; }

    public ScorePageViewModel ScorePage { get; }

    public DetailsPageViewModel DetailsPage { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDetailsPage))]
    public partial object CurrentPage { get; set; }

    public bool IsDetailsPage => CurrentPage == DetailsPage;

    [ObservableProperty]
    public partial AlphaTabSource? Source { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<TrackViewModel> Tracks { get; set; } = [];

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

    [RelayCommand]
    private void OpenFile()
    {
        var file = _dialogService.OpenFile();
        if (file != null)
        {
            Open(new AlphaTabSource.Uri(new Uri(file)));
        }
    }

    // A song starts with its first track: the selection of ScoreLoaded is then equal, and the song renders once.
    private void Open(AlphaTabSource source)
    {
        TrackSelection = TrackSelection.Indexes(0);
        Source = source;
    }

    [RelayCommand]
    private void ToggleDetails()
    {
        CurrentPage = CurrentPage == DetailsPage ? ScorePage : DetailsPage;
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
