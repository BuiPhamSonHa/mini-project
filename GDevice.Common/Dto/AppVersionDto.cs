
using Newtonsoft.Json;

namespace GDevice.Common.Dto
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

        [JsonIgnore]
        public NewFeature NewFeature { get; set; }

        [JsonProperty("download_link")]
        public string DownloadLink { get; set; }

        [JsonProperty("guide_doc_link")]
        public string GuideDocLink { get; set; }

        [JsonProperty("settings")]
        public AppSettingDto Settings { get; set; }

    }

    public class AppSettingDto
    {
        [JsonProperty("is_convert_video_when_download")]
        public string IsConvertVideoWhenDownload { get; set; }
    }
}
