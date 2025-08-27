using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckStompMessage
    {
        [JsonProperty("payload")]
        public string Payload { get; set; }
        [JsonProperty("data")]
        public string Data { get; set; }
        public IDictionary<string, string> Headers { get; set; }
    }

}
