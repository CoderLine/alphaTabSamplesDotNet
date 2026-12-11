using System.Linq;
using AlphaTab.Model;

namespace AlphaTab.Samples.Wpf.ViewModel;

/// <summary>The details of a track: its playback information and which bars contain notes.</summary>
public sealed class TrackViewModel
{
    public TrackViewModel(Track track)
    {
        Track = track;
        UsedBars = new bool[track.Score.MasterBars.Count];
        foreach (var staff in track.Staves)
        {
            for (var i = 0; i < staff.Bars.Count; i++)
            {
                UsedBars[i] |= staff.Bars[i].Voices.Any(voice => voice.Beats.Any(beat => !beat.IsRest));
            }
        }
    }

    public Track Track { get; }

    public string Name => Track.Name;

    public double Volume => Track.PlaybackInfo.Volume;

    public bool IsMute => Track.PlaybackInfo.IsMute;

    public bool IsSolo => Track.PlaybackInfo.IsSolo;

    public string Instrument => Track.Staves.Any(s => s.IsPercussion)
        ? "Percussion"
        : $"MIDI program {Track.PlaybackInfo.Program}";

    public bool[] UsedBars { get; }
}
