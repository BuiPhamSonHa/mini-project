using GDevice.Component;
using GDevice.Component.VideoBox;

namespace GDevice.ViewModel
{
    public class LiveStreamContextMenuItem
    {
        public string Name { get; set; }
        public string Header { get; set; }
        public LiveBox Box { get; set; }
        public TruckCameraLive TruckCameraLive { get; set; }
        public FiveLiveBox FiveLiveBox { get; set; }
        public HcLiveBox HcLiveBox { get; set; }
        public FiveTruckLiveBox FiveTruckLiveBox { get; set; }
    }
}
