using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class DvrLockingByTimeCheckDto
    {
        [JsonProperty("lock_status")]
        public Dictionary<string, DvrLockInfoDto> LockStatus { get; set; } 
    }

    public class DvrLockInfoDto
    {
        [JsonProperty("lock_flg")]
        public int LockFlag { get; set; }
        [JsonProperty("lock_time_configs")]
        public List<DvrLockInfoTimeDto> LockTimeConfigs { get; set; }
        
    }

    public class DvrLockInfoTimeDto
    {
        [JsonProperty("start")]
        public DateTime Start { get; set; }
        [JsonProperty("end")]
        public DateTime End { get; set; }
    }
}
