using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GEntrance.Dto
{
    public class CardTriggerDto
    {
        [JsonProperty("direction")]
        public string Direction { get; set; }
        [JsonProperty("gate_id")]
        public int GateId { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("late")]
        public bool Late { get; set; }
        [JsonProperty("open_type")]
        public string OpenType { get; set; }
        [JsonProperty("card_number")]
        public uint CardNumber { get; set; }
        [JsonProperty("door_no")]
        public uint DoorNo { get; set; }
        [JsonProperty("reader_no")]
        public int ReaderNo { get; set; }
        [JsonProperty("event_category")]
        public int EventCategory { get; set; }
        [JsonProperty("reason_no")]
        public int ReasonNo { get; set; }
        [JsonProperty("controller_sn")]
        public uint ControllerSn { get; set; }
    }
}
