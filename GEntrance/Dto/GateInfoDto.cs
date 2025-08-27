using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GEntrance.Dto
{
    public class GateInfoDto
    {
        [JsonProperty("id")]
        public string Id { set; get; }
        [JsonProperty("warehouse_id")]
        public int WarehouseId { set; get; }

        [JsonProperty("gate_id")]
        public int GateId { set; get; }

        [JsonProperty("direction")]
        public string Direction { set; get; }

        [JsonProperty("type")]
        public string Type { set; get; }


        [JsonProperty("results")]
        public List<LicensePlate> DetectPlates { set; get; }

        public class LicensePlate
        {
            [JsonProperty("image")]
            public string Image { get; set; }

            [JsonProperty("license_plate_image")]
            public string LicensePlateImage { get; set; }

            [JsonProperty("license_plate_str")]
            public string DetectedLicensePlate { get; set; }

            [JsonProperty("camera_ip")]
            public string CameraIp { get; set; }

            [JsonProperty("camera_port")]
            public int CameraPort { get; set; }
        }
    }
}
