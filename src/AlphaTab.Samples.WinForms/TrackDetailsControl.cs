using System;
using System.ComponentModel;
using System.Windows.Forms;
using AlphaTab.Model;
using Color = System.Drawing.Color;

namespace AlphaTab.Samples.WinForms
{
    public partial class TrackDetailsControl : UserControl
    {
        private bool _isSelected;
        private Track _track;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                BackColor = value ? Color.FromArgb(116, 118, 117) : Color.FromArgb(93, 94, 95);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Track Track
        {
            get => _track;
            set
            {
                _track = value;
                TrackName = value.Name;
                Volume = (int)value.PlaybackInfo.Volume;
                IsSolo = value.PlaybackInfo.IsSolo;
                IsMute = value.PlaybackInfo.IsMute;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TrackName
        {
            get => lblName.Text;
            set => lblName.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Volume
        {
            get => volumeTrack.Value;
            set => volumeTrack.Value = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSolo
        {
            get => isSoloCheck.Checked;
            set => isSoloCheck.Checked = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsMute
        {
            get => isMuteCheck.Checked;
            set => isMuteCheck.Checked = value;
        }

        public TrackDetailsControl()
        {
            InitializeComponent();
        }

        public TrackDetailsControl(Track track)
        {
            InitializeComponent();
            Track = track;
        }

        public event EventHandler Selected;
        protected virtual void OnSelected()
        {
            var handler = Selected;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void lblName_Click(object sender, EventArgs e)
        {
            OnSelected();
        }
    }
}
