using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using Newtonsoft.Json.Linq;

namespace GDevice.Services
{
    public interface ICameraService
    {
        /// <summary>
        /// Lấy danh sách kho đã được convert
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<List<Station>>> GetListStationConvert();
        /// <summary>
        /// Lấy thông tin user
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<UserModel>> GetMe();

        /// <summary>
        /// Lấy danh sách tỉnh/thành phố theo user và channelType
        /// </summary>
        /// <param name="channelType">Loại channel của camera</param>
        /// <returns></returns>
        public Task<BaseResponse<List<ProvinceDto>>> GetListUserProvince(int channelType = 0);

        /// <summary>
        /// Lấy danh sách kho trong tỉnh theo channelType
        /// </summary>
        /// <param name="provinceId">Id của tỉnh/thành phố</param>
        /// <param name="channelType">Loại channel</param>
        /// <returns></returns>
        public Task<BaseResponse<List<StationDto>>> GetListStationInProvince(string provinceId, int channelType = 0);

        /// <summary>
        /// Log hành động thao tác trên app
        /// </summary>
        /// <param name="logActionRequest">Thông tin hành động</param>
        /// <returns></returns>
        public Task<BaseResponse<LogActionRequest>> LogAction(LogActionRequest logActionRequest);
        public Task LogTruckAction(LogActionRequest logActionRequest);
        /// <summary>
        /// Thay đổi status của mắt cam
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="channelType"></param>
        /// <returns></returns>
        public Task<BaseResponse<ChannelModel>> ChangeChannelStatus(string channelId, int channelType);

        /// <summary>
        /// Lấy danh sách đầu thu trong kho theo channelType
        /// </summary>
        /// <param name="stationId">Id của kho</param>
        /// <param name="channelType">Loại channel</param>
        /// <returns></returns>
        public Task<BaseResponse<List<DvrDto>>> GetListDvrInStation(string stationId, int channelType = 0);

        /// <summary>
        /// Lấy danh sách Dvr Attach Channel
        /// </summary>
        /// <param name="regionQuery"></param>
        /// <param name="provinceQuery"></param>
        /// <param name="stationQuery"></param>
        /// <param name="channelStatus"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<DvrDto>>> GetListDvrAttachChannel(string regionQuery, string provinceQuery, string stationQuery, string channelStatus);
        /// <summary>
        /// Lấy thông tin video của mắt cam
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public Task<BaseResponse<JToken>> GetChannelVideoStorage(string channelId, long from, long to);
        public Task<BaseResponse<JArray>> GetTruckVideoStorage(string licensePlate, int setupPosition, string startTime);

        public Task<BaseResponse<List<VideoTimeDto>>> GetTruckVideoHistoryFile(string licensePlate, int setupPosition,
            string startTime, string endTime);


        /// <summary>
        /// Lấy video theo bao
        /// </summary>
        /// <param name="packageOrder"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<BagOrderStationModel>>> GetVideosByBagOrder(string packageOrder);
        /// <summary>
        /// Lấy video theo package order
        /// </summary>
        /// <param name="packageOrder"></param>
        /// <returns></returns>
        public Task<BaseResponse<OrderModel>> GetVideosByPackageOrder(string packageOrder);

        /// <summary>
        /// Lấy danh sách Dvr Channel cho Màn hình Thanh tra
        /// </summary>
        /// <param name="regionQuery"></param>
        /// <param name="provinceQuery"></param>
        /// <param name="stationQuery"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<DvrDto>>> GetInspectionDvrAttachChannel(string regionQuery, string provinceQuery, string stationQuery);
        /// <summary>
        /// Lấy danh sách station của admin
        /// </summary>
        /// <param name="regionQuery"></param>
        /// <param name="provinceQuery"></param>
        /// <param name="stationQuery"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<StaticAdminStationDataModel>>> GetAdminStations(string regionQuery, string provinceQuery, string stationQuery);
        public Task<BaseResponse<List<TruckCameraDto>>> GetInspectionTruckCameras(string regionQuery, string provinceQuery, string stationQuery, string plateQuery, string status);
        public Task<BaseResponse<List<TruckCameraDto>>> GetTruckCameras(int limit, int offset, string stationQueryString, string plateQueryString);
        public Task<BaseResponse<StaticStationDataModel>> GetInspectionStations();

        /// <summary>
        /// Xác nhận gán thẻ và duyệt cho camera
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="tagged"></param>
        /// <param name="passed"></param>
        /// <returns></returns>
        public Task<BaseResponse<object>> AdminCheck(string channelId, string tagged, string passed);
        /// <summary>
        /// Lấy video hộp xanh
        /// </summary>
        /// <param name="packageOrder"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<GreenBoxStationModel>>> GetVideosByGreenBox(string packageOrder);

        /// <summary>
        /// Thực hiện khóa/mở khóa đầu thu
        /// </summary>
        /// <param name="dvrId"></param>
        /// <param name="isLock"></param>
        /// <returns></returns>
        public Task<BaseResponse<object>> ChangeDvrLockStatus(string dvrId, bool isLock);

        /// <summary>
        /// Thực hiện khóa/mở khóa cam xe tải
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isLock"></param>
        /// <returns></returns>
        public Task<BaseResponse<object>> ChangeTruckLockStatus(string id, bool isLock);

        /// <summary>
        /// Lấy thông tin version hiện tại của app
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<AppVersionDto>> CheckAppVersion();
        public Task<BaseResponse<StreamaxUrlDto>> GetStreamaxLink(string plate, int setupPosition);
        public Task<BaseResponse<List<StreamaxUrlDto>>> GetStreamaxPlaybackLink(string plate, int setupPosition, DateTime startTime, DateTime endTime);
        public Task<BaseResponse<string>> ClosureStreamax(string sessionId);
        public Task<BaseResponse<CreateDownloadTaskDto>> TruckCreateDownloadTask(string licensePlate, int setupPosition, string startTime, string endTime);
        public Task<BaseResponse<List<DownloadTaskStatusDto>>> TruckQueryDownloadTaskStatus(int taskId);
        public Task<BaseResponse<List<DownloadQueryFileDto>>> TruckQueryDownloadFileList(int taskId);
        public byte[] TruckQueryDownloadFileToLocal(string name, string dir);
        public Task<BaseResponse<string>> TruckDeleteTask(int taskId);
        public Task<BaseResponse<DvrLockingByTimeCheckDto>> DvrLockingByTimeCheck(List<string> dvrIds);
        public Task<BaseResponse<DvrLockingCheckDto>> MobileDvrLockingCheck(List<string> dvrIds);
        public Task<BaseResponse<DvrLockingCheckDto>> MobileTruckLockingCheck(List<string> dvrIds);

        public Task<BaseResponse<List<UserLayout>>> GetListBookmark();
        public Task<BaseResponse<UserLayout>> AddBookmark(UserLayout layout);
        public Task<BaseResponse<UserLayout>> EditBookmark(UserLayout layout);
        public Task<BaseResponse<int>> DeleteBookmark(UserLayout layout);

        /// <summary>
        /// Lấy Tags trong kho
        /// </summary>
        /// <param name="stationId"></param>
        /// <returns></returns>
        public Task<BaseResponse<List<StationAreaTagDto>>> GetStationAreaTags(string stationId);
        /// <summary>
        /// Update Tag
        /// </summary>
        /// <param name="stationId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public Task<BaseResponse<StationAreaTagDto>> UpdateStationAreaTags(string tagId, string name);
        /// <summary>
        /// Thêm Tag
        /// </summary>
        /// <param name="stationId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public Task<BaseResponse<StationAreaTagDto>> AddStationAreaTag(string stationId, string name);
        /// <summary>
        /// Gán tags cho mắt cam
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="tags"></param>
        /// <returns></returns>
        public Task<BaseResponse<StationAreaTagDto>> AddStationAreaTagToChannel(string channelId, List<string> tags);
        public Task<BaseResponse<StationAreaTagDto>> RemoveStationAreaTag(string tagId);
        public Task<BaseResponse<List<StationAreaTagChannelDto>>> GetStationAreaTagsInStation(string stationId);
        public Task<BaseResponse<DvrDto>> UpdateDvrPublicIp(string dvrId, string publicIp);

    }
}
