using GDevice.Common.UIModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace GDevice.Common.Dto
{
    public class DvrDto
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("dvr_name")]
        public string DvrName { get; set; }
        [JsonProperty("dvr_no")]
        public string DvrNo { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("public_port_rtsp")]
        public int? PublicPortRtsp { get; set; }
        [JsonProperty("public_port_tcp")]
        public int? PublicPortTcp { get; set; }
        [JsonProperty("public_port_http")]
        public int? PublicPortHttp { get; set; }
        [JsonProperty("local_port_http")]
        public int? LocalPortHttp { get; set; }
        [JsonProperty("local_port_tcp")]
        public int? LocalPortTcp { get; set; }
        [JsonProperty("no_of_channel")]
        public int NoOfChannel { get; set; }
        [JsonProperty("station_id")]
        public int? StationId { get; set; }
        [JsonProperty("public_ip")]
        public string PublicIp { get; set; }
        [JsonProperty("local_ip")]
        public string LocalIp { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
        public string RealPassword { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("latest_online")]
        public DateTime? LatestOnline { get; set; }
        [JsonProperty("earliest_storage_date")]
        public DateTime? EarliestStorageDate { get; set; }

        [JsonProperty("lock_flg")]
        public int LockFlg { get; set; }
        [JsonProperty("channels")]
        public List<ChannelDto> Channels { get; set; }
        [JsonIgnore]
        public StationDto Station { get; set; }
        [JsonProperty("dvr_lock_time_configs")]
        public List<DvrLockTimeConfig> DvrLockTimeConfigs { get; set; }
    }

    public class DvrLockTimeConfig
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
