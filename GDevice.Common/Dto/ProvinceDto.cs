using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.Dto
{
    public class ProvinceDto
    {
        [JsonProperty("province_id")]
        public int ProvinceId { get; set; }
        [JsonProperty("province_name")]
        public string ProvinceName { get; set; }
        [JsonProperty("no_of_station")]
        public int NoOfStation { get; set; }
    }
}
