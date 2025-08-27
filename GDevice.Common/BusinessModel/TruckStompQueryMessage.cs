using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class TruckStompQueryRecord
    {
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("start")]
        public string StartTime { get; set; }
        [JsonProperty("end")]
        public string EndTime { get; set; }
    }

    public class TruckStompQueryRecordResult
    {
        [JsonProperty("messageId")]
        public String MessageId { get; set; }
        [JsonProperty("status")]
        public String Status { get; set; }
        [JsonProperty("data")]
        public List<TruckStompQueryRecord> Data { get; set; }
        public IDictionary<string, string> Headers { get; set; }
    }

}
