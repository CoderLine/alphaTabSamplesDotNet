using System;
using AlphaTab;
using AlphaTab.Avalonia;
using AlphaTab.Model;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AlphaTabTutorial.ViewModels;

public partial class MainViewModel : ViewModelBase, IDisposable
{
    public MainViewModel()
    {
        Api = new AlphaTabApi(ControlDefaults.CreateSettings());
        Api.RenderStarted.On(_ => IsLoading = true);
        Api.RenderFinished.On(_ => IsLoading = false);
        Api.ScoreLoaded.On(score => SelectedTrack = score.Tracks[0]);
    }

    public AlphaTabApi Api { get; }

    [ObservableProperty]
    public partial AlphaTabSource? Source { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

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
    public partial bool IsCountInEnabled { get; set; }

    partial void OnIsCountInEnabledChanged(bool value)
    {
        Api.CountInVolume = value ? 1 : 0;
    }

    [ObservableProperty]
    public partial bool IsMetronomeEnabled { get; set; }

    partial void OnIsMetronomeEnabledChanged(bool value)
    {
        Api.MetronomeVolume = value ? 1 : 0;
    }

    [ObservableProperty]
    public partial bool IsLooping { get; set; }

    partial void OnIsLoopingChanged(bool value)
    {
        Api.IsLooping = value;
    }

    public int[] ZoomLevels { get; } = [25, 50, 75, 90, 100, 110, 125, 150, 200];

    [ObservableProperty]
    public partial int Zoom { get; set; } = 100;

    partial void OnZoomChanged(int value)
    {
        Api.UpdateSettings(settings => settings.Display.Scale = value / 100.0);
    }

    public LayoutMode[] LayoutModes { get; } = [LayoutMode.Page, LayoutMode.Horizontal];

    [ObservableProperty]
    public partial LayoutMode Layout { get; set; } = LayoutMode.Page;

    partial void OnLayoutChanged(LayoutMode value)
    {
        Api.UpdateSettings(settings => settings.Display.LayoutMode = value);
    }

    public void OpenFile(Uri file)
    {
        TrackSelection = TrackSelection.Indexes(0);
        Source = new AlphaTabSource.Uri(file);
    }

    public void Dispose()
    {
        Api.Destroy();
    }
}
