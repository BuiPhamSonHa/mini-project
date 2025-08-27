using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    public class CameraModel : INotifyPropertyChanged
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("camera_name")]
        public string CameraName { get; set; }
        [JsonProperty("station_id")]
        public string StationId { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("truck_id")]
        public string Truck_id { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;
    }
}