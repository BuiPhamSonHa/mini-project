using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckStompMessageQueue
    {
        // Properties
        [JsonProperty("cam_id")]
        public string CamId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }
}
