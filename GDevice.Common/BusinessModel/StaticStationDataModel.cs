using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDevice.Common.UIModel;
using Newtonsoft.Json;

namespace GDevice.Common.BusinessModel
{
    public class StaticStationDataModel
    {
        [JsonProperty("area")]
        public List<AreaModel> Areas { get; set; }
        [JsonProperty("station")]
        public List<StaticStationModel> Stations { get; set; }
        [JsonProperty("province")]
        public List<StaticProvinceModel> Provinces { get; set; }
    }
    public class StaticAdminStationDataModel
    {
        [JsonProperty("station_id")]
        public int StationId { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("province_id")]
        public int ProvinceId { get; set; }
        [JsonProperty("province_name")]
        public string ProvinceName { get; set; }
        [JsonProperty("region_id")]
        public int RegionId { get; set; }
        [JsonProperty("region_name")]
        public string RegionName { get; set; }

    }
}
