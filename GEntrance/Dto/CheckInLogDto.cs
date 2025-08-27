using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEntrance.Dto
{
    public class CheckInLogDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("stationId")]
        public int StationId { get; set; }

        [JsonProperty("gateId")]
        public int GateId { get; set; }

        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }

        [JsonProperty("direction")]
        public string Direction { get; set; }

        [JsonProperty("log_time")]
        public DateTime LogTime { get; set; }

        [JsonProperty("errorCode")]
        public object ErrorCode { get; set; }

        [JsonProperty("overview_images")]
        public List<string> OverviewImages { get; set; }

        [JsonProperty("license_plate_images")]
        public List<string> LicensePlateImages { get; set; }

        [JsonProperty("openType")]
        public object OpenType { get; set; }

        [JsonProperty("recognizeType")]
        public string RecognizeType { get; set; }

        [JsonProperty("overviewVideos")]
        public object OverviewVideos { get; set; }

        [JsonProperty("updatedDate")]
        public object UpdatedDate { get; set; }

        [JsonProperty("startTime")]
        public DateTime StartTime { get; set; }

        [JsonProperty("endTime")]
        public object EndTime { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("total")]
        public object Total { get; set; }

        [JsonProperty("timeIn")]
        public object TimeIn { get; set; }

        [JsonProperty("timeOut")]
        public object TimeOut { get; set; }

        [JsonProperty("type")]
        public object Type { get; set; }

        [JsonProperty("late")]
        public object Late { get; set; }

        [JsonProperty("doorNo")]
        public object DoorNo { get; set; }

        [JsonProperty("readerNo")]
        public object ReaderNo { get; set; }

        [JsonProperty("eventCategory")]
        public object EventCategory { get; set; }

        [JsonProperty("reasonNo")]
        public object ReasonNo { get; set; }

        [JsonProperty("controllerSn")]
        public object ControllerSn { get; set; }

        [JsonProperty("cardNumber")]
        public string CardNumber { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("mac")]
        public object Mac { get; set; }

        [JsonProperty("faceImageUrl")]
        public object FaceImageUrl { get; set; }

        [JsonProperty("rootFaceImageUrl")]
        public object RootFaceImageUrl { get; set; }

        [JsonProperty("frameImageUrl")]
        public object FrameImageUrl { get; set; }

        [JsonProperty("personImageUrl")]
        public object PersonImageUrl { get; set; }

        [JsonProperty("uniformInfo")]
        public object UniformInfo { get; set; }

        [JsonProperty("cardInfo")]
        public object CardInfo { get; set; }

        [JsonProperty("score")]
        public object Score { get; set; }

        [JsonProperty("timestamp")]
        public object Timestamp { get; set; }
    }
}
