using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GEntrance.Dto
{
    public class RegisterLicensePlateDto
    {
        [JsonProperty("card_number")]
        public string CardNumber { get; set; }
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("fullname")]
        public string Fullname { get; set; }
        [JsonProperty("department")]
        public string  Department { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("check_card")]
        public bool CheckCard { get; set; }
    }
}
