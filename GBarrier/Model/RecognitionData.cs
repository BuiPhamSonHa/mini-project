using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.Model
{
    public class RecognitionData
    {
        [JsonProperty("warehouse_id")]
        public int WarehouseId { set; get; }

        [JsonProperty("gate_id")]
        public int GateId { set; get; }

        [JsonProperty("direction")]
        public String Direction { set; get; }

        [JsonProperty("results")]
        public List<LicensePlate> Results { set; get; }

        public class LicensePlate
        {
            [JsonProperty("image")]
            public String Image;

            [JsonProperty("license_plate_image")]
            public String LicensePlateImage;

            [JsonProperty("license_plate_str")]
            public String LicensePlateStr;

            [JsonProperty("camera_ip")]
            public String CameraIp;

            [JsonProperty("camera_port")]
            public int CameraPort;
        }
    }
}
