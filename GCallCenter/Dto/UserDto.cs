using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Dto
{
    [Serializable]
    public class UserDto
    {
        [JsonProperty("user")]
        public UserInfoDto Info { get; set; }
    }

    [Serializable]
    public class UserInfoDto
    {
        [JsonProperty("fullname")]
        public string FullName { get; set; }

        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("image_profile")]
        public string ImageProfile { get; set; }

        [JsonProperty("primary_phone")]
        public string PrimaryPhone { get; set; }

        [JsonProperty("station_id")]
        public string StationId { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("primary_email")]
        public string PrimaryEmail { get; set; }

        [JsonProperty("birthdate")]
        public string BirthDate { get; set; }

        [JsonProperty("minVersion")]
        public string MinVersion { get; set; }

        [JsonProperty("forbidden")]
        public bool Forbidden { get; set; } = false;
    }
}
