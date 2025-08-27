using Newtonsoft.Json;

namespace GBarrier
{
    public class LiveBoxData
    {
        [JsonProperty("public_ip")]
        public string PublicIp { get; set; }

        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("channel_no")]
        public int ChannelNo { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}