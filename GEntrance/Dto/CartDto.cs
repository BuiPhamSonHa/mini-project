using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEntrance.Dto
{
    public class CartDto
    {
        [JsonProperty("station_id")]
        public string StationId { get; set; }
        [JsonProperty("card_number")]
        public uint CardNumber { get; set; }
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
        [JsonProperty("full_name")]
        public string Fullname { get; set; }
        [JsonProperty("department")]
        public string Department { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("check_card")]
        public bool? CheckCard { get; set; }
    }
}
