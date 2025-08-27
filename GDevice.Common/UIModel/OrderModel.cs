using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class OrderModel
    {
        [JsonProperty("order_images")]
        public List<string> OrderImages { get; set; }
        [JsonProperty("order_videos")]
        public List<OrderStationModel> OrderVideos { get; set; }
    }
}
