using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.Model
{
    public class LogInfoJson
    {
        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("station_id")]
        public int StationId { get; set; }

        [JsonProperty("direction")]
        public string Direction { get; set; }

        [JsonProperty("gate_id")]
        public int GateId { get; set; }

        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }

        [JsonProperty("log_time")]
        public string LogTime { get; set; }

        [JsonProperty("open_type")]
        public string OpenType { get; set; }

        [JsonProperty("overview_images")]
        public List<byte[]> OverviewImages { get; set; }

        [JsonProperty("license_plate_images")]
        public List<byte[]> LicensePlateImages { get; set; }

        [JsonProperty("late")]
        public Boolean Late { get; set; }
    }
}
