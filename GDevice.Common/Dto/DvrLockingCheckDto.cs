using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class DvrLockingCheckDto
    {
        [JsonProperty("lock_status")]
        public Dictionary<string, int> LockStatus { get; set; } 
    }
}
