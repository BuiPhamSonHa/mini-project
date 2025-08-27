using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEntrance.Dto
{
    public class CheckingDto
    {
        [JsonProperty("id")]
        public object Id { get; set; }

        [JsonProperty("station_id")]
        public int StationId { get; set; }

        [JsonProperty("station_name")]
        public object StationName { get; set; }

        [JsonProperty("gate_id")]
        public int GateId { get; set; }

        [JsonProperty("gate_name")]
        public string GateName { get; set; }

        [JsonProperty("direction")]
        public string Direction { get; set; }

        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }

        [JsonProperty("log_time")]
        public string LogTime { get; set; }

        [JsonProperty("error_code")]
        public object ErrorCode { get; set; }

        [JsonProperty("overview_images")]
        public object OverviewImages { get; set; }

        [JsonProperty("extra_overview_images")]
        public object ExtraOverviewImages { get; set; }

        [JsonProperty("license_plate_images")]
        public object LicensePlateImages { get; set; }

        [JsonProperty("open_type")]
        public object OpenType { get; set; }

        [JsonProperty("recognize_type")]
        public string RecognizeType { get; set; }

        [JsonProperty("overview_videos")]
        public object OverviewVideos { get; set; }

        [JsonProperty("extra_overview_videos")]
        public object ExtraOverviewVideos { get; set; }

        [JsonProperty("late")]
        public object Late { get; set; }

        [JsonProperty("user_name")]
        public string UserName { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("type")]
        public object Type { get; set; }

        [JsonProperty("card_number")]
        public string CardNumber { get; set; }

        [JsonProperty("door_no")]
        public object DoorNo { get; set; }

        [JsonProperty("reader_no")]
        public object ReaderNo { get; set; }

        [JsonProperty("event_category")]
        public object EventCategory { get; set; }

        [JsonProperty("reason_no")]
        public object ReasonNo { get; set; }

        [JsonProperty("controller_sn")]
        public object ControllerSn { get; set; }

        [JsonProperty("check_in_log")]
        public CheckInLogDto? CheckInLog { get; set; }
    }
}
