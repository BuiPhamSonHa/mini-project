

using Newtonsoft.Json;

namespace GBarrier.Model
{
    public class AppVersionDto
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("released_date")]
        public string ReleasedDate { get; set; }

        [JsonProperty("released_by")]
        public string ReleasedBy { get; set; }

        [JsonProperty("released_by_mail")]
        public string ReleasedByMail { get; set; }

        [JsonProperty("download_link")]
        public string DownloadLink { get; set; }

        [JsonProperty("guide_doc_link")]
        public string GuideDocLink { get; set; }
    }
}
