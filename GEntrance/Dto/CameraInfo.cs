using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEntrance.Dto
{
    public class CameraInfo
    {
        [JsonProperty("ip")]
        public string Ip { get; set; }

        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("station_name")]
        public string StationName { get; set; }

        [JsonProperty("gate_name")]
        public string GateName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("dvr_id")]
        public string Dvr_id { get; set; }
        [JsonProperty("channel")]
        public int Channel { get; set; }
        [JsonProperty("pc_mac")]
        public string Pc_mac { get; set; }
    }
}
