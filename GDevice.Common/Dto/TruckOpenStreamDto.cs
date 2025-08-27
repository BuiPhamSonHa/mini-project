using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class TruckOpenStreamDto
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }
}
