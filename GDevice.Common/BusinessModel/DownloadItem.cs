using GDevice.Common.UIModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class DownloadItem
    {
        public string Stt { get; set; }
        public string Cam { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string DownloadFilePath { get; set; }
        public string Length { get; set; }
        public double LengthSecond { get; set; }
        public string Size { get; set; }
        public ChannelTreeModel channelModel { get; set; }

        public TruckCameraModel TruckCameraModel { get; set; }
        public int Percentage
        {
            get;
            set;
        }
        public int State
        {
            get;
            set;
        }
        public IntPtr DownloadID { get; set; }
        public string TruckDownloadID { get; set; }
        public int TruckDownloadTaskId { get; set; }
        public int FreePort { get; set; }
        public bool ShowDownloadProgress { get; set; } = true;
        public bool ShowDownloadSuccess { get; set; } = false;
        public bool ShowDownloadFailed { get; set; } = false;
        public string ErrorMessage { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
