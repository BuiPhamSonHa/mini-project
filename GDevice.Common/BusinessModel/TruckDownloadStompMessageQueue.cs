using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckDownloadStompMessageQueue
    {
        // Properties
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }
        [JsonProperty("topic_id")]
        public string DownloadId { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }
}
