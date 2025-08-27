using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class TruckOpenPortDto
    {
        [JsonProperty("port")]
        public int Port { get; set; }
    }
}
