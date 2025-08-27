using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.BusinessModel
{
    public class UserLayout
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("screen")]
        public string Screen { get; set; }
        [JsonProperty("layout")]
        public string Layout { get; set; }
        [JsonProperty("tab")]
        public string Tab { get; set; }
        [JsonProperty("name")]
        public string BookmarkName { get; set; }
        [JsonProperty("filter_stations")]
        public List<string> FilterStations { get; set; }
        [JsonProperty("boxes")]
        public List<BoxLayout> Boxes { get; set; }
    }

    public class BoxLayout
    {
        [JsonProperty("row_index")]
        public int RowIndex { get; set; }
        [JsonProperty("column_index")]
        public int ColumnIndex { get; set; }
        [JsonProperty("station_id")]
        public string Station { get; set; }
        [JsonProperty("dvr")]
        public string Dvr { get; set; }
        [JsonProperty("channel")]
        public string Channel { get; set; }
        [JsonProperty("selectedDateTime")]
        public DateTime SelectedDateTime { get; set; }
    }
}
