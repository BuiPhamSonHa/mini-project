using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class LogActionRequest
    {
        [JsonProperty("action")]
        public string Action { get; set; }
        [JsonProperty("log_id")]
        public string LogId { get; set; }
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("info")]
        public LogActionInfo Info { get; set; }
    }

    public class LogActionInfo
    {
        [JsonProperty("no_of_cam")]
        public int NoOfCam { get; set; }
        [JsonProperty("dvr_ids")]
        public List<string> DvrIds { get; set; }
        [JsonProperty("channel_id")]
        public string ChannelId { get; set; }
        [JsonProperty("channel_ids")]
        public List<string> ChannelIds { get; set; }
        [JsonProperty("version")]
        public string Version { get; set; }
        [JsonProperty("platform")]
        public string Platform { get; set; }
        [JsonProperty("status")]
        public float Status { get; set; }
        [JsonProperty("length")]
        public double Length { get; set; }
        [JsonProperty("playback_at")]
        public string PlaybackAt { get; set; }
        [JsonProperty("end_playback_at")]
        public string EndPlaybackAt { get; set; }
        [JsonProperty("start_time")]
        public string StartTime { get; set; }
        [JsonProperty("end_time")]
        public string EndTime { get; set; }
        
        [JsonProperty("station_id")]
        public int StationId { get; set; }
    }
}
