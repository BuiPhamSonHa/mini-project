using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Dto
{
    public class BaseResponse<T>
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("data")]
        public T Data { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("count")]
        public int? Count;
        [JsonProperty("meta")]
        public MetaResponse Meta;
    }

    public class MetaResponse
    {
        [JsonProperty("count")]
        public int Count { get; set; }
    }
}
