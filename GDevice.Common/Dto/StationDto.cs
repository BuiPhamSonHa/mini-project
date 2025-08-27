using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.Dto
{
    public class StationDto
    {
        [JsonProperty("station_id")]
        public int StationId { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("no_of_dvr")]
        public int NoOfDvr { get; set; }
    }
}
