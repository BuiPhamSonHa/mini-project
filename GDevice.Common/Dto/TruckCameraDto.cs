using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDevice.Common.UIModel;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class TruckCameraDto
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("station_id")]
        public string StationId { get; set; }
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("name")]
        public string CameraName { get; set; }
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("setup_position")]
        public int SetupPosition { get; set; }
        [JsonProperty("live_status")]
        public int LiveStatus { get; set; }
        [JsonProperty("status")]
        public int? Status { get; set; }
        [JsonProperty("latest_online")]
        public string LatestOnline { get; set; }
        [JsonProperty("is_auto_register")]
        public bool IsAutoRegister { get; set; }
        public int lock_flg { get; set; }
        [JsonProperty("truck")]
        public Truck Truck { get; set; }
        public string vitri { get; set; }
        public string trangthai { get; set; }
        public string trangThaiLive { get; set; }

        [JsonProperty("supplier")]
        public string Supplier { get; set; }
    }
}
