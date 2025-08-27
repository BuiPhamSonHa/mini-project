using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class ChangeChannelTitleRequest
    {
        [JsonProperty("ip")]
        public string Ip { get; set; }
        [JsonProperty("port")]
        public int Port { get; set; }
        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }
        [JsonProperty("channel_no")]
        public int ChannelNo { get; set; }
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
    }
}
