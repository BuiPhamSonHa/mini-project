using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GCallCenter.Dto
{
    public class CallAuthDto
    {
        [JsonProperty("extend")]
        public string Extend { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
        [JsonProperty("source")]
        public string Source { get; set; }
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }
}
