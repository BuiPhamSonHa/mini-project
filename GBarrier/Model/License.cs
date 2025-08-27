using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.Model
{
    public class License
    {
        [JsonProperty("id")]
        public String Id { set; get; }

        [JsonProperty("license_plate")]
        public String LicensePlate { set; get; }

        [JsonProperty("expire_date")]
        public String ExpireDate { set; get; }
    }
}
