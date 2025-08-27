using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckStompBody
    {
        [JsonProperty("camera_id")]
        public string CameraId { get; set; }
        [JsonProperty("token")]
        public string Token { get; set; }
    }
}
