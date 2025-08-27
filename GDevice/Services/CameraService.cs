using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Xml.Linq;
using Dragablz.Dockablz;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Extensions;

namespace GDevice.Services
{
    public class CameraService : BaseService, ICameraService
    {
        public CameraService() : base(App.MyEnv["BaseUrl"], "camera/v2")
        {
            
        }

        public async Task<BaseResponse<List<UserLayout>>> GetListBookmark()
        {
            var request = new RestRequest(Method.GET);
            const string path = "user-markup-channels";
            var response = await this.DoGet<BaseResponse<List<UserLayout>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<UserLayout>> AddBookmark(UserLayout layout)
        {
            var request = new RestRequest(Method.POST);
            const string path = "user-markup-channels";
            var body = JsonConvert.SerializeObject(layout);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<UserLayout>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<UserLayout>> EditBookmark(UserLayout layout)
        {
            var request = new RestRequest(Method.POST);
            string path = $"user-markup-channels/{layout.Id}";
            var body = JsonConvert.SerializeObject(layout);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<UserLayout>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<int>> DeleteBookmark(UserLayout layout)
        {
            var request = new RestRequest(Method.POST);
            string path = $"user-markup-channels/{layout.Id}";
            var body = JsonConvert.SerializeObject(layout);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoDelete<BaseResponse<int>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<StationAreaTagDto>>> GetStationAreaTags(string stationId)
        {
            var request = new RestRequest(Method.GET);
            const string path = "station-area-tags";
            request.AddQueryParameter("station_id", stationId);
            var response = await this.DoGet<BaseResponse<List<StationAreaTagDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StationAreaTagDto>> UpdateStationAreaTags(string tagId, string name)
        {
            var request = new RestRequest(Method.PUT);
            string path = $"station-area-tags/{tagId}";
            var body = JsonConvert.SerializeObject(new { name });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<StationAreaTagDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StationAreaTagDto>> AddStationAreaTag(string stationId, string name)
        {
            var request = new RestRequest(Method.POST);
            const string path = "station-area-tags";
            var body = JsonConvert.SerializeObject(new {station_id = stationId, name});
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<StationAreaTagDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StationAreaTagDto>> AddStationAreaTagToChannel(string channelId, List<string> tags)
        {
            var request = new RestRequest(Method.PUT);
            string path = $"channels/{channelId}/area-tags";
            var body = JsonConvert.SerializeObject(new { area_tag_ids = tags });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<StationAreaTagDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StationAreaTagDto>> RemoveStationAreaTag(string tagId)
        {
            var request = new RestRequest(Method.DELETE);
            string path = $"station-area-tags/{tagId}";
            var response = await this.DoDelete<BaseResponse<StationAreaTagDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<StationAreaTagChannelDto>>> GetStationAreaTagsInStation(string stationId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"stations/{stationId}/channel-area-tags";
            var response = await this.DoGet<BaseResponse<List<StationAreaTagChannelDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<DvrDto>> UpdateDvrPublicIp(string dvrId, string publicIp)
        {
            var request = new RestRequest(Method.PUT);
            string path = $"internal/dvrs/{dvrId}/public-ip";
            var body = JsonConvert.SerializeObject(new { public_ip = publicIp });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            request.AddHeader("x-access-token",
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6Im5naGlhbnQiLCJ1c2VyX2lkIjoiNWMxMjAwMTUxMzk0YzgzNWNlZWMyOGVlIiwibmFtZSI6Ik7DtG5nIFRydW5nIE5naMSpYSIsInN0YXR1cyI6InZlcmlmaWVkIiwiaWF0IjoxNTc3MjQ1Mjc1fQ.NXTjm4jG6UlDVYUUdXWvXobPgWfGYhRNLeTuNnbx3NM");
            var response = await this.DoPut<BaseResponse<DvrDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<Station>>> GetListStationConvert()
        {
            var request = new RestRequest(Method.GET);
            const string path = "stations/convert";
            var response = await this.DoGet<BaseResponse<List<Station>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<UserModel>> GetMe()
        {
            var request = new RestRequest(Method.GET);
            const string path = "me";
            var response = await this.DoGet<BaseResponse<UserModel>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<ProvinceDto>>> GetListUserProvince(int channelType = 0)
        {
            var request = new RestRequest(Method.GET);
            const string path = "provinces/permissions";
            if (channelType > 0)
            {
                request.AddParameter("channel_type", channelType);
            }
            var response = await this.DoGet<BaseResponse<List<ProvinceDto>>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<List<StationDto>>> GetListStationInProvince(string provinceId, int channelType = 0)
        {
            var request = new RestRequest(Method.GET);
            const string path = "provinces/permissions";
            if (channelType > 0)
            {
                request.AddParameter("channel_type", channelType);
            }
            request.AddParameter("province_id", provinceId);
            var response = await this.DoGet<BaseResponse<List<StationDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<LogActionRequest>> LogAction(LogActionRequest logActionRequest)
        {
            if (string.IsNullOrEmpty(logActionRequest.Info.StartTime))
            {
                logActionRequest.Info.StartTime = string.Empty;
            }
            if (string.IsNullOrEmpty(logActionRequest.Info.EndTime))
            {
                logActionRequest.Info.EndTime = string.Empty;
            }
            var request = new RestRequest(Method.POST);
            const string path = "effect-logs";
            var body = JsonConvert.SerializeObject(logActionRequest);
            request.AddParameter("application/json", body, ParameterType.RequestBody);

            return (await this.DoPost<BaseResponse<LogActionRequest>>(path, request)).Data;
        }
        public Task LogTruckAction(LogActionRequest logActionRequest)
        {
            var request = new RestRequest(Method.POST);
            const string path = "truck-camera-effect-logs";
            var body = JsonConvert.SerializeObject(logActionRequest);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            return this.DoPost<BaseResponse<bool>>(path, request);
        }

        public async Task<BaseResponse<ChannelModel>> ChangeChannelStatus(string channelId, int channelType)
        {
            var request = new RestRequest(Method.GET);
            string path = $"channels/{channelId}/change-type";
            request.AddParameter("channel_type", channelType.ToString());
            var response = await this.DoPut<BaseResponse<ChannelModel>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<DvrDto>>> GetListDvrInStation(string stationId, int channelType = 0)
        {
            var request = new RestRequest(Method.GET);
            string path = $"stations/{stationId}/dvrs/attach-channels";
            if (channelType > 0)
            {
                request.AddParameter("channel_type", channelType);
            }
            var response = await this.DoGet<BaseResponse<List<DvrDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<JArray>> GetTruckVideoStorage(string licensePlate, int setupPosition, string startTime)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/query-calendar";
            request.AddQueryParameter("license_plate", licensePlate);
            request.AddQueryParameter("setup_position", setupPosition.ToString());
            request.AddQueryParameter("start_time", startTime);
            var response = await this.DoGet<BaseResponse<JArray>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<List<VideoTimeDto>>> GetTruckVideoHistoryFile(string licensePlate, int setupPosition, string startTime, string endTime)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/query-history-file";
            request.AddQueryParameter("license_plate", licensePlate);
            request.AddQueryParameter("setup_position", setupPosition.ToString());
            request.AddQueryParameter("start_time", startTime);
            request.AddQueryParameter("end_time", endTime);
            var response = await this.DoGet<BaseResponse<List<VideoTimeDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<BagOrderStationModel>>> GetVideosByBagOrder(string packageOrder)
        {
            var request = new RestRequest(Method.GET);
            string path = $"bag-orders/{packageOrder}/order-videos?platform=app_desktop";
            var response = await this.DoGet<BaseResponse<List<BagOrderStationModel>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<OrderModel>> GetVideosByPackageOrder(string packageOrder)
        {
            var request = new RestRequest(Method.GET);
            string path = $"pkg-orders/{packageOrder}/order-videos?platform=app_desktop";

            var response = await this.DoGet<BaseResponse<OrderModel>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<JToken>> GetChannelVideoStorage(string channelId, long from, long to)
        {
            var request = new RestRequest(Method.GET);
            string path = $"channels/{channelId}/video-storage?from_date={from}&to_date={to}";

            var response = await this.DoGet<BaseResponse<JToken>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<DvrDto>>> GetListDvrAttachChannel(string regionQuery, string provinceQuery, string stationQuery, string channelStatus)
        {
            var request = new RestRequest(Method.GET);
            string path = $"dvrs/attach-channels";
            var queryString = "?station_search={\"station_id\": [stationQuery], \"province_id\": [provinceQuery], \"region_id\": [regionQuery]}";
            queryString = queryString.Replace("regionQuery", regionQuery);
            queryString = queryString.Replace("provinceQuery", provinceQuery);
            queryString = queryString.Replace("stationQuery", stationQuery);
            path += queryString;
            request.AddQueryParameter("user_type", "admin");
           
            if (string.IsNullOrEmpty(channelStatus) == false)
            {
                request.AddQueryParameter("channel_status", channelStatus);
            }
            var response = await this.DoGet<BaseResponse<List<DvrDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<DvrDto>>> GetInspectionDvrAttachChannel(string regionQuery, string provinceQuery, string stationQuery)
        {
            var request = new RestRequest(Method.GET);
            string path = $"inspection/dvrs/attach-channels";
            var queryString = "?station_search={\"station_id\": [stationQuery], \"province_id\": [provinceQuery], \"region_id\": [regionQuery]}";
            queryString = queryString.Replace("regionQuery", regionQuery);
            queryString = queryString.Replace("provinceQuery", provinceQuery);
            queryString = queryString.Replace("stationQuery", stationQuery);
            path += queryString;
            var response = await this.DoGet<BaseResponse<List<DvrDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<StaticAdminStationDataModel>>> GetAdminStations(string regionQuery, string provinceQuery, string stationQuery)
        {
            var request = new RestRequest(Method.GET);
            string path = $"admin/stations";
            var queryString = "?station_search={\"station_id\": [stationQuery], \"province_id\": [provinceQuery], \"region_id\": [regionQuery]}";
            queryString = queryString.Replace("regionQuery", regionQuery);
            queryString = queryString.Replace("provinceQuery", provinceQuery);
            queryString = queryString.Replace("stationQuery", stationQuery);
            path += queryString;
            var response = await this.DoGet<BaseResponse<List<StaticAdminStationDataModel>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<TruckCameraDto>>> GetInspectionTruckCameras(string regionQuery, string provinceQuery, string stationQuery, string plateQuery, string status)
        {
            var request = new RestRequest(Method.GET);
            string path = $"inspection/truck-cameras";
            var queryString = "?station_search={\"station_id\": [stationQuery], \"province_id\": [provinceQuery], \"region_id\": [regionQuery]}";
            queryString = queryString.Replace("regionQuery", regionQuery);
            queryString = queryString.Replace("provinceQuery", provinceQuery);
            queryString = queryString.Replace("stationQuery", stationQuery);
            path += queryString;

            if (string.IsNullOrEmpty(plateQuery) == false)
            {
                request.AddQueryParameter("license_plate", plateQuery);
            }
            if (string.IsNullOrEmpty(status) == false)
            {
                request.AddQueryParameter("status", status);
            }

            var response = await this.DoGet<BaseResponse<List<TruckCameraDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<TruckCameraDto>>> GetTruckCameras(int limit, int offset, string stationQueryString, string plateQueryString)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras";
            path += stationQueryString;

            request.AddQueryParameter("limit", limit.ToString());
            request.AddQueryParameter("offset", offset.ToString());
            if (string.IsNullOrEmpty(plateQueryString) == false)
            {
                request.AddQueryParameter("license_plate", plateQueryString);
            }

            var response = await this.DoGet<BaseResponse<List<TruckCameraDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StaticStationDataModel>> GetInspectionStations()
        {
            var request = new RestRequest(Method.GET);
            const string path = "inspection/stations";
            var response = await this.DoGet<BaseResponse<StaticStationDataModel>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<object>> AdminCheck(string channelId, string tagged, string passed)
        {
            var request = new RestRequest(Method.PUT);
            string path = $"channels/{channelId}/admin-checked";
            
            if (string.IsNullOrEmpty(tagged) == false)
            {
                request.AddParameter("tagged", tagged);
            }
            if (string.IsNullOrEmpty(passed) == false)
            {
                request.AddParameter("passed", passed);
            }
            var response = await this.DoPut<BaseResponse<object>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<GreenBoxStationModel>>> GetVideosByGreenBox(string packageOrder)
        {
            var request = new RestRequest(Method.GET);
            string path = $"green-boxs/{packageOrder}/videos?platform=app_desktop";
          
            var response = await this.DoGet<BaseResponse<List<GreenBoxStationModel>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<object>> ChangeDvrLockStatus(string dvrId, bool isLock)
        {
            string path = $"admin/dvr-locking?dvr_id={dvrId}&platform=app_desktop";
            var request = new RestRequest(Method.PUT);
            // Change from lock to unlock,
            var body = new
            {
                lock_flg = isLock ? 1 : 0
            };
            request.AddParameter("application/json", JsonConvert.SerializeObject(body), ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<object>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<object>> ChangeTruckLockStatus(string id, bool isLock)
        {
            string path = $"truck-cameras/{id}/locking?platform=app_desktop";
            var request = new RestRequest(Method.PUT);
            var body = new
            {
                lock_flg = isLock ? 1 : 0
            };
            request.AddParameter("application/json", JsonConvert.SerializeObject(body), ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<object>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<AppVersionDto>> CheckAppVersion()
        {
            var request = new RestRequest(Method.GET);
            string path = $"settings/key/{App.AppDesktopReleaseKey}";
            var response = await this.DoGet<BaseResponse<AppVersionDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<StreamaxUrlDto>> GetStreamaxLink(string plate, int setupPosition)
        {
            var request = new RestRequest(Method.GET);
            const string path = "truck-cameras/stream";
            request.AddParameter("license_plate", plate);
            request.AddParameter("setup_position", setupPosition);
            var response = await this.DoGet<BaseResponse<StreamaxUrlDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<StreamaxUrlDto>>> GetStreamaxPlaybackLink(string plate, int setupPosition, DateTime startTime, DateTime endTime)
        {
            var request = new RestRequest(Method.GET);
            const string path = "truck-cameras/playback";
            request.AddParameter("license_plate", plate);
            request.AddParameter("setup_position", setupPosition);
            request.AddParameter("start_time", startTime.ToString("yyyy-MM-dd HH:mm:ss"));
            request.AddParameter("end_time", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
            var response = await this.DoGet<BaseResponse<List<StreamaxUrlDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<string>> ClosureStreamax(string sessionId)
        {
            sessionId = sessionId.Split('/')[0];
            var request = new RestRequest(Method.POST);
            const string path = "truck-cameras/stream-closure";
            var body = JsonConvert.SerializeObject(new
            {
                session_id = sessionId
            });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<string>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<CreateDownloadTaskDto>> TruckCreateDownloadTask(string licensePlate, int setupPosition, string startTime, string endTime)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/create-download-task";
            request.AddQueryParameter("license_plate", licensePlate);
            request.AddQueryParameter("setup_position", setupPosition.ToString());
            request.AddQueryParameter("start_time", startTime);
            request.AddQueryParameter("end_time", endTime);
            var response = await this.DoGet<BaseResponse<CreateDownloadTaskDto>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<DownloadTaskStatusDto>>> TruckQueryDownloadTaskStatus(int taskId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/query-download-task-status";
            request.AddQueryParameter("task_id", taskId.ToString());
            var response = await this.DoGet<BaseResponse<List<DownloadTaskStatusDto>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<DownloadQueryFileDto>>> TruckQueryDownloadFileList(int taskId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/query-download-file-list";
            request.AddQueryParameter("task_id", taskId.ToString());
            var response = await this.DoGet<BaseResponse<List<DownloadQueryFileDto>>>(path, request);
            return response.Data;
        }

        public byte[] TruckQueryDownloadFileToLocal(string name, string dir)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/download-to-local";
            request.AddQueryParameter("name", name);
            request.AddQueryParameter("dir", dir);
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            var response = Client.DownloadData(request);
            return response;
        }

        public async Task<BaseResponse<string>> TruckDeleteTask(int taskId)
        {
            var request = new RestRequest(Method.GET);
            string path = $"truck-cameras/delete-task";
            request.AddQueryParameter("task_id", taskId.ToString());
            var response = await this.DoGet<BaseResponse<string>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<DvrLockingCheckDto>> MobileDvrLockingCheck(List<string> dvrIds)
        {
            var request = new RestRequest(Method.GET);
            string path = $"mobile/dvr-locking-check?";

            for (var index = 0; index < dvrIds.Count; index++)
            {
                var dvrId = dvrIds[index];
                var suffix = "&";
                if (index == dvrIds.Count - 1)
                {
                    suffix = string.Empty;
                }
                path += $"dvr_ids={dvrId}{suffix}";
            }

            var response = await this.DoGet<BaseResponse<DvrLockingCheckDto>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<DvrLockingByTimeCheckDto>> DvrLockingByTimeCheck(List<string> dvrIds)
        {
            var request = new RestRequest(Method.GET);
            string path = $"mobile/dvr-locking-configs?";

            for (var index = 0; index < dvrIds.Count; index++)
            {
                var dvrId = dvrIds[index];
                var suffix = "&";
                if (index == dvrIds.Count - 1)
                {
                    suffix = string.Empty;
                }
                path += $"dvr_ids={dvrId}{suffix}";
            }

            var response = await this.DoGet<BaseResponse<DvrLockingByTimeCheckDto>>(path, request);
            if (response.Data.Data != null && response.Data.Data.LockStatus is {Count: > 0})
            {
                foreach (var item in response.Data.Data.LockStatus)
                {
                    if (item.Value.LockTimeConfigs is { Count: > 0 })
                    {
                        foreach (var config in item.Value.LockTimeConfigs)
                        {
                            if (config.Start.Kind == DateTimeKind.Utc)
                            {
                                config.Start = config.Start.ToLocalTime();
                            }
                            if (config.End.Kind == DateTimeKind.Utc)
                            {
                                config.End = config.End.ToLocalTime();
                            }
                        }
                    }
                }
            }
            return response.Data;
        }

        public async Task<BaseResponse<DvrLockingCheckDto>> MobileTruckLockingCheck(List<string> dvrIds)
        {
            var request = new RestRequest(Method.GET);
            string path = $"mobile/truck-camera-locking-check?";

            for (var index = 0; index < dvrIds.Count; index++)
            {
                var dvrId = dvrIds[index];
                var suffix = "&";
                if (index == dvrIds.Count - 1)
                {
                    suffix = string.Empty;
                }
                path += $"camera_ids={dvrId}{suffix}";
            }

            var response = await this.DoGet<BaseResponse<DvrLockingCheckDto>>(path, request);
            return response.Data;
        }
    }
}
