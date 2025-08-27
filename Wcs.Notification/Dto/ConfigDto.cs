using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Wcs.Notification.Dto
{
    public class ConfigDto
    {
        [JsonProperty("is_maintenance")]
        public int IsMaintenance { get; set; }
        [JsonProperty("maintenance_duration")]
        public int MaintenanceDuration { get; set; }

        [JsonProperty("maintenance_start_at")]
        public DateTime MaintenanceStartAt { get; set; }

        [JsonProperty("maintenance_end_at")]
        public DateTime MaintenanceEndAt { get; set; }

        [JsonProperty("is_periodic")]
        public int IsPeriodic { get; set; }
        [JsonProperty("periodic_duration")]
        public int PeriodicDuration { get; set; }
        [JsonProperty("total_periodic_time")]
        public int TotalPeriodicTime { get; set; }
    }
}
