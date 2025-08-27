using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class UserModel
    {
        [JsonProperty("user")]
        public UserInfo info;
    }
    [Serializable]
    public class UserInfo
    {
        public string fullname { get; set; }
        public string username { get; set; }
        public string image_profile { get; set; }
        public string primary_phone { get; set; }
        public string station_id { get; set; }
        public string gender { get; set; }
        public string primary_email { get; set; }
        public string birthdate { get; set; }
        public string minVersion { get; set; }
        public bool forbidden { get; set; } = false;
    }
}
