using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class TruckAuthDto
    {
        [JsonProperty("userId")]
        public string UserId { get; set; }
        [JsonProperty("key")]
        public string Key { get; set; }
    }
}
