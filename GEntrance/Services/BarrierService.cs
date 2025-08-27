using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Documents;
using GDevice.Common.BusinessModel;
using GEntrance.Dto;
using GEntrance.Utils;
using Newtonsoft.Json;
using RestSharp;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace GEntrance.Services
{
    public class BarrierService : BaseService, IBarrierService
    {
        public BarrierService() : base(App.MyEnv["BaseUrl"], "barrier/api")
        {

        }

        public async Task<BaseResponse<CheckingDto>> Log(string stationId, int gateId, string licensePlate, string direction,
            DateTime logTime, string overviewImage, string licenseImage, string openType)
        {
            var request = new RestRequest(Method.POST);
            string path = $"log";
            if (string.IsNullOrEmpty(stationId) == false)
            {
                request.AddQueryParameter("station_id", stationId);
            }

            if (string.IsNullOrEmpty(licensePlate) == false)
            {
                request.AddQueryParameter("license_plate", licensePlate);
            }

            if (string.IsNullOrEmpty(direction) == false)
            {
                request.AddQueryParameter("direction", direction);
            }

            if (gateId > 0)
            {
                request.AddQueryParameter("gate_id", gateId.ToString());
            }

            if (logTime != DateTime.MinValue)
            {
                request.AddQueryParameter("log_time", logTime.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            // var body = JsonConvert.SerializeObject(new
            // {
            //     overview_images = "",
            //     license_plate_images = "",
            // });

            request.AddQueryParameter("type", "CAR");

            if (string.IsNullOrEmpty(openType))
            {
                openType = Constants.OpenType.AUTO.ToString();
            }

            request.AddQueryParameter("open_type", openType);
            if (string.IsNullOrEmpty(overviewImage) == false)
            {
                request.AddFile("overview_images", Convert.FromBase64String(overviewImage), "overviewImage.jpg");
            }
            if (string.IsNullOrEmpty(licenseImage) == false)
            {
                request.AddFile("license_plate_images", Convert.FromBase64String(licenseImage), "licenseImage.jpg");
            }
            // request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<CheckingDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<CheckingDto>> LogMoto(string stationId, int gateId, int cardNumber, string licensePlate, string direction,
            DateTime logTime, string overviewImage, string licenseImage, string openType)
        {
            var request = new RestRequest(Method.POST);
            string path = $"log/moto/";
            if (string.IsNullOrEmpty(stationId) == false)
            {
                request.AddQueryParameter("station_id", stationId);
            }

            if (string.IsNullOrEmpty(licensePlate) == false)
            {
                request.AddQueryParameter("license_plate", licensePlate);
            }

            if (string.IsNullOrEmpty(direction) == false)
            {
                request.AddQueryParameter("direction", direction);
            }

            if (gateId > 0)
            {
                request.AddQueryParameter("gate_id", gateId.ToString());
            }

            if (cardNumber > 0)
            {
                request.AddQueryParameter("card_number", cardNumber.ToString());
            }
            logTime = DateTime.Now;
            if (logTime != DateTime.MinValue)
            {
                request.AddQueryParameter("log_time", logTime.ToString("yyyy-MM-dd HH:mm:ss"));
            }


            if (string.IsNullOrEmpty(openType))
            {
                openType = Constants.OpenType.AUTO.ToString();
            }
            request.AddQueryParameter("open_type", openType);


            if (string.IsNullOrEmpty(overviewImage) == false)
            {
                request.AddFile("overview_images", Convert.FromBase64String(overviewImage), "overviewImage.jpg");
            }
            if (string.IsNullOrEmpty(licenseImage) == false)
            {
                request.AddFile("license_plate_images", Convert.FromBase64String(licenseImage), "licenseImage.jpg");
            }
            // request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<CheckingDto>>(path, request);
            return response.Data;
        }

        public Task<BaseResponse<Channel>> GetLogMoto(string stationId, int gateId, string licensePlate,
            string direction, DateTime logTime)
        {
            var request = new RestRequest(Method.GET);
            string path = $"log/moto/";
            if (string.IsNullOrEmpty(stationId) == false)
            {
                request.AddQueryParameter("station_id", stationId);
            }

            if (string.IsNullOrEmpty(licensePlate) == false)
            {
                request.AddQueryParameter("license_plate", licensePlate);
            }

            if (string.IsNullOrEmpty(direction) == false)
            {
                request.AddQueryParameter("direction", direction);
            }

            if (gateId > 0)
            {
                request.AddQueryParameter("gate_id", gateId.ToString());
            }

            if (logTime != DateTime.MinValue)
            {
                request.AddQueryParameter("log_time", logTime.ToString());
            }

            return null;
        }

        public async Task<BaseResponse<List<CartDto>>> GetRegisterPlate(string type, bool isCardNumber, string stationId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"license/";
            request.AddQueryParameter("type", type);
            request.AddQueryParameter("card_number", isCardNumber.ToString());
            request.AddQueryParameter("station_id", stationId);
            var response = await this.DoGet<BaseResponse<List<CartDto>>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<CartDto>> GetCardInfo(uint cardId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"license/card-number";
            request.AddQueryParameter("card_number", cardId.ToString());
            request.AddQueryParameter("station_id", App.StationId);
            var response = await this.DoGet<BaseResponse<CartDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<CartDto>>> SaveCardInfo(List<CartDto> registerLicensePlateDtos)
        {
            var request = new RestRequest(Method.GET);
            string path = $"license/moto";
            var body = JsonConvert.SerializeObject(registerLicensePlateDtos);
            request.AddQueryParameter("station_id", App.StationId);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<List<CartDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<CartDto>> DeleteCardInfo(uint cardId)
        {
            var request = new RestRequest(Method.DELETE);
            string path = $"license/card-number";
            request.AddQueryParameter("station_id", App.StationId);
            request.AddQueryParameter("card_number", cardId.ToString());
            var response = await this.DoGet<BaseResponse<CartDto>>(path, request);
            return response.Data;
        }

    }
}
