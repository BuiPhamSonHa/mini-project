using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class StaticStationModel
    {
        [JsonProperty("id")]
        public string StationId { get; set; }
        [JsonProperty("name")]
        public string StationName { get; set; }
    }
}
