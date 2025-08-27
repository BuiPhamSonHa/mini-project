using GDevice.Common.UIModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class PlaybackBoxInfo
    {
        public string Id { get; set; }
        public string Dvr_id { get; set; }
        public string Port { get; set; }
        public string Channel { get; set; }
        public string ProcessId { get; set; }
        public ChannelModel ChannelModel { get; set; }
    }
}
