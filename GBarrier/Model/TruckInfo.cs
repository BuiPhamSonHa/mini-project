using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.Model
{
    public class TruckInfo
    {
        [JsonProperty("truck_order")]
        public int TruckOrder { set; get; }

        [JsonProperty("truck_code")]
        public string TruckCode { set; get; }

        [JsonProperty("distance")]
        public double Distance { set; get; }
    }
}
