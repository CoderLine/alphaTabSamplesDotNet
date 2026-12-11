#nullable enable
using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using AlphaTab.Model;
using AlphaTab.Samples.WinForms.Properties;
using AlphaTab.Synth;

namespace AlphaTab.Samples.WinForms
{
    public partial class MainWindow : Form
    {
        private static readonly int[] ZoomLevels = [50, 75, 90, 100, 110, 125, 150, 200];

        private AlphaTabState? _state;
        private int _currentTrackIndex;

        public MainWindow()
        {
            InitializeComponent();

            // The control creates its engine on the first use of Api, State or Source (here the zoom level
            // below) and raises ApiChanged then, so the form subscribes before using the control.
            alphaTabControl1.ApiChanged += (_, _) => BindEngine();
            foreach (var zoom in ZoomLevels)
            {
                zoomComboBox.Items.Add($"{zoom}%");
            }

            zoomComboBox.SelectedIndex = Array.IndexOf(ZoomLevels, 100);
            alphaTabControl1.Source = new AlphaTabSource.Stream(OpenBundledSong);
        }

        private static Stream OpenBundledSong()
        {
            return typeof(MainWindow).Assembly.GetManifestResourceStream("AlphaTab.Samples.WinForms.pachelbel-canon.gp")!;
        }

        private void BindEngine()
        {
            if (_state != null)
            {
                _state.PropertyChanged -= OnStatePropertyChanged;
            }

            _state = alphaTabControl1.Api == null ? null : alphaTabControl1.State;
            if (_state == null)
            {
                return;
            }

            playPauseButton.Command = _state.PlayPauseCommand;
            stopButton.Command = _state.StopCommand;
            _state.PropertyChanged += OnStatePropertyChanged;
            alphaTabControl1.Api!.IsLooping = loopButton.Checked;
        }

        private void OnStatePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var state = (AlphaTabState)sender!;
            switch (e.PropertyName)
            {
                case nameof(AlphaTabState.Score):
                    OnScoreLoaded(state.Score);
                    break;
                case nameof(AlphaTabState.PlayerState):
                    playPauseButton.Image = state.PlayerState == PlayerState.Playing
                        ? Resources.control_pause
                        : Resources.control_play;
                    break;
                case nameof(AlphaTabState.Position):
                    positionLabel.Text = state.Position == null
                        ? "00:00 / 00:00"
                        : $"{FormatTime(state.Position.CurrentTime)} / {FormatTime(state.Position.EndTime)}";
                    break;
                case nameof(AlphaTabState.Error) when state.Error != null:
                    MessageBox.Show(this, state.Error.Message, "The file could not be opened",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private static string FormatTime(double milliseconds)
        {
            var time = TimeSpan.FromMilliseconds(milliseconds);
            return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
        }

        private void OnScoreLoaded(Score? score)
        {
            Text = "alphaTab WinForms Sample - " + (score?.Title ?? "No file opened");
            showScoreInfo.Enabled = score != null;
            trackDetails.Controls.Clear();
            trackBars.Controls.Clear();
            if (score == null)
            {
                return;
            }

            for (var i = score.Tracks.Count - 1; i >= 0; i--)
            {
                var details = new TrackDetailsControl(score.Tracks[i]) { Dock = DockStyle.Top, Height = 25 };
                details.Selected += details_Click;
                trackDetails.Controls.Add(details);
                trackBars.Controls.Add(new TrackBarsControl(score.Tracks[i]) { Dock = DockStyle.Top });
            }

            CurrentTrackIndex = 0;
        }

        private int CurrentTrackIndex
        {
            get => _currentTrackIndex;
            set
            {
                _currentTrackIndex = value;
                alphaTabControl1.TrackSelection = TrackSelection.Indexes(value);
                foreach (TrackDetailsControl details in trackDetails.Controls)
                {
                    details.IsSelected = details.Track.Index == value;
                }
            }
        }

        private void openFileButton_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Music files|*.gp;*.gp3;*.gp4;*.gp5;*.gpx;*.musicxml;*.mxl;*.xml;*.cap;*.atex|All files|*.*"
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                alphaTabControl1.Source = new AlphaTabSource.Uri(new Uri(dialog.FileName));
            }
        }

        private void details_Click(object? sender, EventArgs e)
        {
            CurrentTrackIndex = (int)((TrackDetailsControl)sender!).Track.Index;
        }

        private void loopButton_CheckedChanged(object? sender, EventArgs e)
        {
            if (alphaTabControl1.Api != null)
            {
                alphaTabControl1.Api.IsLooping = loopButton.Checked;
            }
        }

        private void zoomComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var scale = ZoomLevels[zoomComboBox.SelectedIndex] / 100.0;
            if (alphaTabControl1.Api != null)
            {
                alphaTabControl1.Api.UpdateSettings(settings => settings.Display.Scale = scale);
            }
            else
            {
                alphaTabControl1.Settings.Display.Scale = scale;
            }
        }

        private void showScoreInfo_Click(object sender, EventArgs e)
        {
            if (alphaTabControl1.Api?.Score is { } score)
            {
                using var window = new ScoreInfoWindow(score);
                window.ShowDialog(this);
            }
        }
    }
}
