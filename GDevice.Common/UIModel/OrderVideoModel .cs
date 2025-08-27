using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class OrderVideoModel : INotifyPropertyChanged
    {

        [JsonProperty("video_playlist_id")]
        public string VideoPlaylistId { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("dvr_name")]
        public string DvrName { get; set; }

        [JsonProperty("channel_name")]
        public string ChannelName { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
