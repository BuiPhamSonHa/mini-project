using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class StaticProvinceModel
    {
        [JsonProperty("id")]
        public string ProvinceId { get; set; }
        [JsonProperty("name")]
        public string ProvinceName { get; set; }
    }
}
