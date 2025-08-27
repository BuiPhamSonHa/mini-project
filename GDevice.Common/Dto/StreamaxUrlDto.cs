using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.Dto
{
    public class StreamaxUrlDto
    {
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    public class CreateDownloadTaskDto
    {
        [JsonProperty("taskid")]
        public int TaskId { get; set; }
    }
    public class DownloadTaskStatusDto
    {
        [JsonProperty("taskid")]
        public int TaskId { get; set; }
        [JsonProperty("percent")]
        public int Percent { get; set; }
        [JsonProperty("state")]
        public int State { get; set; }
    }
    public class DownloadQueryFileDto
    {
        [JsonProperty("dir")]
        public string Directory { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
