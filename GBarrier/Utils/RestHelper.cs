using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using GBarrier.Model;
using RestSharp;
using RestSharp.Authenticators;

namespace GBarrier.Utils
{
    public static class RestHelper
    {
        public static RestClient CreateRequest()
        {
            var resClient = new RestClient(Constants.BARRIER_BASE_URL);
            resClient.Authenticator = new JwtAuthenticator(Constants.BARRIER_TOKEN);
            return resClient;
        }

        public static List<CameraInfo> GetCamera()
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/camera", Method.GET);
                request.AddParameter("size", Constants.SIZE);
                request.AddParameter("page", Constants.PAGE);
                request.AddParameter("gate_ids", Constants.GATE_ID);
                request.AddParameter("station_ids", Constants.STATION_ID);

                IRestResponse<BaseResponse<List<CameraInfo>>> response = client.Execute<BaseResponse<List<CameraInfo>>>(request);

                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                } else
                {
                    throw new Exception("Không lấy được thông tin camera.");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static CameraInfo SendStatus(String pcMac)
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/camera/mac", Method.PUT);
                request.AddParameter("mac", pcMac);

                IRestResponse<BaseResponse<CameraInfo>> response = client.Execute<BaseResponse<CameraInfo>>(request);

                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    throw new Exception("Không gửi được thông tin máy tính");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static CameraInfo SendCameraStatus(String ip)
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/camera/ip", Method.PUT);
                request.AddParameter("ip", ip);

                IRestResponse<BaseResponse<CameraInfo>> response = client.Execute<BaseResponse<CameraInfo>>(request);

                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    throw new Exception("Không gửi được thông tin máy tính");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<TruckInfo> GetTruckComing()
        {
            var client = CreateRequest();
            var request = new RestRequest("/api/truck/get-truck-coming", Method.GET);
            request.AddParameter("station_id", Constants.STATION_ID);

            IRestResponse<BaseResponse<List<TruckInfo>>> response = client.Execute<BaseResponse<List<TruckInfo>>>(request);
            if (response != null && response.Data != null)
            {
                return response.Data.Data;
            }
            else
            {
                return null;
            }
        }
        public static List<License> GetLicense()
        {
            var client = CreateRequest();
            var request = new RestRequest("/api/license", Method.GET);
            request.AddParameter("type", "CAR");
            request.AddParameter("card_number", false);


            IRestResponse<BaseResponse<List<License>>> response = client.Execute<BaseResponse<List<License>>>(request);
            if (response != null && response.Data != null)
            {
                return response.Data.Data;
            }
            else
            {
                return null;
            }
        }

        public static List<LogInfo> GetLogs()
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/log", Method.GET);
                request.AddParameter("station_id", Constants.STATION_ID);
                request.AddParameter("gate_ids", Constants.GATE_ID);
                request.AddParameter("page", Constants.PAGE);
                request.AddParameter("size", Constants.SIZE);
                request.AddParameter("from", DateTime.UtcNow.AddDays(-1).ToString("o"));
                request.AddParameter("to", DateTime.UtcNow.ToString("o"));

                IRestResponse<BaseResponse<List<LogInfo>>> response = client.Execute<BaseResponse<List<LogInfo>>>(request);
                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    throw new Exception("Không lấy được thông tin lịch sử ra vào cổng.");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static LogInfo CreateLog(LogInfoJson logInfo)
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/log");
                request.RequestFormat = DataFormat.Json;
                request.Method = Method.POST;
                request.AddParameter("station_id", logInfo.StationId);
                request.AddParameter("gate_id", logInfo.GateId);
                request.AddParameter("direction", logInfo.Direction);
                request.AddParameter("license_plate", logInfo.LicensePlate);
                request.AddParameter("log_time", logInfo.LogTime);
                request.AddParameter("open_type", logInfo.OpenType);
                request.AddParameter("late", logInfo.Late);
                request.AddParameter("type", Constants.TYPE_CAR);
                if (logInfo.OverviewImages != null)
                {
                    foreach (byte[] overviewImage in logInfo.OverviewImages)
                    {
                        request.AddFile("overview_images", overviewImage, "");
                    }
                }
                if(logInfo.LicensePlateImages != null)
                {
                    foreach (byte[] licensePlateImage in logInfo.LicensePlateImages)
                    {
                        request.AddFile("license_plate_images", licensePlateImage, "");
                    }
                }              
                IRestResponse<BaseResponse<LogInfo>> response = client.Execute<BaseResponse<LogInfo>>(request);
                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static SettingData GetSetting(String key)
        {
            try
            {
                var client = CreateRequest();
                var request = new RestRequest("/api/setting/update-setting", Method.GET);
                request.AddParameter("key", key);

                IRestResponse<BaseResponse<SettingData>> response = client.Execute<BaseResponse<SettingData>>(request);

                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    throw new Exception("Không gửi được thông tin máy tính");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
