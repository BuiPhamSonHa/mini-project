using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace GBarrier.Model
{
    public class LogInfo
    {
        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("station_id")]
        public int StationId { get; set; }

        [JsonProperty("direction")]
        public string Direction { get; set; }

        [JsonProperty("open_type")]
        public string OpenType { get; set; }

        [JsonProperty("gate_id")]
        public int GateId { get; set; }

        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }

        [JsonProperty("log_time")]
        public string LogTime { get; set; }

        [JsonProperty("overview_images")]
        public List<string> OverviewImages { get; set; }

        [JsonProperty("license_plate_images")]
        public List<string> LicensePlateImages { get; set; }

        public bool IsGsImage { get; set; }

        public List<byte[]> OverviewByteImages { get; set; }

        public List<byte[]> LicensePlateByteImages { get; set; }

        [JsonProperty("late")]
        public Boolean Late { get; set; }
    }
}
