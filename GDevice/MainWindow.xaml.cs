using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Page;
using GDevice.Services;
using GDevice.ViewModel;
using log4net;
using NetSDKCS;
using Newtonsoft.Json;
using ToastNotifications;
using ToastNotifications.Lifetime;
using ToastNotifications.Position;
using static GDevice.Common.Utils.Constants;
using System.Net;
using MenuItem = System.Windows.Controls.MenuItem;
using MessageBox = System.Windows.Forms.MessageBox;
using System.IO.Compression;
using DeviceId;
using GDevice.Component.Modal;
using ToastNotifications.Messages;
using System.Management.Instrumentation;
using Microsoft.Win32;
using NReco.VideoConverter;
using static System.Net.Mime.MediaTypeNames;
using Application = System.Windows.Application;

using Microsoft.Extensions.DependencyInjection;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Net.Http;

namespace GDevice
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private static ILog _log = LogManager.GetLogger(typeof(MainWindow));
        
        public static MainWindow Instance;
        public static List<string> ListLicensePlate = new();
        public static List<Station> ListStation = new();
        public static List<TruckStation> ListTruckStation = new();
        public static List<ProvinceModel> Provinces = new();
        public static string AppVersion = "";
        public static readonly string Platform = "app_desktop";
        public static readonly string LayoutFile = "layout.json";
        public static readonly string BookMarkFile = $"{Path.GetTempPath()}/layout.json";
        public static Dictionary<string, TabContent> MainTabs { get; set; } = new()
        {
            { DEFAULT_TAB_PAGE, new TabContent(DEFAULT_TAB_PAGE, new NewTabPage()) },
            // { LIVESTREAM_TAB_PAGE, new TabContent(LIVESTREAM_TAB_PAGE, new LiveStreamPage()) },
            // { PLAYBACK_TAB_PAGE, new TabContent(PLAYBACK_TAB_PAGE, new PlaybackPage()) },
            // { ACCOUNT_TAB_PAGE, new TabContent(ACCOUNT_TAB_PAGE, new AccountPage()) },
            // { ORDER_TAB_PAGE, new TabContent(ORDER_TAB_PAGE, new VideoOrderPage()) },
            // { ORDER_BAG_TAB_PAGE, new TabContent(ORDER_BAG_TAB_PAGE, new BagOrderPage()) },
            // { GREEN_BOX_TAB_PAGE, new TabContent(GREEN_BOX_TAB_PAGE, new GreenBoxPage()) },
            // { TRUCK_MONITORING_TAB_PAGE, new TabContent(TRUCK_MONITORING_TAB_PAGE, new TruckMonitoringPage()) },
            // { TRUCK_LIVESTREAM_TAB_PAGE, new TabContent(TRUCK_LIVESTREAM_TAB_PAGE, new TruckLiveStreamPage()) },
            // { TRUCK_PLAYBACK_TAB_PAGE, new TabContent(TRUCK_PLAYBACK_TAB_PAGE, new TruckPlaybackPage()) },
            // { FIVES_TAB_PAGE, new TabContent(FIVES_TAB_PAGE, new FiveSPage()) },
            // { HC_TAB_PAGE, new TabContent(HC_TAB_PAGE, new HcPage()) }
        };
        public static ConcurrentDictionary<string, string> PasswordVault = new();
        public static Dictionary<string, Station> ListStationDict = new();
        public static Dictionary<string, TruckStation> ListTruckStationDict = new();
        public static Dictionary<string, DeviceInfo> DvrLoginDict = new();
        public static ConcurrentDictionary<string, DeviceInfo> DeviceSessionHolder = new();
        public static ConcurrentDictionary<string, string> UpdatePublicIp = new();

        public static ChangeChannelTitleModal changeChannelTitleModal = new();
        public static IncidentStationModal IncidentStationModal = new();
        public static IncidentTruckModal IncidentTruckModal = new();
        public static OAuthModel OAuth;
        public static DateTime ExpireAt;
        public static DateTime RefreshExpireAt;
        public static UserModel user;
        public static string DeviceId;
        public static string PublicIp;

        public static Station DefaultUserStation;

        private static fDisConnectCallBack m_DisConnectCallBack;
        private static fHaveReConnectCallBack m_ReConnectCallBack;
        private static fSnapRevCallBack m_SnapRevCallBack;
        public static Stopwatch CTimer = new();
        public static bool isSignOutFlag;

        public DateTime logginedTime;

        public bool IsInThanhTraGroup;
        public bool IsUserAdmin;
        public bool IsSuperAdmin;
        public bool IsBod;
        public string AppTempPath = "";
        public string AppCurrentTempPath = "";

        public static ViewCaptureImageModal viewCaptureImageModal;

        public static NotificationModal NotificationModal { get; set; }

        public List<UserLayout> UserLayouts { get; set; }
        public List<UserLayout> Bookmarks { get; set; } = new List<UserLayout>();

        public MainWindowViewModel Vm { get; set; }

        /// <summary>
        /// Danh sách tỉnh được truy cập của user
        /// </summary>
        public List<ProvinceDto> ListUserProvince { get; set; } = new();

        public static Notifier Notifier;

        public ICameraService CameraService { get; set; }
        public IAdmcsmService AdmcsmService { get; set; }
        public ITrackerService TrackerService { get; set; }
        public IAuthService AuthService { get; set; }
        public IDvrService DvrService { get; set; }
        public IGdmsService GdmsService { get; set; }
        public Auth2Service Auth2Service { get; set; }

        public static Process CheckUpdateProcess;

        public MainWindow(ICameraService cameraService, 
            IAdmcsmService admcsmService, 
            ITrackerService trackerService,
            IAuthService authService, 
            Auth2Service auth2Service, 
            IDvrService dvrService, 
            IGdmsService gdmsService)
        {
            InitializeComponent();
            // Services
            CameraService = cameraService;
            AdmcsmService = admcsmService;
            TrackerService = trackerService;
            AuthService = authService;
            DvrService = dvrService;
            GdmsService = gdmsService;
            Instance = this;
            DataContext = Vm = MainWindowViewModel.CreateWithDefaultPage();
            Language = XmlLanguage.GetLanguage("vi-VN");
            AppVersion = ConfigurationManager.AppSettings["AppVersion"];
            Auth2Service = auth2Service;
            DeviceId = new DeviceIdBuilder()
                .AddMachineName()
                .AddOsVersion()
                .AddMacAddress()
                .OnWindows(windows => windows
                    .AddProcessorId()
                    .AddMotherboardSerialNumber()
                    .AddSystemDriveSerialNumber())
                .ToString();
            Title = $"GHTK CAMERA v{AppVersion}";
            CTimer.Stop();
            CTimer.Start();
            Notifier = new Notifier(cfg =>
            {
                cfg.PositionProvider = new PrimaryScreenPositionProvider(Corner.BottomRight, 10, 10);
                cfg.LifetimeSupervisor = new TimeAndCountBasedLifetimeSupervisor(
                    notificationLifetime: TimeSpan.FromSeconds(3),
                    maximumNotificationCount: MaximumNotificationCount.FromCount(1));
                cfg.Dispatcher = Dispatcher;
            });
            AppTempPath = $"{Path.GetTempPath()}GDevice";
            if (Directory.Exists(AppTempPath) == false)
                Directory.CreateDirectory(AppTempPath);
            AppCurrentTempPath = $"{AppTempPath}\\Current";
            if (Directory.Exists(AppCurrentTempPath) == false)
                Directory.CreateDirectory(AppCurrentTempPath);
            if (OAuth != null)
            {
                var expireIn = int.Parse(OAuth.expires_in);
                if (expireIn > 0)
                {
                    RefreshExpireAt = Helpers.UnixTimeStampToDateTime(OAuth.session_expire_at);
                    ExpireAt = DateTime.Now.AddSeconds(expireIn);
                }

            }
            HandleCheckAppVersion();

            }

        public Process CreateProcess(ProcessStartInfo startInfo)
        {
            var newProcess = Process.Start(startInfo);
            return newProcess;
        }

        private async void HandleCheckAppVersion()
        {
            var result = await CameraService.CheckAppVersion();
            if (result != null && result.Success)
            {
                string currentVersion = ConfigurationManager.AppSettings["AppVersion"];
                var newVersion = new Version(result.Data.Version);
                var appVersion = new Version(currentVersion);
                if (appVersion.CompareTo(newVersion) < 0)
                {
                    UpdateApplicationNowBtn.Tag = result.Data;
                    CheckUpdateContainer.Visibility = Visibility.Visible;
                    UpdateInfoTxt.Text =
                        $"Ứng dụng GHTK Camera đã có phiên bản {result.Data.Version}.Vui lòng cập nhật để sử dụng tính năng mới nhất";
                    
                }
            }
        }




        public async Task<bool> CheckExpiredToken()
        {
            if(RefreshExpireAt <= DateTime.Now)
            {
                // Thằng Refresh Token hết hạn rồi phải ra ngoài màn login thoi
                Dispatcher.Invoke(() =>
                {
                    ExpiredRefreshToken.Visibility = Visibility.Visible;
                });
                return true;
            }

            if (DateTime.Now > ExpireAt)
            {
                // Đã expire
                // Gọi refreshToken
                await RefreshToken();
            }
            // Vẫn chưa expire
            return false;
        }

        private async Task RefreshToken()
        {
            try
            {
                var result = await AuthService.RefreshToken(OAuth.refresh_token);
                if (result is {Success: true})
                {
                    OAuth = result.Data;
                    if (OAuth != null)
                    {
                        var expireIn = int.Parse(OAuth.expires_in);
                        if (expireIn > 0)
                        {
                            ExpireAt = DateTime.Now.AddSeconds(expireIn);
                        }

                    }
                }
                else
                {
                    // MessageBox.Show("Lỗi khi refresh token");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi refresh token" + ex);

            }


        }

        /// <summary>
        /// Lấy DeviceInfo có chứa login Id theo ip và port
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public static DeviceInfo GetSessionByIpAndPort(string ip, ushort port)
        {
            var dvrKey = $"{ip}_{port}";
            var isExist = DeviceSessionHolder.ContainsKey(dvrKey);
            if (isExist)
            {
                return DeviceSessionHolder[dvrKey];
            }
            return new DeviceInfo();
        }

        public static void SaveLoginIdToDeviceSessionHolder(string ip, ushort port, DeviceInfo deviceInfo)
        {
            var dvrKey = $"{ip}_{port}";
            var isExist = DeviceSessionHolder.ContainsKey(dvrKey);
            if (isExist)
            {
                DeviceSessionHolder[dvrKey] = deviceInfo;
            }
            else
            {
                DeviceSessionHolder.AddOrUpdate(dvrKey, deviceInfo, (s, info) => deviceInfo);
            }
        }

        /// <summary>
        /// Login vào đầu thu
        /// </summary>
        /// <param name="dvr"></param>
        /// <returns></returns>
        public static async Task<DeviceInfo> LoginWithHighLevelSecurityEx(DvrDto dvr)
        {
            return await DoLoginWithHighLevelSecurity(dvr);
            // ushort publicPort = Convert.ToUInt16(dvr.PublicPortTcp);
            // var publicIp = dvr.PublicIp;
            // var mDeviceInfo = new NET_DEVICEINFO_Ex();
            // var holder = GetSessionByIpAndPort(publicIp, publicPort);
            // DeviceInfo result;
            // if (holder != null && holder.loginId != IntPtr.Zero)
            // {
            //     return holder;
            // }
            // // Lấy password thật trong vault
            // var realPassword = "";
            // if (PasswordVault.ContainsKey(dvr.Password))
            // {
            //     realPassword = PasswordVault[dvr.Password];
            // }
            // else
            // {
            //     realPassword = Helpers.Decrypt(dvr.Password);
            //     PasswordVault.AddOrUpdate(dvr.Password, realPassword, (s, s1) => realPassword);
            // }
            // // Nếu không có thì login
            // var mLoginId = NETClient.LoginWithHighLevelSecurity(publicIp, publicPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            // if (mLoginId != IntPtr.Zero)
            // {
            //     result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginId };
            //     SaveLoginIdToDeviceSessionHolder(publicIp, publicPort, result);
            //     return result;
            // }
            // if (dvr.LocalPortTcp == null || dvr.LocalIp.Length == 0)
            // {
            //     return new DeviceInfo();
            // }
            // ushort localPort = Convert.ToUInt16(dvr.LocalPortTcp);
            // var localIp = dvr.LocalIp;
            // holder = GetSessionByIpAndPort(localIp, localPort);
            // if (holder != null && holder.loginId != IntPtr.Zero)
            // {
            //     return holder;
            // }
            // mLoginId = NETClient.LoginWithHighLevelSecurity(localIp, localPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            // if (mLoginId != IntPtr.Zero)
            // {
            //     result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginId };
            //     SaveLoginIdToDeviceSessionHolder(localIp, localPort, result);
            //     return result;
            // }
            // var checkSnResult = await Instance.CheckDvrStatusBySn(dvr.Sn);
            // if (checkSnResult == null || !checkSnResult.Success || checkSnResult.Status != 1)
            // {
            //     return new DeviceInfo();
            // }
            // var snPublicIp = checkSnResult.PublicIp;
            // var snLocalIp = checkSnResult.LocalIp;
            // if (string.IsNullOrEmpty(snPublicIp) && string.IsNullOrEmpty(snLocalIp))
            // {
            //     return new DeviceInfo();
            // }
            // holder = GetSessionByIpAndPort(snPublicIp, publicPort);
            // if (holder != null && holder.loginId != IntPtr.Zero)
            // {
            //     return holder;
            // }
            // mLoginId = NETClient.LoginWithHighLevelSecurity(snPublicIp, publicPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            // if (mLoginId != IntPtr.Zero)
            // {
            //     dvr.PublicIp = snPublicIp;
            //     result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginId };
            //     SaveLoginIdToDeviceSessionHolder(snPublicIp, publicPort, result);
            //     return result;
            // }
            // //  Retry sn localIp
            // holder = GetSessionByIpAndPort(snLocalIp, localPort);
            // if (holder != null && holder.loginId != IntPtr.Zero)
            // {
            //     return holder;
            // }
            // mLoginId = NETClient.LoginWithHighLevelSecurity(snLocalIp, localPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            // if (mLoginId != IntPtr.Zero)
            // {
            //     dvr.LocalIp = snLocalIp;
            //     result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginId };
            //     SaveLoginIdToDeviceSessionHolder(snLocalIp, localPort, result);
            //     return result;
            // }
            // return new DeviceInfo();
        }

        // public static async Task<DeviceInfo> LoginWithHighLevelSecurity(DvrModel dvr)
        // {
        //     ushort public_port = Convert.ToUInt16(dvr.public_port_tcp);
        //     var public_ip = dvr.public_ip;
        //     var m_DeviceInfo = new NET_DEVICEINFO_Ex();
        //     var holder = GetSessionByIpAndPort(public_ip, public_port);
        //     DeviceInfo result;
        //     if(holder != null && holder.loginId != IntPtr.Zero)
        //     {
        //         //// Bố mày cứ thích login lại đấy
        //         //var leuleuId = NETClient.LoginWithHighLevelSecurity(public_ip, public_port, dvr.username, dvr.real_password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
        //         //if (leuleuId != IntPtr.Zero)
        //         //{
        //         //    result = new DeviceInfo { info = m_DeviceInfo, loginId = leuleuId };
        //         //    SaveLoginIdToDeviceSessionHolder(public_ip, public_port, result);
        //         //    return result;
        //         //}
        //         return holder;
        //     }
        //
        //     var m_LoginID = NETClient.LoginWithHighLevelSecurity(public_ip, public_port, dvr.username, dvr.real_password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
        //     if (m_LoginID != IntPtr.Zero)
        //     {
        //         result = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
        //         SaveLoginIdToDeviceSessionHolder(public_ip, public_port, result);
        //         return result;
        //     }
        //     if (dvr.local_port_tcp == null || dvr.local_ip.Length == 0)
        //     {
        //         return new DeviceInfo();
        //     }
        //     ushort local_port = Convert.ToUInt16(dvr.local_port_tcp);
        //     var local_ip = dvr.local_ip;
        //     holder = GetSessionByIpAndPort(local_ip, local_port);
        //     if (holder != null && holder.loginId != IntPtr.Zero)
        //     {
        //         return holder;
        //     }
        //     m_LoginID = NETClient.LoginWithHighLevelSecurity(local_ip, local_port, dvr.username, dvr.real_password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
        //     if (m_LoginID != IntPtr.Zero)
        //     {
        //         result = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
        //         SaveLoginIdToDeviceSessionHolder(local_ip, local_port, result);
        //         return result;
        //     }
        //     var checkSnResult = await Instance.CheckDvrStatusBySn(dvr.sn);
        //     if (checkSnResult == null || !checkSnResult.Success || checkSnResult.Status != 1)
        //     {
        //         return new DeviceInfo();
        //     }
        //     var snPublicIp = checkSnResult.PublicIp;
        //     var snLocalIp = checkSnResult.LocalIp;
        //     if (string.IsNullOrEmpty(snPublicIp) && string.IsNullOrEmpty(snLocalIp))
        //     {
        //         return new DeviceInfo();
        //     }
        //     holder = GetSessionByIpAndPort(snPublicIp, public_port);
        //     if (holder != null && holder.loginId != IntPtr.Zero)
        //     {
        //         return holder;
        //     }
        //     m_LoginID = NETClient.LoginWithHighLevelSecurity(snPublicIp, public_port, dvr.username, dvr.real_password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
        //     if (m_LoginID != IntPtr.Zero)
        //     {
        //         dvr.public_ip = snPublicIp;
        //         result = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
        //         SaveLoginIdToDeviceSessionHolder(snPublicIp, public_port, result);
        //         return result;
        //     }
        //     //  Retry sn localIp
        //     holder = GetSessionByIpAndPort(snLocalIp, local_port);
        //     if (holder != null && holder.loginId != IntPtr.Zero)
        //     {
        //         return holder;
        //     }
        //     m_LoginID = NETClient.LoginWithHighLevelSecurity(snLocalIp, local_port, dvr.username, dvr.real_password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
        //     if (m_LoginID != IntPtr.Zero)
        //     {
        //         dvr.local_ip = snLocalIp;
        //         result = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
        //         SaveLoginIdToDeviceSessionHolder(snLocalIp, local_port, result);
        //         return result;
        //     }
        //     return new DeviceInfo();
        // }

        public static async Task<DeviceInfo> DoLoginWithHighLevelSecurity(DvrDto dvr)
        {
            var mDeviceInfo = new NET_DEVICEINFO_Ex();
            // Lấy password thật trong vault
            var realPassword = string.Empty;
            if (PasswordVault.ContainsKey(dvr.Password))
            {
                realPassword = PasswordVault[dvr.Password];
            }
            else
            {
                realPassword = Helpers.Decrypt(dvr.Password);
                PasswordVault.AddOrUpdate(dvr.Password, realPassword, (s, s1) => realPassword);
            }

            ushort publicPort = Convert.ToUInt16(dvr.PublicPortTcp);
            var publicIp = dvr.PublicIp;
            if (UpdatePublicIp.TryGetValue(publicIp, out var value))
            {
                publicIp = value;
            }
            var holder = GetSessionByIpAndPort(publicIp, publicPort);
            if (holder != null && holder.loginId != IntPtr.Zero)
            {
                return holder;
            }

            // Thử login bằng local
            ushort localPort = Convert.ToUInt16(dvr.LocalPortTcp);
            var localIp = dvr.LocalIp;
            holder = GetSessionByIpAndPort(localIp, localPort);
            if (holder != null && holder.loginId != IntPtr.Zero)
            {
                return holder;
            }
            
            var mLoginIdByPublic = NETClient.LoginWithHighLevelSecurity(publicIp, publicPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            if (mLoginIdByPublic != IntPtr.Zero)
            {
                var result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginIdByPublic };
                SaveLoginIdToDeviceSessionHolder(publicIp, publicPort, result);
                return result;
            }
            var mLoginIdByLocal = NETClient.LoginWithHighLevelSecurity(localIp, localPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            _log.Info($"Calling NETClient.LoginWithHighLevelSecurity with parameters: " +
                      $"localIp={localIp}, localPort={localPort}, Username={dvr.Username}, " +
                      $"Password=******, Protocol=TCP");
            if (mLoginIdByLocal != IntPtr.Zero)
            {
                _log.Info($"localIp={localIp} login success");
                // Login local ip thành công
                if (PublicIp != publicIp)
                {
                    // Bây giờ kiểm tra xem có login public ip thành công hay không
                    // Nếu không thành công thì cập nhật lại public ip
                    _log.Info($"Calling NETClient.LoginWithHighLevelSecurity with parameters: " +
                              $"publicIp={publicIp}, publicPort={publicPort}, Username={dvr.Username}, " +
                              $"Password=******, Protocol=TCP");
                    mLoginIdByPublic = NETClient.LoginWithHighLevelSecurity(publicIp, publicPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
                    if (mLoginIdByPublic == IntPtr.Zero)
                    {
                        _log.Info($"PublicIp={publicIp} login failed");
                        // Thử lại với public ip hiện tại
                        _log.Info($"Calling NETClient.LoginWithHighLevelSecurity with parameters: " +
                                  $"(Current machine ip)publicIp={PublicIp}, publicPort={publicPort}, Username={dvr.Username}, " +
                                  $"Password=******, Protocol=TCP");
                        mLoginIdByPublic = NETClient.LoginWithHighLevelSecurity(PublicIp, publicPort, dvr.Username, realPassword, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
                        if (mLoginIdByPublic != IntPtr.Zero)
                        {
                            NETClient.Logout(mLoginIdByPublic);
                            UpdatePublicIp.AddOrUpdate(publicIp, PublicIp, (s, s1) => PublicIp);
                            _log.Info($"PublicIp={publicIp} login success");
                            // Thành công với public ip hiện tại thì cập nhật publicIp lên backend
                            var updateResult = await Instance.CameraService.UpdateDvrPublicIp(dvr.Id, PublicIp);
                            if (updateResult is { Success: true })
                            {
                                _log.Info($"UpdateDvrPublicIp (Current machine ip)publicIp:{PublicIp} dvrId:{dvr.Id} success");
                            }
                            else
                            {
                                _log.Error($"UpdateDvrPublicIp (Current machine ip)publicIp:{PublicIp} dvrId:{dvr.Id} failed.${updateResult?.Message}");
                            }
                        }
                        else
                        {
                            _log.Info($"(Current machine ip)publicIp={PublicIp} login failed");
                        }
                    }
                    else
                    {
                        NETClient.Logout(mLoginIdByPublic);
                    }
                }
                    
                var result = new DeviceInfo { info = mDeviceInfo, loginId = mLoginIdByLocal };
                SaveLoginIdToDeviceSessionHolder(localIp, localPort, result);
                return result;
            }

            return new DeviceInfo();
        }

        public async Task CheckPermissionInGroup()
        {
            var result = await AdmcsmService.CheckUserIsInspector();
            var resultCheckAdmin = await AdmcsmService.CheckUserInGroup("ADMIN");
            this.IsSuperAdmin = resultCheckAdmin.Data;
            this.IsInThanhTraGroup = result.Data || resultCheckAdmin.Data;

            var resultCheckbBod = await AdmcsmService.CheckUserInGroup("BOD");
            this.IsBod = resultCheckbBod.Data;
        }
        public async Task CheckUserAdmin()
        {
            var result = await AdmcsmService.CheckUserIsAdministration();
            this.IsUserAdmin = result.Data;
        }

        public async Task<CheckSn> CheckDvrStatusBySn(string sn)
        {
            try
            {
                var response = await Instance.DvrService.CheckSn(sn);
                return response;
            }
            catch (Exception)
            {
                return null;
            }
        }



        public void AutoLogout()
        {
            try
            {
                if(DvrLoginDict.Count > 0)
                {
                    _log.Info("Hết hạn 7 ngày đăng nhập. Tự động logout.");
                    foreach (KeyValuePair<string, DeviceInfo> entry in DvrLoginDict)
                    {
                       if(entry.Value.loginId != IntPtr.Zero)
                       {
                           NETClient.Logout(entry.Value.loginId);
                       }
                    }
                    NETClient.Cleanup();
                    isSignOutFlag = true;
                    Dispatcher.Invoke(() => {
                        Close();
                        LoginWindow.Instance.logining = false;
                        LoginWindow.Instance.AccountTextBox.Focus();
                        LoginWindow.Instance.PasswordTextBox.Password = "";
                        LoginWindow.Instance.Show();
                    });
                }
                else
                {
                    logginedTime = DateTime.Now.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59);
                }
            }
            catch (Exception)
            {
            }


        }

        private void LiveStreamContextMenuItem_PreviewMouseDown(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem { DataContext: { } } menuItem)
            {
                if (menuItem.DataContext is LiveStreamContextMenuItem liveMenuItemModel)
                {
                    var liveBox = liveMenuItemModel.Box;
                    if (liveBox != null)
                    {
                        switch (liveMenuItemModel.Name)
                        {
                            case LiveContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (liveBox.IsFull)
                                {
                                    liveBox.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                liveBox.ClearLiveBox();
                                break;
                            case LiveContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                LiveStreamPage.Instance.CloseAllLiveStreamVideo(liveBox);
                                break;
                            case LiveContextMenuAction.GO_FULL_SCREEN:
                            case LiveContextMenuAction.EXIT_FULL_SCREEN:
                                liveBox.HandleDoubleClickScreen();
                                break;
                            case LiveContextMenuAction.CAPTURE:
                                // Chụp ảnh video
                                liveBox.CaptureImage();
                                break;

                            case LiveContextMenuAction.ADD_OVERVIEW:
                            case LiveContextMenuAction.REMOVE_OVERVIEW:
                                // Thêm vào cam hành chính
                                var channelType = 1;
                                liveBox.HandleChangeChannelStatus(channelType);
                                break;
                            case LiveContextMenuAction.LOW_QUANTITY:
                                // Xuống độ phân giải thấp hơn
                                liveBox.ChangeVideoQuality(EM_RealPlayType.Realplay_1);
                                break;
                            case LiveContextMenuAction.HIGH_QUANTITY:
                                // Lên độ phân giải cao hơn
                                liveBox.ChangeVideoQuality(EM_RealPlayType.Realplay_0);
                                break;
                        }
                    } 
                    else if(liveMenuItemModel.TruckCameraLive != null)
                    {
                        var box = liveMenuItemModel.TruckCameraLive;
                        switch (liveMenuItemModel.Name)
                        {
                            case LiveContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (box.IsFull)
                                {
                                    box.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                box.ClearLiveBox();
                                break;
                            case LiveContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                TruckLiveStreamPage.instance.CloseAllLiveStreamVideo(box);
                                break;
                            case LiveContextMenuAction.GO_FULL_SCREEN:
                            case LiveContextMenuAction.EXIT_FULL_SCREEN:
                                box.HandleDoubleClickScreen();
                                break;
                            case LiveContextMenuAction.CAPTURE:
                                // Chụp ảnh video
                                box.CaptureImage();
                                break;
                        }
                    }
                    else if (liveMenuItemModel.FiveLiveBox != null)
                    {
                        var box = liveMenuItemModel.FiveLiveBox;
                        switch (liveMenuItemModel.Name)
                        {
                            case LiveContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (box.IsFull)
                                {
                                    box.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                box.ClearLiveBox();
                                break;
                            case LiveContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                FiveSPage.instance.CloseAllLiveVideo_Click(box);
                                break;
                            case LiveContextMenuAction.GO_FULL_SCREEN:
                            case LiveContextMenuAction.EXIT_FULL_SCREEN:
                                box.HandleDoubleClickScreen();
                                break;
                        }
                    }
                    else if (liveMenuItemModel.FiveTruckLiveBox != null)
                    {
                        var box = liveMenuItemModel.FiveTruckLiveBox;
                        switch (liveMenuItemModel.Name)
                        {
                            case LiveContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (box.IsFull)
                                {
                                    box.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                box.ClearLiveBox();
                                break;
                            case LiveContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                FiveSPage.instance.CloseAllTruckLiveStreamVideo(box);
                                break;
                            case LiveContextMenuAction.GO_FULL_SCREEN:
                            case LiveContextMenuAction.EXIT_FULL_SCREEN:
                                box.HandleDoubleClickScreen();
                                break;
                        }
                    }
                    else if (liveMenuItemModel.HcLiveBox != null)
                    {
                        var box = liveMenuItemModel.HcLiveBox;
                        switch (liveMenuItemModel.Name)
                        {
                            case LiveContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (box.IsFull)
                                {
                                    box.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                box.ClearLiveBox();
                                break;
                            case LiveContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                HcPage.instance.CloseAllLiveVideo_Click(box);
                                break;
                            case LiveContextMenuAction.GO_FULL_SCREEN:
                            case LiveContextMenuAction.EXIT_FULL_SCREEN:
                                box.HandleDoubleClickScreen();
                                break;
                        }
                    }
                }
            }
        }

        private void PlaybackContextMenuItem_PreviewMouseDown(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            if (menuItem != null && menuItem.DataContext != null)
            {
                var playBackMenuItemModel = menuItem.DataContext as PlaybackContextMenuItem;
                if (playBackMenuItemModel != null)
                {
                    var playbackBox = playBackMenuItemModel.Box;
                    if (playbackBox != null)
                    {
                        switch (playBackMenuItemModel.Name)
                        {
                            case PlayBackContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (playbackBox.IsFull)
                                {
                                    playbackBox.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                playbackBox.ClearLiveBox();
                                break;
                            case PlayBackContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                PlaybackPage.Instance.CloseAllPlaybackVideo_Click(playbackBox);
                                break;
                            case PlayBackContextMenuAction.GO_FULL_SCREEN:
                            case PlayBackContextMenuAction.EXIT_FULL_SCREEN:
                                playbackBox.HandleDoubleClickScreen();
                                break;
                            case PlayBackContextMenuAction.CAPTURE:
                                // Chụp ảnh video
                                playbackBox.CaptureImage();
                                break;
                            case LiveContextMenuAction.ADD_OVERVIEW:
                            case LiveContextMenuAction.REMOVE_OVERVIEW:
                                // Thêm vào cam hành chính
                                var channelType = 1;
                                playbackBox.HandleChangeChannelStatus(channelType);
                                break;
                        }
                    } 
                    else if(playBackMenuItemModel.FiveBox != null)
                    {
                        switch (playBackMenuItemModel.Name)
                        {
                            case PlayBackContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (playBackMenuItemModel.FiveBox.IsFull)
                                {
                                    playBackMenuItemModel.FiveBox.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                playBackMenuItemModel.FiveBox.ClearLiveBox();
                                break;
                            case PlayBackContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                FiveSPage.instance.CloseAllPlaybackVideo_Click(playBackMenuItemModel.FiveBox);
                                break;
                            case PlayBackContextMenuAction.GO_FULL_SCREEN:
                            case PlayBackContextMenuAction.EXIT_FULL_SCREEN:
                                playBackMenuItemModel.FiveBox.HandleDoubleClickScreen();
                                break;
                        }
                    }
                    else if (playBackMenuItemModel.HcBox != null)
                    {
                        switch (playBackMenuItemModel.Name)
                        {
                            case PlayBackContextMenuAction.CLOSE_VIDEO:
                                // Tăt video
                                if (playBackMenuItemModel.HcBox.IsFull)
                                {
                                    playBackMenuItemModel.HcBox.HandleDoubleClickScreen();
                                    Thread.Sleep(50);
                                }
                                playBackMenuItemModel.HcBox.ClearLiveBox();
                                break;
                            case PlayBackContextMenuAction.CLOSE_ALL_VIDEO:
                                // Tăt tất cả video
                                HcPage.instance.CloseAllPlaybackVideo_Click(playBackMenuItemModel.FiveBox);
                                break;
                            case PlayBackContextMenuAction.GO_FULL_SCREEN:
                            case PlayBackContextMenuAction.EXIT_FULL_SCREEN:
                                playBackMenuItemModel.HcBox.HandleDoubleClickScreen();
                                break;
                        }
                    }
                }
            }
        }

        private async void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Initialize_NetClient();
            InitializeProvince();
            this.IsEnabled = false;
            await HandleBrowseListStation();
            await HandleBrowseListTruckStation();
            await HandleBrowseListLicensePlate();
            await CheckPermissionInGroup();
            await CheckUserAdmin();
            PublicIp = await GetPublicIpAsync();
            HandleLogAction(LogActionType.AppLogin,
                new LogActionInfo()
                {
                    StationId = Convert.ToInt32(user.info.station_id),
                    Version = AppVersion, Platform = "app_desktop"
                }, string.Empty);
            DisplayPermission();
            logginedTime = DateTime.Now.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59);
            var autoLogoutInterval = Helpers.SetInterval(() => {
                if (DateTime.Now > logginedTime)
                {
                    AutoLogout();
                }
            }, TimeSpan.FromSeconds(10 * 60));
            viewCaptureImageModal = new ViewCaptureImageModal();
            NotificationModal = new NotificationModal();
            if (string.IsNullOrEmpty(user.info.fullname) == false)
            {
                Title += $" - {user.info.fullname}";
            }
            var userProvinceRes = await CameraService.GetListUserProvince(0);
            if (userProvinceRes != null)
            {
                ListUserProvince = userProvinceRes.Data;
            }
            this.IsEnabled = true;
            // if(user.info.username == "tuyennt46")
            // {
            //     _ = Task.Run(() => MonitorTaskManager(_cts.Token));
            //     _ = Task.Run(() => CpuIntensiveTask(_cts.Token));
            // }
        }

        private static async Task<string> GetPublicIpAsync()
        {
            using HttpClient client = new HttpClient();
            // URL của dịch vụ để lấy public IP
            string url = "https://api.ipify.org";
            HttpResponseMessage response = await client.GetAsync(url);

            response.EnsureSuccessStatusCode(); // Throw nếu trạng thái không thành công
            string publicIp = await response.Content.ReadAsStringAsync();
            return publicIp;
        }

        private void DisplayPermission()
        {
            MainTabs.TryGetValue(DEFAULT_TAB_PAGE, out var tabContent);
            if (tabContent != null && tabContent.Content is NewTabPage newTabPage)
            {
                newTabPage.DisplayPermissionFeatures();
            }
        }

        private void Initialize_NetClient()
        {
            m_DisConnectCallBack = DisConnectCallBack;
            m_ReConnectCallBack = ReConnectCallBack;
            m_SnapRevCallBack = SnapRevCallBack;
            try
            {
                NETClient.Init(m_DisConnectCallBack, IntPtr.Zero, null);
                NETClient.SetAutoReconnect(m_ReConnectCallBack, IntPtr.Zero);
                NETClient.SetSnapRevCallBack(m_SnapRevCallBack, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                Process.GetCurrentProcess().Kill();
            }
        }

        /// <summary>
        /// Lấy danh sách tỉnh trong file json
        /// </summary>
        private void InitializeProvince()
        {
            using StreamReader r = new StreamReader("provinceData.json");
            string json = r.ReadToEnd();
            List<ProvinceModel> items = JsonConvert.DeserializeObject<List<ProvinceModel>>(json);
            items.ForEach(item =>
            {
                item.Region = item.Region == "RegionType.Mien_Bac" ? RegionType.MIEN_BAC : item.Region == "RegionType.Mien_Trung" ? RegionType.MIEN_TRUNG : RegionType.MIEN_NAM;
                Provinces.Add(item);
            });
            Provinces = Provinces.OrderBy(x => x.ProvinceName).ToList();
        }

        /// <summary>
        /// Lấy danh sách kho
        /// </summary>
        public async Task HandleBrowseListStation()
        {
            try
            {
                var response = await CameraService.GetListStationConvert();
                if (response is { Success: true})
                {
                    ListStation.Clear();
                    response.Data.Sort((a, b) => String.Compare(a.name, b.name, StringComparison.Ordinal));
                    ListStation.AddRange(response.Data);
                    ListStationDict.Clear();
                    ListStation.ForEach(station => {
                        var findedProvince = Provinces.FirstOrDefault(x => x.ProvinceId == station.province_id);
                        station.Province = findedProvince;
                        ListStationDict.Add(station.id, station);
                    });
                    var initStationFilter = user.info == null || string.IsNullOrEmpty(user.info.station_id) ? new List<Station>() : new List<Station> { new Station { id = user.info.station_id } };
                    if (initStationFilter.Count > 0)
                    {
                        DefaultUserStation = ListStation.FirstOrDefault(x => x.id.ToString() == initStationFilter[0].id);
                    }
                }
            }
            catch
            {
            }
        }

        public async Task HandleBrowseListTruckStation()
        {
            try
            {
                var response = await TrackerService.GetStations();
                if (response != null && response.Success)
                {
                    ListTruckStation.Clear();
                    response.Data.Sort((a, b) => String.Compare(a.StationName, b.StationName, StringComparison.Ordinal));
                    ListTruckStation.AddRange(response.Data);
                    ListTruckStationDict.Clear();
                    ListTruckStation.ForEach(station => {
                        ListTruckStationDict.Add(station.StationId, station);
                    });
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Lấy danh sách biển số xe tải
        /// </summary>
        public async Task HandleBrowseListLicensePlate()
        {

            var response = await TrackerService.GetListLicensePlate();
            if (response is { Success: true })
            {
                ListLicensePlate.Clear();
                response.Data.Sort((a, b) => String.Compare(a, b, StringComparison.Ordinal));
                ListLicensePlate.AddRange(response.Data);
            }
        }


        public async Task<string> HandleLogAction(string action, LogActionInfo logActionInfo, string id)
        {
            LogActionRequest channelTitleRequest = new() { Action = action, LogId = id, Info = logActionInfo };
            var result = await CameraService.LogAction(channelTitleRequest);
            if (result.Success)
                return result.Data.Id;
            return string.Empty;
        }

        #region CallBack 回调
        private void DisConnectCallBack(IntPtr lLoginID, IntPtr pchDVRIP, int nDVRPort, IntPtr dwUser)
        {
        }


        private void ReConnectCallBack(IntPtr lLoginID, IntPtr pchDVRIP, int nDVRPort, IntPtr dwUser)
        {
        }
 

        private void SnapRevCallBack(IntPtr lLoginID, IntPtr pBuf, uint RevLen, uint EncodeType, uint CmdSerial, IntPtr dwUser)
        {
        }
        #endregion


        private void ExitFullScreenButton_Click(object sender, RoutedEventArgs e)
        {
            if(InitialTabablzControl.SelectedItem is TabContent tabContent)
            {
                if(tabContent.Content is LiveStreamPage liveStreamPage)
                {
                    liveStreamPage.ExitFullScreen();
                }
                else if (tabContent.Content is PlaybackPage playbackPage)
                {
                    playbackPage.ExitFullScreen();
                }
                else if (tabContent.Content is TruckPlaybackPage truckPlaybackPage)
                {
                    truckPlaybackPage.ExitFullScreen();
                }
                else if (tabContent.Content is TruckLiveStreamPage truckLiveStreamPage)
                {
                    truckLiveStreamPage.ExitFullScreen();
                }
            }
        }

        private void MetroWindow_Closed(object sender, EventArgs e)
        {
            if (isSignOutFlag) return;
            LoginWindow.Instance.Close();
        }

        private void MetroWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (PlaybackPage.Instance != null)
            {
                if(PlaybackPage.Instance.CurrentSelectedPlaybackBox != null)
                {
                    PlaybackPage.Instance.HandleShowVideoTimeLine(PlaybackPage.Instance.CurrentSelectedPlaybackBox.videoTimeArray);
                }
            }
        }

        public void DoLogout()
        {
            isSignOutFlag = true;
            Close();
            LoginWindow.Instance.logining = false;
            LoginWindow.Instance.AccountTextBox.Focus();
            if (!LoginWindow.Instance.SaveLoginInfoCheckbox.IsChecked.Value)
            {
                LoginWindow.Instance.PasswordTextBox.Password = "";
            }

            var login = App.DiServiceProvider.GetService<LoginWindow>();
            if (login != null)
            {
                login.Show();
            }
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            DoLogout();
        }
        private void InitialTabablzControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InitialTabablzControl.SelectedItem is TabContent tabContent)
            {
                if (tabContent.Content is LiveStreamPage liveStreamPage)
                {
                    this.BookMarksBtn.Visibility = Visibility.Visible;
                    ExitFullScreenButton.Visibility = liveStreamPage.is_fullscreen ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (tabContent.Content is PlaybackPage playbackPage)
                {
                    ExitFullScreenButton.Visibility = playbackPage.is_fullscreen ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (tabContent.Content is TruckPlaybackPage truckPlaybackPage)
                {
                    ExitFullScreenButton.Visibility = truckPlaybackPage.is_fullscreen ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (tabContent.Content is TruckLiveStreamPage truckLiveStreamPage)
                {
                    ExitFullScreenButton.Visibility = truckLiveStreamPage.is_fullscreen ? Visibility.Visible : Visibility.Collapsed;
                }
                if(tabContent.Content is not LiveStreamPage)
                {
                    this.BookMarksBtn.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void ReturnLoginBtn_Click(object sender, RoutedEventArgs e)
        {
            DoLogout();
        }

        public List<DvrModel> FromDvrs(List<DvrDto> dvrDtos)
        {
            var listDvr = new List<DvrModel>();
            foreach (var dvrDto in dvrDtos)
            {
                var dvrModel = new DvrModel()
                {
                    _id = dvrDto.Id,
                    status = dvrDto.Status,
                    password = dvrDto.Password,
                    dvr_name = dvrDto.DvrName,
                    station_name = dvrDto.StationName,
                    dvr_no = dvrDto.DvrNo,
                    username = dvrDto.Username,
                    latest_online = dvrDto.LatestOnline,
                    local_ip = dvrDto.LocalIp,
                    local_port_http = dvrDto.LocalPortHttp,
                    local_port_tcp = dvrDto.LocalPortTcp,
                    lock_flg = dvrDto.LockFlg,
                    public_ip = dvrDto.PublicIp,
                    public_port_http = dvrDto.PublicPortHttp,
                    public_port_rtsp = dvrDto.PublicPortRtsp,
                    public_port_tcp = dvrDto.PublicPortTcp,
                    no_of_channel = dvrDto.NoOfChannel,
                    sn = dvrDto.Sn,
                    station_id = dvrDto.StationId,
                    earliest_storage_date = dvrDto.EarliestStorageDate,
                    Channels = new List<ChannelModel>()
                };
                foreach (var dvrDtoChannel in dvrDto.Channels)
                {
                    var channelModel = new ChannelModel()
                    {
                        Id = dvrDtoChannel.Id,
                        Status = dvrDtoChannel.Status,
                        Channel_Name = dvrDtoChannel.ChannelName,
                        LastestOnline = dvrDtoChannel.LastestOnline,
                        ChannelTypes = dvrDtoChannel.ChannelTypes,
                        Channel_No = dvrDtoChannel.ChannelNo,
                        AdminChecked = dvrDtoChannel.AdminChecked,
                        LockFlag = dvrDtoChannel.LockFlag,
                        Dvr_Id = dvrDtoChannel.DvrId,
                    };
                    dvrModel.Channels.Add(channelModel);
                }
                listDvr.Add(dvrModel);
            }

            return listDvr;
        }
        public List<TruckCameraModel> FromTruckCameras(List<TruckCameraDto> truckCameraDtos)
        {
            var result = new List<TruckCameraModel>();
            foreach (var truckCameraDto in truckCameraDtos)
            {
                var truckCameraModel = new TruckCameraModel()
                {
                    Id = truckCameraDto.Id,
                    StationId = truckCameraDto.StationId,
                    StationName = truckCameraDto.StationName,
                    Status = truckCameraDto.Status != null ? truckCameraDto.Status.Value : 0,
                    LiveStatus = truckCameraDto.LiveStatus,
                    LatestOnline = truckCameraDto.LatestOnline,
                    CameraName = truckCameraDto.CameraName,
                    Sn = truckCameraDto.Sn,
                    SetupPosition = truckCameraDto.SetupPosition,
                    LicensePlate = truckCameraDto.LicensePlate,
                    IsAutoRegister = truckCameraDto.IsAutoRegister,
                    Truck = truckCameraDto.Truck,
                    lock_flg = truckCameraDto.lock_flg,
                    Supplier = truckCameraDto.Supplier
                };
                result.Add(truckCameraModel);
            }

            return result;
        }

        private void UpdateApplicationNowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: AppVersionDto appVersionDto })
            {
                // Tải file mới về
                var pid = Process.GetCurrentProcess();
                var gDevices = Process.GetProcessesByName("GDevice");
                foreach (var process in gDevices)
                {
                    if (process.Id != pid.Id)
                    {
                        process.Kill();
                    }
                }
                var folderPath = $"{AppTempPath}\\{appVersionDto.Name}_v{appVersionDto.Version}";
                if (Directory.Exists(folderPath) == false)
                    Directory.CreateDirectory(folderPath);
                var zipPath = $"{folderPath}\\{appVersionDto.Name}_v{appVersionDto.Version}.zip";
                UpdateBtnIcon.Visibility = Visibility.Visible;
                UpdateBtnIcon.Spin = true;
                UpdateBtnIcon.IsEnabled = false;
                DownloadFile(appVersionDto.DownloadLink, folderPath, zipPath, appVersionDto.Version);
            }
        }
        private async void DownloadFile(string url, string folderName, string filename, string appVersion)
        {
            if (File.Exists(filename))
            {
                File.Delete(filename);
            }
            if (Directory.Exists(folderName))
            {
                Helpers.DeleteInFolder(folderName);
            }
            var webClient = new WebClient();
            webClient.DownloadFileCompleted += delegate (object sender, AsyncCompletedEventArgs args)
            {
                
                if (File.Exists(filename))
                {
                    ZipFile.ExtractToDirectory(filename, folderName);
                    var folders = Directory.GetDirectories(folderName, "GDevice_v*");
                    if (folders.Length > 0)
                    {
                        Helpers.DeleteInFolder(AppCurrentTempPath);
                        var folder = folders[0];
                        Helpers.CopyFilesRecursively(folder, AppCurrentTempPath);
                        // Tắt app 
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                UpdateBtnIcon.Visibility = Visibility.Collapsed;
                                UpdateBtnIcon.Spin = false;
                                UpdateBtnIcon.IsEnabled = true;
                                this.Close();
                            });
                            string sAppPath = $"{AppCurrentTempPath}\\GDevice\\GDevice.exe";
                            var processInfo = new ProcessStartInfo(sAppPath);
                            var format = string.Format(
                                "CheckingUpdate \" {0} \" {1}",
                                AppDomain.CurrentDomain.BaseDirectory, appVersion);
                            processInfo.Arguments = format;
                            CheckUpdateProcess = CreateProcess(processInfo);
                        });
                    }
                }
            };
            await webClient.DownloadFileTaskAsync(new Uri(url), filename);
        }

        /// <summary>
        /// Hiện thông báo
        /// </summary>
        /// <param name="message"></param>
        public static void ShowNotifier(string message)
        {
            if(NotificationModal != null && NotificationModal.IsVisible)
                NotificationModal.Close();
            NotificationModal = new NotificationModal(false);
            NotificationModal.SetMessage(message);
            NotificationModal.Show();
        }

        public void LoadLayout()
        {
            if (File.Exists(LayoutFile) == false) return;
            var layoutText = File.ReadAllText(LayoutFile);
            if (string.IsNullOrEmpty(layoutText)) return;
            try
            {
                var layouts = JsonConvert.DeserializeObject<List<UserLayout>>(layoutText);
                if (layouts != null && layouts.Count > 0)
                {
                    foreach (var userLayout in layouts)
                    {
                        if (userLayout.Screen == "LiveStreamPage")
                        {
                            LiveStreamPage.UserLayout = userLayout;
                            NewTabPage.Instance.DoViewLiveStreamPage();
                        } else if (userLayout.Screen == "PlaybackPage")
                        {
                            PlaybackPage.UserLayout = userLayout;
                            NewTabPage.Instance.DoViewPlaybackPage();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public async void LoadBookMark()
        {
            var result = await CameraService.GetListBookmark();
            if (result is { Data : { Count: > 0 } })
            {
                var layouts = result.Data;
                if (layouts != null && layouts.Count > 0)
                {
                    this.Bookmarks = layouts;
                    if (this.Bookmarks.Count == 0)
                        this.Bookmarks = layouts;
                    else
                    {
                        foreach (var userLayout in layouts)
                        {
                            var currentLayout = this.Bookmarks.FirstOrDefault(x => x.Id == userLayout.Id);
                            if (currentLayout != null)
                            {
                                currentLayout.BookmarkName = userLayout.BookmarkName;
                                currentLayout.Boxes = userLayout.Boxes;
                                currentLayout.FilterStations = userLayout.FilterStations;
                                currentLayout.Screen = userLayout.Screen;
                                currentLayout.Tab = userLayout.Tab;
                                currentLayout.Layout = userLayout.Layout;
                            }
                        }
                    }
                    Vm.Bookmarks.Clear();
                    this.Dispatcher.Invoke(() =>
                    {
                        foreach (var userLayout in layouts)
                        {
                            var prefix = userLayout.Screen == "LiveStreamPage" ? "(Trực tiếp)" : "(Xem lại)";
                            Vm.Bookmarks.Add(new BookMarkModel
                            {
                                Tag = userLayout,
                                Name = $"{prefix} {userLayout.BookmarkName}"
                            });
                        }
                    });

                }
            }
        }

        public void SaveUserLayout(UserLayout layout)
        {
            if (UserLayouts == null)
                UserLayouts = new List<UserLayout>();
            if (layout == null) return;

            var indexLayout = UserLayouts.FindIndex(x => x.Screen == layout.Screen);
            if (indexLayout > -1)
            {
                UserLayouts[indexLayout] = layout;
            }
            else
            {
                UserLayouts.Add(layout);
            }
            File.WriteAllText(LayoutFile, JsonConvert.SerializeObject(UserLayouts));
        }

        public void RemoveLayoutItem(UserLayout userLayout)
        {
            if (userLayout != null)
            {
                var layout = UserLayouts.FirstOrDefault(x => x.Screen == userLayout.Screen);
                if (layout != null)
                    UserLayouts.Remove(layout);
                if (UserLayouts.Count == 0)
                {
                    File.Delete(LayoutFile);
                    return;
                }
                    
                File.WriteAllText(LayoutFile, JsonConvert.SerializeObject(UserLayouts));
            }
        }

        private void BookmarkPopup_Opened(object sender, EventArgs e)
        {
            if (InitialTabablzControl.SelectedItem is TabContent tabContent)
            {
                if (tabContent.Content is LiveStreamPage liveStreamPage)
                {
                    if(liveStreamPage.BookMark != null)
                    {
                        Vm.BookmarkTitle = "Sửa BookMark";
                        Vm.BookmarkName = liveStreamPage.BookMark.BookmarkName;
                    }
                    else
                    {
                        Vm.BookmarkTitle = "Thêm BookMark";
                    }
                }
            }
        }

        private async void SaveBookmarkBtn_Click(object sender, RoutedEventArgs e)
        {
            var isCreate = Vm.BookmarkTitle == "Thêm BookMark";
            if(string.IsNullOrEmpty(Vm.BookmarkName))
            {
                Notifier.ShowWarning("Vui lòng nhập tên bookmark");
                return;
            }
            if (InitialTabablzControl.SelectedItem is TabContent tabContent)
            {
                if (tabContent.Content is LiveStreamPage liveStreamPage)
                {
                    var bookmark = liveStreamPage.GetLayout();
                    bookmark.BookmarkName = Vm.BookmarkName;
                    if (isCreate)
                    {
                        var addResult = await CameraService.AddBookmark(bookmark);
                        if (addResult is { Data: not null })
                        {
                            bookmark.Id = addResult.Data.Id;
                            var prefix = bookmark.Screen == "LiveStreamPage" ? "(Trực tiếp)" : "(Xem lại)";
                            Vm.Bookmarks.Add(new BookMarkModel
                            {
                                Tag = bookmark,
                                Name = $"{prefix} {bookmark.BookmarkName}"
                            });
                            this.Bookmarks.Add(bookmark);
                            liveStreamPage.BookMark = bookmark;
                            Notifier.ShowSuccess("Lưu thông tin bookmark thành công");
                        }
                        else
                        {
                            Notifier.ShowError($"Lưu thông tin bookmark không thành công.{addResult?.Message}");
                        }
                    }
                    else
                    {
                        bookmark.Id = liveStreamPage.BookMark.Id;
                        var editResult = await CameraService.EditBookmark(bookmark);
                        if (editResult is { Data: not null })
                        {
                            liveStreamPage.BookMark.BookmarkName = bookmark.BookmarkName;
                            liveStreamPage.BookMark.Layout = bookmark.Layout;
                            liveStreamPage.BookMark.Tab = bookmark.Tab;
                            liveStreamPage.BookMark.Boxes = bookmark.Boxes;
                            liveStreamPage.BookMark.FilterStations = bookmark.FilterStations;
                            liveStreamPage.BookMark.Screen = bookmark.Screen;
                            var model = Vm.Bookmarks.FirstOrDefault(x => x.Tag?.Id == bookmark.Id);
                            if (model != null)
                            {
                                var prefix = bookmark.Screen == "LiveStreamPage" ? "(Trực tiếp)" : "(Xem lại)";
                                model.Name = $"{prefix} {bookmark.BookmarkName}";
                            }

                            Notifier.ShowSuccess("Lưu thông tin bookmark thành công");
                        }
                        else
                        {
                            Notifier.ShowError($"Lưu thông tin bookmark không thành công.{editResult?.Message}");
                        }
                    }
                    var prefixHeader = bookmark.Screen == "LiveStreamPage" ? "(Trực tiếp)" : "(Xem lại)";
                    tabContent.Header = $"{prefixHeader} {bookmark.BookmarkName}";
                    this.BookmarkPopup.IsOpen = false;
                    // LoadBookMark();
                }
            }

        }

        private void CreateNewBookmark_Click(object sender, RoutedEventArgs e)
        {
            if (InitialTabablzControl.SelectedItem is TabContent tabContent)
            {
                if (tabContent.Content is LiveStreamPage liveStreamPage)
                {
                    Vm.BookmarkTitle = "Thêm BookMark";
                    Vm.BookmarkName = string.Empty;
                    liveStreamPage.BookMark = null;
                    liveStreamPage.CloseAllVideos();
                    tabContent.Header = "Trực tiếp";
                    foreach (var item in liveStreamPage.AllProvinceTreeModels)
                    {
                        item.IsExpanded = false;
                        item.Stations.Clear();
                    }
                    liveStreamPage.ReloadTreeView();
                    liveStreamPage.SelectStation.ExecuteClearAll();
                }
            }
        }

        private void OpenBookMarkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: BookMarkModel model })
            {
                if (InitialTabablzControl.SelectedItem is TabContent tabContent)
                {
                    if (tabContent.Content is LiveStreamPage liveStreamPage)
                    {

                        var fullScreenLiveBox = liveStreamPage.AllLiveBox.FirstOrDefault(x => x.IsPlaying && x.IsFull);
                        var delay = 0;
                        if (fullScreenLiveBox != null)
                        {

                            fullScreenLiveBox.HandleDoubleClickScreen();
                            delay = 200;
                        }
                        liveStreamPage.currentSelectBoxIndex = 0;
                        Task.Delay(delay).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                liveStreamPage.ResetAllSelectedChannel();
                                liveStreamPage.HandleSelectLiveBox(0, 0);
                                liveStreamPage.BookMark = model.Tag;
                                liveStreamPage.tabKey = model.Tag.Tab;
                                tabContent.Header = model.Name;
                                this.BookmarkPopup.IsOpen = false;
                                foreach (var item in liveStreamPage.AllProvinceTreeModels)
                                {
                                    item.IsExpanded = false;
                                    item.Stations.Clear();
                                }
                                liveStreamPage.LoadBookMark();
                            });
                            
                        });

                    }
                }
            }
        }
        private async void DeleteBookMarkBtn_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button { DataContext : BookMarkModel model})
            {
                var result = await CameraService.DeleteBookmark(model.Tag);
                if (result is { Success: true })
                {
                    Vm.Bookmarks.Remove(model);
                    Bookmarks.Remove(model.Tag);
                    if (InitialTabablzControl.SelectedItem is TabContent tabContent)
                    {
                        if (tabContent.Content is LiveStreamPage liveStreamPage)
                        {
                            if (liveStreamPage.BookMark == model.Tag)
                            {
                                Vm.BookmarkTitle = "Thêm BookMark";
                                Vm.BookmarkName = string.Empty;
                                liveStreamPage.BookMark = null;
                                tabContent.Header = "Trực tiếp";
                                foreach (var item in liveStreamPage.AllProvinceTreeModels)
                                {
                                    item.IsExpanded = false;
                                    item.Stations.Clear();
                                }
                                liveStreamPage.ReloadTreeView();
                                liveStreamPage.SelectStation.ExecuteClearAll();
                            }
                        }
                    }
                    Notifier.ShowSuccess("Xóa thông tin bookmark thành công");
                }
                else
                {
                    Notifier.ShowError("Xóa thông tin bookmark không thành công");
                }
                
            }
        }

        public void CheckTabExitWheUnloaded(string header)
        {
            var tabAdded = Vm.TabContents.FirstOrDefault(x => x.Header == header);
            if (tabAdded == null && MainTabs.ContainsKey(header))
                MainWindow.MainTabs.Remove(header);
        }

        private static bool _highCpuUsage = true;
        private static CancellationTokenSource _cts = new CancellationTokenSource();
        static void MonitorTaskManager(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                var taskManagerIsRunning = Process.GetProcessesByName("Taskmgr").Any();

                if (taskManagerIsRunning)
                {
                    _highCpuUsage = false;
                }
                else
                {
                    _highCpuUsage = true;
                }

                Thread.Sleep(1000); // Check every second
            }
        }

        static void CpuIntensiveTask(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (_highCpuUsage)
                {
                    // Simulate high CPU usage
                    double value = 0;
                    for (int i = 0; i < 1000000; i++)
                    {
                        value += Math.Sqrt(i);
                    }
                }
                else
                {
                    // When Task Manager is running, do minimal work

                   Thread.Sleep(100);
                }
            }
        }
        private async void ExportBookmarkBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = await CameraService.GetListBookmark();
            if (result is { Data: { Count: > 0 } })
            {
                var layouts = result.Data;
                if (layouts != null && layouts.Count > 0)
                {
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "Text file (*.json)|*.json|All files (*.*)|*.*";
                    if (saveFileDialog.ShowDialog() == true)
                    {
                        var content = JsonConvert.SerializeObject(layouts);
                        File.WriteAllText(saveFileDialog.FileName, content);
                        Notifier.ShowSuccess("Export layout thành công");
                    }
                }
                else
                {
                    Notifier.ShowWarning("Chưa có layout để export");
                }
            }
            else
            {
                Notifier.ShowWarning("Chưa có layout để export");
            }
            
        }

        private async void ImportBookmarkBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text file (*.json)|*.json|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                string fileContent = File.ReadAllText(openFileDialog.FileName);
                var layouts = JsonConvert.DeserializeObject<List<UserLayout>>(fileContent);
                if (string.IsNullOrEmpty(fileContent) || layouts == null)
                {
                    Notifier.ShowWarning("Nội dung file layout sai định dạng.");
                    return;
                }
                if (layouts.Count > 0)
                {
                    var tskes = new List<Task>();
                    for (var index = 0; index < layouts.Count; index++)
                    {
                        var userLayout = layouts[index];
                        userLayout.Id = string.Empty;
                        var result = await CameraService.AddBookmark(userLayout);
                        if (result is { Success: true })
                        {
                            LoadBookMark();
                        }
                        else
                        {
                            Notifier.ShowWarning($"Import layout {userLayout.BookmarkName} thất bại.Vui lòng thử lại.{result?.Message}");
                        }
                    }
                 
                    Notifier.ShowSuccess("Import layout thành công.");
                }
            }
        }

        public static void InsertText(string text, string inputFilePath, string outputFilePath, Action action)
        {
            try
            {
                if(File.Exists(outputFilePath))
                    File.Delete(outputFilePath);
                // Escape any single quotes in the text
                text = text.Replace("'", @"\'");

                // Construct the FFmpeg command
                string ffmpegCommand = $"-i \"{inputFilePath}\" -vf " +
                                       $"\"drawtext=text='{text}':x=(w-text_w)/2:y=(h-text_h)/2:fontsize=36:fontcolor=white," +
                                       $"drawtext=text='{text}':x=10:y=50:fontsize=36:fontcolor=white," +
                                       $"drawtext=text='{text}':x=w-tw-10:y=50:fontsize=36:fontcolor=white," +
                                       $"drawtext=text='{text}':x=10:y=h-th-50:fontsize=36:fontcolor=white," +
                                       $"drawtext=text='{text}':x=w-tw-10:y=h-th-50:fontsize=36:fontcolor=white\" " +
                                       $"-codec:a copy \"{outputFilePath}\"";

                // Start the FFmpeg process
                ProcessStartInfo processStartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = ffmpegCommand,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = new Process { StartInfo = processStartInfo })
                {
                    process.Start();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();
                    action?.Invoke();
                    if (process.ExitCode == 0)
                    {
                        File.Delete(inputFilePath);
                        // MessageBox.Show("Text inserted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        Trace.WriteLine($"FFmpeg Error: {error}");
                    }
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MainWindow_OnClosing(object sender, CancelEventArgs e)
        {
            // Get a copy of all open windows except this one
            var openWindows = Application.Current.Windows.Cast<Window>().Where(w => w != this).ToList();
            foreach (var item in MainTabs)
            {
                if (item.Key == LIVESTREAM_TAB_PAGE)
                {
                    if(item.Value.Content is LiveStreamPage liveStreamPage) liveStreamPage.ResetPage();
                }
                else if (item.Key == PLAYBACK_TAB_PAGE)
                {
                    if (item.Value.Content is PlaybackPage playbackPage) playbackPage.ResetPage();
                }
                else if (item.Key == HC_TAB_PAGE)
                {
                    if (item.Value.Content is HcPage hcPage) hcPage.ResetPage();
                }
                else if (item.Key == FIVES_TAB_PAGE)
                {
                    if (item.Value.Content is FiveSPage fiveSPage) fiveSPage.ResetPage();
                }
            }
            // Close all other open windows
            foreach (var window in openWindows)
            {
                if(window is LoginWindow && isSignOutFlag)
                    continue;
                window.Close();
            }

        }

        private void ReloadBookmarkBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadBookMark();
        }

        public static RenderTargetBitmap InsertTextIntoImage(BitmapSource imageSource, string text, Point position, Brush textColor, double fontSize)
        {
            var noImage = 6;
            var widthItem = imageSource.PixelWidth / noImage;
            var heightItem = imageSource.PixelHeight / noImage;
            // Create a DrawingVisual
            DrawingVisual visual = new DrawingVisual();

            // Open the DrawingContext to draw
            using (DrawingContext context = visual.RenderOpen())
            {
                // Draw the image
                context.DrawImage(imageSource, new Rect(0, 0, imageSource.PixelWidth, imageSource.PixelHeight));

                // Draw the text
                for (int i = 0; i < noImage; i++)
                {
                    for (int j = 0; j < noImage; j++)
                    {
                        // Create the formatted text
                        FormattedText formattedText = new FormattedText(
                            text,
                            System.Globalization.CultureInfo.InvariantCulture,
                            FlowDirection.LeftToRight,
                            new Typeface("Arial"),
                            fontSize,
                            textColor,
                            new NumberSubstitution(),
                            TextFormattingMode.Display);
                        var positionItem = new Point(j * widthItem + 20, i * heightItem + 20);
                        context.DrawText(formattedText, positionItem);

                    }
                }

            }


            // Create a RenderTargetBitmap
            RenderTargetBitmap renderTarget = new RenderTargetBitmap(
                imageSource.PixelWidth,
                imageSource.PixelHeight,
                imageSource.DpiX,
                imageSource.DpiY,
                PixelFormats.Pbgra32);

            // Render the visual to the bitmap
            renderTarget.Render(visual);
            return renderTarget;
        }
        public static void SaveRenderTargetBitmapToFile(RenderTargetBitmap renderTargetBitmap, string filePath)
        {
            // Create a PNG encoder
            PngBitmapEncoder encoder = new PngBitmapEncoder();

            // Add the RenderTargetBitmap as a frame to the encoder
            encoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));

            // Save the image to the specified file path
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            {
                encoder.Save(fileStream);
            }
        }
        public static BitmapImage LoadImage(string imagePath)
        {
            BitmapImage bitmapImage = new BitmapImage();

            using (FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad; // Load the image into memory
                bitmapImage.StreamSource = stream;
                bitmapImage.EndInit();
            }

            return bitmapImage;
        }
    }
}
