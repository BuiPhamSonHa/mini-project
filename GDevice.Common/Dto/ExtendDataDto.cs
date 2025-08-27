using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace GDevice.Common.Dto
{
    public class ExtendDataStationDto
    {
        [JsonProperty("dvr_id")]
        public string DvrId { get; set; }
        [JsonProperty("dvr_name")]
        public string DvrName { get; set; } 
        [JsonProperty("channel_name")]
        public string ChannelName { get; set; }
    }
    public class ExtendDataTruckDto
    {
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("camera_type")]
        public string CameraType { get; set; }
        [JsonProperty("camera_status")]
        public string CameraStatus { get; set; }
        [JsonProperty("latest_online")]
        public string LatestOnline { get; set; }
    }
}
