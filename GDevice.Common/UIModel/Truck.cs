using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    public class Truck
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
    }
}
