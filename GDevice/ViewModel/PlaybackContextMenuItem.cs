using GDevice.Component;
using GDevice.Component.VideoBox;

namespace GDevice.ViewModel
{
    public class PlaybackContextMenuItem
    {
        public string Name { get; set; }
        public string Header { get; set; }
        public PlaybackBox Box { get; set; }
        public FivePlaybackBox FiveBox { get; set; }
        public HcPlaybackBox HcBox { get; set; }
    }
}
