using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class IncidentTruckDto
    {
        [JsonProperty("device_type")]
        public string DeviceType { get; set; }
        [JsonProperty("device_id")]
        public string DeviceId { get; set; }
        [JsonProperty("station_id")]
        public int StationId { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("extend_data")]
        public ExtendDataTruckDto ExtendDataTruckDto { get; set; }
    }
    public class IncidentStationDto
    {
        [JsonProperty("device_type")]
        public string DeviceType { get; set; }
        [JsonProperty("device_id")]
        public string DeviceId { get; set; }
        [JsonProperty("station_id")]
        public int StationId { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("extend_data")]
        public ExtendDataStationDto ExtendDataStationDto { get; set; }
    }
}
