using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GCallCenter.Dto
{
    public class RemoteCallDto
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("payload")]
        public RemoteCallPayloadDto Payload { get; set; }
    }

    public class RemoteCallPayloadDto
    {
        public string Number { get; set; }
    }
}
