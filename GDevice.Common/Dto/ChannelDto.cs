using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using GDevice.Common.UIModel;

namespace GDevice.Common.Dto
{
    public class ChannelDto
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("dvr_id")]
        public string DvrId { get; set; }
        [JsonProperty("channel_name")]
        public string ChannelName { get; set; }
        [JsonProperty("channel_no")]
        public int ChannelNo { get; set; }
        [JsonProperty("lock_flg")]
        public int LockFlag { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("latest_online")]
        public string LastestOnline { get; set; }
        [JsonProperty("channel_types")]
        public List<int> ChannelTypes { get; set; } = new List<int>();
        [JsonIgnore]
        public DvrDto Dvr { get; set; }
        [JsonProperty("admin_checked")]
        public AdminChecked AdminChecked { get; set; }
    }
}
