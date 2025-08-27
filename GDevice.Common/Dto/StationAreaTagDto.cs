using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class StationAreaTagDto
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("_id")]
        public string Id { get; set; }
    }

    public class StationAreaTagChannelDto
    {
        [JsonProperty("_id")]
        public string ChannelId { get; set; }
        [JsonProperty("area_tag_ids")]
        public List<StationAreaTagChannelAreaTag> AreaTagIds { get; set; }
    }
    public class StationAreaTagChannelAreaTag
    {
        [JsonProperty("area_tag_id")]
        public string Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
