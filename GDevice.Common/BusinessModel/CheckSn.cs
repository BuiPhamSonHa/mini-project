using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class CheckSn
    {
        [JsonProperty("isp")]
        public string Isp { get; set; }
        [JsonProperty("local_ip")]
        public string LocalIp { get; set; }
        [JsonProperty("public_ip")]
        public string PublicIp { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("success")]
        public bool Success { get; set; }
    }
}
