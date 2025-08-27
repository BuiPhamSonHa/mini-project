using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.Utils
{
    public static class Constants
    {
        public static string BARRIER_TOKEN = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJHQkFSUklFUiIsInJvbGVzIjpbIlJPTEVfVVNFUiJdLCJpc3MiOiIvYXBpL2xvZ2luIn0.2OviYd6fMRnCOnyHru3-pv_v86JlTGvwyu_leVywGD8";
        public static string BARRIER_BASE_URL = "https://iot.ghtk.vn/barrier";
        public static string DEFAULT_TAB_PAGE = "Trang chủ";
        public static string LIVESTREAM_TAB_PAGE = "Trực tiếp";
        public static string PLAYBACK_TAB_PAGE = "Xem lại";
        public static string ACCOUNT_TAB_PAGE = "Tài khoản";
        public static string ORDER_TAB_PAGE = "Đơn hàng";
        public static string ORDER_BAG_TAB_PAGE = "Bao hàng";
        public static string FIVES_TAB_PAGE = "5S - Nội quy";
        public static string HC_TAB_PAGE = "5S - Kỷ luật";
        public static string New_TRUCK_LIVE_TAB_PAGE = "Xe tải - Trực tiếp V2";
        public static string GREEN_BOX_TAB_PAGE = "Hộp xanh";
        public static string TRUCK_MONITORING_TAB_PAGE = "Xe tải - Giám sát";
        public static string TRUCK_LIVESTREAM_TAB_PAGE = "Xe tải - Trực tiếp";
        public static string TRUCK_PLAYBACK_TAB_PAGE = "Xe tải - Xem lại";

        public static class View_Mode
        {
            public static string LIVE = "LIVE";
            public static string PLAYBACK = "PLAYBACK";
        }
        public static class LiveStatus
        {
            public static string LIVE = "#069255";
            public static string STAND_BY = "#b5b5c3";
        }
        public static class ChannelType
        {
            public static int OVERVIEW = 1;
            public static int ACCOUNTING = 2;

        }
        public static class PlayBackContextMenuAction
        {
            public const string GO_FULL_SCREEN = "GO_FULL_SCREEN";
            public const string EXIT_FULL_SCREEN = "EXIT_FULL_SCREEN";
            public const string CLOSE_VIDEO = "CLOSE_VIDEO";
            public const string CLOSE_ALL_VIDEO = "CLOSE_ALL_VIDEO";
            public const string CAPTURE = "CAPTURE";
            public const string ADD_OVERVIEW = "ADD_OVERVIEW";
            public const string REMOVE_OVERVIEW = "REMOVE_OVERVIEW";

        }
        public static class LiveContextMenuAction
        {
            public const string GO_FULL_SCREEN = "GO_FULL_SCREEN";
            public const string EXIT_FULL_SCREEN = "EXIT_FULL_SCREEN";
            public const string CLOSE_VIDEO = "CLOSE_VIDEO";
            public const string CLOSE_ALL_VIDEO = "CLOSE_ALL_VIDEO";
            public const string CAPTURE = "CAPTURE";
            public const string HIGH_QUANTITY = "HIGH_QUANTITY";
            public const string LOW_QUANTITY = "LOW_QUANTITY";
            public const string ADD_OVERVIEW = "ADD_OVERVIEW";
            public const string REMOVE_OVERVIEW = "REMOVE_OVERVIEW";

        }
        public static class MenuItemAction
        {
            public static string CHANGE_TITLE = "CHANGE_TITLE";
            public static string ATTACH_TAG = "ATTACH_TAG";
            public static string ADD_OVERVIEW = "ADD_OVERVIEW";
            public static string REMOVE_OVERVIEW = "REMOVE_OVERVIEW";
            public static string ADD_ACCOUNTING = "ADD_ACCOUNTING";
            public static string REMOVE_ACCOUNTING = "REMOVE_ACCOUNTING";

        }
        public static class LiveBoxStatus
        {
            public static string FREE = "FREE";
            public static string PENDING = "PENDING";
            public static string STREAMABLE = "STREAMABLE";
            public static string ERROR = "ERROR";

        }
        public static class RegionType
        {
            public static string MIEN_BAC = "10";
            public static string MIEN_TRUNG = "20";
            public static string MIEN_NAM = "30";

        }

        public static class LogActionType
        {
            public static string LiveStream_Play = "liveStreamPlay";
            public static string Playback = "playBack";
            public static string Download_Video_Playback = "downloadVideoPlayBack";
            public static string Capture_Photo = "capturePhoto";
            public static string AppLogin = "appLogin";

        }
        public static class BufferType
        {
            public static int BUF_VIDEO_SRC = 1;
            public static int BUF_AUDIO_SRC = 2;
            public static int BUF_VIDEO_RENDER = 3;
            public static int BUF_AUDIO_RENDER = 4;
            public static int BUF_VIDEO_ALL = 5;

        }
        public enum DeviceType
        {
            CAMERA_TRUCK,
            CAMERA_STATION,
            GPS,
            SCALE,
            TRIPOD,
            BARIE,
            CROSSBELT,
            LEGO,
            MOBILE,
            PRINTER,
            SCANNER,
            NETWORK_EQUIPMENT,
            TABLET,
            CAR,
            MOTOBIKE
        }
        public static Dictionary<string, string> DEVICE_TYPES = new Dictionary<string, string>
        {
            { "CAMERA_TRUCK", "CAMERA_TRUCK" }
        };
        public enum CameraStatus
        {
            ONLINE,
            OFFLINE
        }
        public enum UpdateAction
        {
            UPDATE_STATUS,
            NOTE,
            UPDATE_PRIORITY_LEVEL,
            UPDATE_ERR
        }
    }
}
