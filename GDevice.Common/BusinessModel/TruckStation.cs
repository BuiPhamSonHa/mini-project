using GDevice.Common.UIModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckStation
    {
        [JsonProperty("station_id")]
        public string StationId { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        public string ProvinceId { get; set; }
    }
}
