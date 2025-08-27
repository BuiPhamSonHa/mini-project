using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Page;
using GDevice.ViewModel;
using log4net;
using MahApps.Metro.IconPacks;
using NetSDKCS;
using static GDevice.Common.Utils.Constants;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;
using Color = System.Drawing.Color;
using Brush = System.Windows.Media.Brush;
using ContextMenu = System.Windows.Controls.ContextMenu;
using MessageBox = System.Windows.MessageBox;
using Pen = System.Drawing.Pen;
using Rectangle = System.Drawing.Rectangle;
using Point = System.Drawing.Point;
using Timer = System.Timers.Timer;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for LiveBox.xaml
    /// </summary>
    public partial class LiveBox : INotifyPropertyChanged
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(LiveBox));
        public int ColumnIndex = 0;
        public int RowIndex = 0;

        private string _logId;
        private LogActionInfo _lastLogActionInfo;

        private IntPtr _mLoginId = IntPtr.Zero;

        private NET_DEVICEINFO_Ex m_DeviceInfo;

        public IntPtr RealPlayId { get; set; } = IntPtr.Zero;

        public int PlayPort { get; set; }

        private string _boxInfoStrTooltip = "";

        public string BoxInfoStrTooltip
        {
            get => _boxInfoStrTooltip;
            set
            {
                if (_boxInfoStrTooltip != value)
                {
                    _boxInfoStrTooltip = value;
                    NotifyPropertyChanged(nameof(BoxInfoStrTooltip));
                }
            }
        }

        private string _boxInfoStr = "";

        public string BoxInfoStr
        {
            get => _boxInfoStr;
            set
            {
                if (_boxInfoStr != value)
                {
                    _boxInfoStr = value;
                    NotifyPropertyChanged("BoxInfoStr");
                }
            }
        }

        private bool _isFetching;

        public bool IsFetching
        {
            get => _isFetching;
            set
            {
                if (_isFetching != value)
                {
                    _isFetching = value;
                    if (value)
                    {
                        IsError = false;
                        ErrorMessage = "";
                    }

                    NotifyPropertyChanged("IsFetching");
                }
            }
        }

        private bool _isPlaying;

        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (_isPlaying != value)
                {
                    _isPlaying = value;
                    NotifyPropertyChanged("IsPlaying");
                }
            }
        }


        private bool _isAllowZoom;

        public bool IsAllowZoom
        {
            get => _isAllowZoom;
            set
            {
                if (_isAllowZoom != value)
                {
                    _isAllowZoom = value;
                    NotifyPropertyChanged("IsAllowZoom");
                }
            }
        }

        private bool _isZooming;

        public bool IsZooming
        {
            get => _isZooming;
            set
            {
                if (_isZooming != value)
                {
                    _isZooming = value;
                    NotifyPropertyChanged("IsZooming");
                }
            }
        }

        private bool _isShowAction;

        public bool IsShowAction
        {
            get => _isShowAction;
            set
            {
                if (_isShowAction != value)
                {
                    _isShowAction = value;
                    NotifyPropertyChanged("IsShowAction");
                }
            }
        }

        private Brush _isSelect = Helpers.HexToSolidColor("#FF7070");

        public Brush IsSelect
        {
            get => _isSelect;
            set
            {
                if (value != _isSelect)
                {
                    _isSelect = value;
                    NotifyPropertyChanged("IsSelect");
                }
            }
        }

        private bool _isFull;

        public bool IsFull
        {
            get => _isFull;
            set
            {
                if (_isFull != value)
                {
                    _isFull = value;
                    NotifyPropertyChanged("IsFull");
                }
            }
        }

        private bool _isError;

        public bool IsError
        {
            get => _isError;
            set
            {
                if (_isError != value)
                {
                    _isError = value;
                    NotifyPropertyChanged("IsError");
                }
            }
        }

        private string _errorMessage = "";

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    NotifyPropertyChanged("ErrorMessage");
                }
            }
        }


        public PictureBox RealPictureBox;


        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<LiveStreamContextMenuItem> LiveContextMenuDataSource { get; set; } = new();

        public EM_RealPlayType Type = EM_RealPlayType.Realplay_1;


        public DrawPen SmallPen = new()
        {
            DrawFont = new Font("Arial", 20),
            DrawBrush = new SolidBrush(Color.GhostWhite),
            PositionX = 5,
            PositionY = 5,
        };

        public DrawPen BigPen = new()
        {
            DrawFont = new Font("Arial", 50),
            DrawBrush = new SolidBrush(Color.GhostWhite),
            PositionX = 15,
            PositionY = 15,
        };

        public int displayHeight;
        public int displayWidth;

        private Graphics gr;
        static Pen redPen = new(Color.Red, 1);

        Point pm1;
        Point pm2;

        Point p1;
        Point p2;

        int pWidth;
        int pHeight;

        bool AllowMoving;
        bool isMouseDown;
        bool isMouseUp;

        NET_RECT currentZoomRect;

        Rectangle zoomRect = new(0, 0, 0, 0);
        private fRealDataCallBackEx2 m_RealDataCallBackEx2;
        private fDrawCBFunEx fDrawCBFunEx;

        public IntPtr hwnd = IntPtr.Zero;

        public int BoxIndex = 0;

        private DateTime _lastClick;
        private Rectangle _doubleClickArea;
        private bool _inDoubleClick;
        private TimeSpan _doubleClickMaxTime;
        private Action _doubleClickAction;
        private Action _singleClickAction;
        private MouseEventArgs _pictureBoxMouseEventArgs;
        private Timer _clickTimer;
        public bool FetchingVideo { get; set; }
        private bool isRefresh;
        private Task refreshTask;

        /// <summary>
        /// Giữ thông tin của channel được bật
        /// </summary>
        private ChannelTreeModel _channelTreeModel;

        public ChannelTreeModel ChannelTreeModel { get; set; }

        public LiveBox()
        {
            InitializeComponent();
            m_RealDataCallBackEx2 = RealDataCallBackEx;
            fDrawCBFunEx = DrawCBCallBackEx;
            DataContext = this;
            RealPictureBox = (LiveHost.Child as PictureBox);
            hwnd = RealPictureBox.Handle;
        }

        private long _autoMarkStamp;
        private int _lastAutoMarkX = 15;
        private int _lastAutoMarkY = 15;
        private int _lastAutoMarkX1 = 15;
        private int _lastAutoMarkY1 = 15;
        private int _lastAutoMarkX2 = 15;
        private int _lastAutoMarkY2 = 15;
        private int _lastAutoMarkX3 = 15;
        private int _lastAutoMarkY3 = 15;

        private SolidBrush _autoMarkColor =
            new SolidBrush(Color.FromArgb(25, Colors.White.R, Colors.White.G, Colors.White.B));

        private void DrawCBCallBackEx(int port, IntPtr hdc, IntPtr dwUser)
        {
            if (hdc != IntPtr.Zero)
            {
                try
                {
                    if (_autoMarkStamp < MainWindow.CTimer.ElapsedMilliseconds)
                    {
                        _autoMarkStamp = MainWindow.CTimer.ElapsedMilliseconds + 3000;
                        _lastAutoMarkX = GenerateRandomNumber(15, (int)ActualWidth - 15);
                        _lastAutoMarkY = GenerateRandomNumber(15, (int)ActualHeight - 15);
                        _lastAutoMarkX1 = GenerateRandomNumber(15, (int)ActualWidth - 15);
                        _lastAutoMarkY1 = GenerateRandomNumber(15, (int)ActualHeight - 15);
                        _lastAutoMarkX2 = GenerateRandomNumber(15, (int)ActualWidth - 15);
                        _lastAutoMarkY2 = GenerateRandomNumber(15, (int)ActualHeight - 15);
                        _lastAutoMarkX3 = GenerateRandomNumber(15, (int)ActualWidth - 15);
                        _lastAutoMarkY3 = GenerateRandomNumber(15, (int)ActualHeight - 15);
                    }

                    var drawPen = IsFull ? BigPen : SmallPen;
                    var pend = Graphics.FromHdc(hdc);
                    pend.DrawString(MainWindow.user.info.username, drawPen.DrawFont, _autoMarkColor,
                        _lastAutoMarkX, _lastAutoMarkY);
                    pend.DrawString(MainWindow.user.info.username, drawPen.DrawFont, _autoMarkColor,
                        _lastAutoMarkX1, _lastAutoMarkY1);
                    pend.DrawString(MainWindow.user.info.username, drawPen.DrawFont, _autoMarkColor,
                        _lastAutoMarkX2, _lastAutoMarkY2);
                    pend.DrawString(MainWindow.user.info.username, drawPen.DrawFont, _autoMarkColor,
                        _lastAutoMarkX3, _lastAutoMarkY3);

                    if (IsAllowZoom && (zoomRect.Width > 0 || zoomRect.Height > 0))
                    {
                        pend.DrawRectangle(redPen, zoomRect);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("DrawCBCallBackEx: " + e.Message);
                }
            }
        }

        private readonly Random _random = new Random();

        public int GenerateRandomNumber(int min, int max)
        {
            return _random.Next(min, max);
        }

        public bool IsInLockTime(DateTime checkTime)
        {
            if (ChannelTreeModel.Dvr.Tag != null && ChannelTreeModel.Dvr.Tag.DvrLockTimeConfigs is
                    { Count: > 0 })
            {
                foreach (var logLockTimeConfig in ChannelTreeModel.Dvr.Tag.DvrLockTimeConfigs)
                {
                    if (logLockTimeConfig.Start <= checkTime && checkTime <= logLockTimeConfig.End)
                        return true;
                }
            }

            return true;
        }

        private void RealDataCallBackEx(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize,
            IntPtr param, IntPtr dwUser)
        {
            if (lRealHandle != IntPtr.Zero)
            {
                NETPlayClient.PLAY_InputData(PlayPort, pBuffer, dwBufSize);
            }
        }

        private void HandleOpenContextMenu()
        {
            ContextMenu cm =
                FindResource("LiveActionMenu") as ContextMenu;
            if (cm != null)
            {
                cm.PlacementTarget = Live;
                LiveContextMenuDataSource.Clear();
                if (IsPlaying)
                {
                    // Đang play
                    var turnOffOneItem = new LiveStreamContextMenuItem
                        { Name = LiveContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", Box = this };
                    var turnOffAllItem = new LiveStreamContextMenuItem
                        { Name = LiveContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", Box = this };
                    var captureItem = new LiveStreamContextMenuItem
                        { Name = LiveContextMenuAction.CAPTURE, Header = "Chụp ảnh", Box = this };
                    LiveContextMenuDataSource = new ObservableCollection<LiveStreamContextMenuItem>
                    {
                        turnOffOneItem,
                        turnOffAllItem,
                        captureItem
                    };

                    if (IsFull)
                    {
                        var exitFullScreenItem = new LiveStreamContextMenuItem
                        {
                            Name = LiveContextMenuAction.EXIT_FULL_SCREEN, Header = "Thoát toàn màn hình", Box = this
                        };
                        LiveContextMenuDataSource.Add(exitFullScreenItem);
                    }
                    else
                    {
                        var goFullScreenItem = new LiveStreamContextMenuItem
                            { Name = LiveContextMenuAction.GO_FULL_SCREEN, Header = "Toàn màn hình", Box = this };
                        LiveContextMenuDataSource.Add(goFullScreenItem);
                    }

                    if (ChannelTreeModel.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW))
                    {
                        var removeFromOverviewCam = new LiveStreamContextMenuItem
                        {
                            Name = LiveContextMenuAction.REMOVE_OVERVIEW, Header = "Xóa khỏi camera hành chính",
                            Box = this
                        };
                        LiveContextMenuDataSource.Add(removeFromOverviewCam);
                    }
                    else
                    {
                        var addToOverviewCam = new LiveStreamContextMenuItem
                        {
                            Name = LiveContextMenuAction.ADD_OVERVIEW, Header = "Thêm vào camera hành chính", Box = this
                        };
                        LiveContextMenuDataSource.Add(addToOverviewCam);
                    }

                    if (Type == EM_RealPlayType.Realplay_0)
                    {
                        // Hiển thị chất lượng thấp
                        var quantityItem = new LiveStreamContextMenuItem
                            { Name = LiveContextMenuAction.LOW_QUANTITY, Header = "Độ phân giải thấp", Box = this };
                        LiveContextMenuDataSource.Add(quantityItem);
                    }
                    else
                    {
                        // Hiển thị chất lượng cao
                        var quantityItem = new LiveStreamContextMenuItem
                            { Name = LiveContextMenuAction.HIGH_QUANTITY, Header = "Độ phân giải cao", Box = this };
                        LiveContextMenuDataSource.Add(quantityItem);
                    }

                    cm.ItemsSource = LiveContextMenuDataSource;
                    cm.IsOpen = true;
                }
            }
        }

        public void HandleChangeChannelStatus(int channelType)
        {
            LiveStreamPage.Instance.HandleChangeChannelStatus(ChannelTreeModel, channelType);
        }

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        public List<DvrLockInfoTimeDto> LastLockDvrCheck;

        public bool IsLockByTime(List<DvrLockInfoTimeDto> lockTimeConfigs)
        {
            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                return false;
            var isLock = false;
            var checkTime = DateTime.Now;
            foreach (var logLockTimeConfig in lockTimeConfigs)
            {
                if (logLockTimeConfig.Start <= checkTime && checkTime <= logLockTimeConfig.End)
                {
                    isLock = true;
                    break;
                }
            }

            return isLock;
        }

        /// <summary>
        /// Play video livestream
        /// </summary>
        /// <returns></returns>
        public Task RunEx()
        {
            return Task.Run(async () =>
            {
                FetchingVideo = true;
                var statusMessage = Helpers.GetDvrStatus(ChannelTreeModel.Tag.Dvr.Status);
                var boxInfoStr = GetBoxInfo();
                try
                {
                    var checkResult =
                        await MainWindow.Instance.CameraService.DvrLockingByTimeCheck(new List<string>
                            { ChannelTreeModel.Dvr.Tag.Id });
                    var isLock = false;
                    var errorMessage = "Đầu thu này đang bị khóa.Vui lòng thử lại sau";
                    if (checkResult is { Success: true, Data: not null })
                    {
                        if (checkResult.Data.LockStatus.TryGetValue(ChannelTreeModel.Dvr.Tag.Id,
                                out var lockInfoDto) && lockInfoDto != null)
                        {
                            LastLockDvrCheck = lockInfoDto.LockTimeConfigs;
                            if (lockInfoDto.LockFlag == 1)
                                isLock = true;
                            else
                            {
                                // Kiểm tra theo khung giờ
                                isLock = IsLockByTime(lockInfoDto.LockTimeConfigs);
                                if (isLock)
                                    errorMessage = "Đầu thu này đang bị khóa theo khung giờ.Vui lòng thử lại sau";
                            }
                        }
                    }

                    if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        isLock = false;
                    if (isLock)
                    {
                        SetShowAction(true, boxInfoStr);
                        IsError = true;
                        ErrorMessage = errorMessage;
                        FetchingVideo = false;
                        Dispatcher.Invoke(() =>
                        {
                            ChannelTreeModel.Dvr.IsLock = true;
                            ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                        });

                        return;
                    }

                    Dispatcher.Invoke(() =>
                    {
                        ChannelTreeModel.Dvr.IsLock = false;
                        ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.LockOpen;
                    });

                    if (RealPlayId != IntPtr.Zero)
                    {
                        NETClient.StopRealPlay(RealPlayId);
                    }

                    if (PlayPort != 0)
                    {
                        NETPlayClient.PLAY_CloseStream(PlayPort);
                    }

                    RealPlayId = IntPtr.Zero;
                    PlayPort = 0;
                    SetFetching(true);
                    var deviceInfo = await MainWindow.LoginWithHighLevelSecurityEx(ChannelTreeModel.Tag.Dvr);
                    if (deviceInfo != null && IntPtr.Zero != deviceInfo.loginId)
                    {
                        // Nếu login thành công
                        _mLoginId = deviceInfo.loginId;
                        Play();
                        _lastLogActionInfo = new LogActionInfo()
                        {
                            Version = MainWindow.AppVersion, Platform = "app_desktop", ChannelIds = new List<string>(),
                            DvrIds = new List<string>(),
                            StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        };
                        _lastLogActionInfo.DvrIds.Add(ChannelTreeModel.Tag.Dvr.Id);
                        _lastLogActionInfo.ChannelIds.Add(
                            $"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.Tag.ChannelNo}");
                        _logId = await MainWindow.Instance.HandleLogAction(LogActionType.LiveStream_Play, _lastLogActionInfo,
                            string.Empty);
                    }
                    else
                    {
                        // Nếu login không thành công
                        // ClearLiveBox();
                        SetFetching(false);
                        SetShowAction(true, boxInfoStr);
                        var msg = $"Xem cam lỗi: Đăng nhập không thành công \nTrạng thái đầu thu: {statusMessage}.";
                        if (statusMessage == "Main connection failed")
                        {
                            msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                        }
                        else if (statusMessage == "Inactive")
                        {
                            msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                        }

                        IsError = true;
                        ErrorMessage = msg;
                        Log.Error("LiveBox Run() Error Login Message: " + NETClient.GetLastError());
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("LiveBox Run() Error message: " + ex.Message);
                    Log.Error("LiveBox Run() StackTrace: " + ex.StackTrace);
                    SetFetching(false);
                    var msg = $"Xem cam lỗi {ex.Message} \nTrạng thái đầu thu: {statusMessage}.";
                    if (statusMessage == "Main connection failed")
                    {
                        msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                    }
                    else if (statusMessage == "Inactive")
                    {
                        msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                    }

                    SetShowAction(true, boxInfoStr);
                    IsError = true;
                    ErrorMessage = msg;
                    FetchingVideo = false;
                    SetEnableChannelCheckbox(true);
                }
                finally
                {
                    SetFetching(false);
                    FetchingVideo = false;
                }
            });
        }

        private void refresh()
        {
            if (!isRefresh)
            {
                isRefresh = true;
                closeStream();
                Play();
            }
        }

        public void closeStream()
        {
            if (RealPlayId != IntPtr.Zero)
            {
                NETClient.StopRealPlay(RealPlayId);
                if (PlayPort != 0)
                {
                    NETPlayClient.PLAY_CloseStream(PlayPort);
                }
            }
        }

        /// <summary>
        /// Set disable/enable cho ô checkbox của channel để user thao tác
        /// </summary>
        /// <param name="isEnable"></param>
        private void SetEnableChannelCheckbox(bool isEnable)
        {
            if (ChannelTreeModel != null)
            {
                // Enable lại ô checkbox để user có thể thao tác
                ChannelTreeModel.IsEnable = isEnable;
                if (ChannelTreeModel.Dvr is { IsLock: true })
                {
                    ChannelTreeModel.IsEnable = false;
                }
            }
        }

        private void Play()
        {
            if (ChannelTreeModel == null) return;
            var boxInfoStr = GetBoxInfo();
            var freePort = 0;
            var statusMessage = Helpers.GetDvrStatus(ChannelTreeModel.Tag.Dvr.Status);
            NETPlayClient.PLAY_GetFreePort(ref freePort);
            PlayPort = freePort;
            if (PlayPort != 0)
            {
                NETPlayClient.PLAY_SetStreamOpenMode(PlayPort, 1);
                NETPlayClient.PLAY_OpenStream(PlayPort, IntPtr.Zero, 0, 1024 * 1024 * 5);
                NETPlayClient.PLAY_RigisterDrawFun(PlayPort, fDrawCBFunEx, IntPtr.Zero);
                NETPlayClient.PLAY_Play(PlayPort, hwnd);

                RealPlayId = NETClient.RealPlay(_mLoginId, ChannelTreeModel.ChannelNo - 1, IntPtr.Zero, Type);
                if (IntPtr.Zero == RealPlayId)
                {
                    var msg = $"Xem cam lỗi: Không play được video \nTrạng thái đầu thu: {statusMessage}.";
                    if (statusMessage == "Main connection failed")
                    {
                        msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                    }
                    else if (statusMessage == "Inactive")
                    {
                        msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                    }

                    IsError = true;
                    ErrorMessage = msg;
                    SetEnableChannelCheckbox(true);
                    SetShowAction(true, boxInfoStr);
                    return;
                }

                NETClient.SetRealDataCallBack(RealPlayId, m_RealDataCallBackEx2, IntPtr.Zero,
                    EM_REALDATA_FLAG.RAW_DATA);
                SetFetching(false);
                SetPlaying(true);
                SetShowAction(true, boxInfoStr);

                Task.Delay(450).ContinueWith(t => { SetEnableChannelCheckbox(true); });
                Dispatcher.BeginInvoke((Action)(() => { RealPictureBox.Refresh(); }));
            }
            else
            {
                ClearLiveBox();
                var msg = $"Xem cam lỗi: Không mở được port \nTrạng thái đầu thu: {statusMessage}.";
                if (statusMessage == "Main connection failed")
                {
                    msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                }
                else if (statusMessage == "Inactive")
                {
                    msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                }

                IsError = true;
                ErrorMessage = msg;
                SetShowAction(true, boxInfoStr);
            }
        }

        public void ClearLiveBox()
        {
            if (string.IsNullOrEmpty(_logId) == false && ChannelTreeModel != null && _lastLogActionInfo != null)
            {
                _lastLogActionInfo.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _ = MainWindow.Instance.HandleLogAction(LogActionType.LiveStream_Play, _lastLogActionInfo, _logId);
                _lastLogActionInfo = null;
                _logId = string.Empty;
            }

            if (RealPlayId != IntPtr.Zero)
            {
                NETClient.StopRealPlay(RealPlayId);
                RealPlayId = IntPtr.Zero;
            }

            if (PlayPort != 0)
            {
                NETPlayClient.PLAY_Stop(PlayPort);
                NETPlayClient.PLAY_CloseStream(PlayPort);
                PlayPort = 0;
            }

            _mLoginId = IntPtr.Zero;

            var liveStreamType = LiveStreamPage.Instance.live_stream_type;
            Type = liveStreamType == "Cao" ? EM_RealPlayType.Realplay_0 : EM_RealPlayType.Realplay_1;

            if (ChannelTreeModel != null)
            {
                _channelTreeModel = ChannelTreeModel;
                ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                ChannelTreeModel.IsChecked = false;
                SetEnableChannelCheckbox(true);
                ChannelTreeModel = null;
            }

            IsAllowZoom = false;
            SetShowAction(false, "");
            SetFetching(false);
            SetPlaying(false);
            IsZooming = false;
            AllowMoving = false;
            BoxInfoStr = "";
            IsError = false;
            ErrorMessage = string.Empty;
        }

        private int preParentHeight;
        private int preParentWidth;

        public void HandleDoubleClickScreen()
        {
            if (ChannelTreeModel == null || IsPlaying == false) return;
            preParentHeight = RealPictureBox.Height;
            preParentWidth = RealPictureBox.Width;
            if (IsFull)
            {
                // Cho nhỏ lại
                LiveStreamPage.Instance.FullScreenPanel.Children.Clear();
                IsFull = false;
                LiveStreamPage.Instance.LayoutSetting.IsEnabled = true;
                LiveStreamPage.Instance.LivePanel.Visibility = Visibility.Visible;
                LiveStreamPage.Instance.FullScreenPanel.Visibility = Visibility.Collapsed;
                LiveStreamPage.Instance.LivePanel.Children.Insert(BoxIndex, this);
                LiveStreamPage.Instance.LiveScreenSearch.IsEnabled = true;
            }
            else
            {
                // Phóng to ra
                LiveStreamPage.Instance.LivePanel.Children.Remove(this);
                IsFull = true;
                LiveStreamPage.Instance.LayoutSetting.IsEnabled = false;
                LiveStreamPage.Instance.LivePanel.Visibility = Visibility.Collapsed;
                LiveStreamPage.Instance.FullScreenPanel.Visibility = Visibility.Visible;
                LiveStreamPage.Instance.FullScreenPanel.Children.Clear();
                LiveStreamPage.Instance.FullScreenPanel.Children.Add(this);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _doubleClickMaxTime = TimeSpan.FromMilliseconds(SystemInformation.DoubleClickTime);

            _clickTimer = new Timer();
            _clickTimer.Interval = SystemInformation.DoubleClickTime;
            _clickTimer.Elapsed += PictureBox_ClickTimer_Elapsed;
            _singleClickAction = PictureBox_MouseSingleClick;
            _doubleClickAction = PictureBox_MouseDoubleClick;
        }

        private void PictureBox_MouseSingleClick()
        {
            if (IsAllowZoom && isMouseUp == false)
            {
                isMouseDown = true;
                if (IsZooming)
                {
                    pm1 = new Point(_pictureBoxMouseEventArgs.X, _pictureBoxMouseEventArgs.Y);
                }
                else
                {
                    p1 = new Point(_pictureBoxMouseEventArgs.X, _pictureBoxMouseEventArgs.Y);
                }
            }

            Dispatcher.Invoke(() => { LiveStreamPage.Instance.HandleSelectLiveBox(RowIndex, ColumnIndex); });
        }

        private void PictureBox_MouseDoubleClick()
        {
            Dispatcher.Invoke(HandleDoubleClickScreen);
            isMouseDown = false;
        }

        private void PictureBox_ClickTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            _inDoubleClick = false;
            _clickTimer.Stop();
            _singleClickAction();
        }

        public void CaptureImage()
        {
            if (RealPlayId != IntPtr.Zero)
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "image";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                DateTime now = DateTime.Now;
                string filePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day,
                    now.Hour, now.Minute, now.Second) + ".jpg";
                bool ret = NETPlayClient.PLAY_CatchPicEx(PlayPort, filePath, 1);
                if (!ret)
                {
                    MessageBox.Show(NETPlayClient.PLAY_GetLastErrorEx().ToString());
                    return;
                }

                MainWindow.Instance.HandleLogAction(LogActionType.Capture_Photo,
                    new LogActionInfo
                    {
                        ChannelId  = $"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.ChannelNo}",
                        DvrIds = new List<string> {ChannelTreeModel.Tag.Dvr.Id},
                        ChannelIds = new List<string> {$"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.ChannelNo}"},
                        Version = MainWindow.AppVersion, Platform = "app_desktop"
                    }, string.Empty);
                var newFilePath = path + "\\" +
                                  $"{now.Year}-{now.Month}-{now.Day}-{now.Hour}-{now.Minute}-{now.Second}" + "_ghtk_" +
                                  ".jpg";
                var finalImage = MainWindow.InsertTextIntoImage(MainWindow.LoadImage(filePath),
                    MainWindow.user.info.username, new System.Windows.Point(20, 20),
                    new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 255, 255, 255)),
                    16);
                MainWindow.SaveRenderTargetBitmapToFile(finalImage, newFilePath);
                File.Delete(filePath);
                var boxInfoStr = GetBoxInfo();
                MainWindow.viewCaptureImageModal.SetData(finalImage, path, boxInfoStr);
            }
        }

        private string GetBoxInfo()
        {
            return ChannelTreeModel != null
                ? $"{ChannelTreeModel.ChannelName} ({ChannelTreeModel.Tag.Dvr.StationName} - {ChannelTreeModel.Tag.Dvr.DvrName})"
                : "";
        }

        public void ChangeVideoQuality(EM_RealPlayType playType)
        {
            Type = playType;
            RunEx();
        }

        public void ZoomInPlay()
        {
            var chaWidth = RealPictureBox.Width;
            var chaHeight = RealPictureBox.Height;
            if (preParentHeight > 0 && preParentWidth > 0 && IsZooming)
            {
                if (chaHeight != preParentHeight || chaWidth != preParentWidth)
                {
                    // 500 => 1000 => 1px ở pre => 2px
                    var perWidth = chaWidth / (float)preParentWidth;
                    var perHeight = chaHeight / (float)preParentHeight;
                    zoomRect.X = (int)(zoomRect.X * perWidth);
                    zoomRect.Y = (int)(zoomRect.Y * perHeight);
                    pWidth = (int)(pWidth * perWidth);
                    pHeight = (int)(pHeight * perHeight);
                    preParentWidth = chaWidth;
                    preParentHeight = chaHeight;
                }
            }

            currentZoomRect = new NET_RECT();


            if (displayHeight == 0 || displayWidth == 0)
            {
                NETPlayClient.PLAY_GetPictureSize(PlayPort, ref displayWidth, ref displayHeight);
            }

            if (AllowMoving)
            {
                var deltaX1 = (pm1.X - pm2.X);
                var deltaY1 = (pm1.Y - pm2.Y);

                pm1.X = pm2.X;
                pm1.Y = pm2.Y;

                zoomRect.X += deltaX1;
                zoomRect.Y += deltaY1;
                p2.X += deltaX1;
                p2.Y += deltaY1;

                if (zoomRect.X < 0)
                {
                    zoomRect.X = 0;
                }

                if (zoomRect.X > (chaWidth - pWidth))
                {
                    zoomRect.X = chaWidth - pWidth;
                }

                if (zoomRect.Y < 0)
                {
                    zoomRect.Y = 0;
                }

                if (zoomRect.Y > (chaHeight - pHeight))
                {
                    zoomRect.Y = chaHeight - pHeight;
                }

                currentZoomRect.nLeft = zoomRect.X * displayWidth / chaWidth;
                currentZoomRect.nTop = zoomRect.Y * displayHeight / chaHeight;

                currentZoomRect.nRight = (zoomRect.X + pWidth) * displayWidth / chaWidth;
                currentZoomRect.nBottom = (zoomRect.Y + pHeight) * displayHeight / chaHeight;
            }
            else
            {
                currentZoomRect.nLeft = zoomRect.X * displayWidth / chaWidth;
                currentZoomRect.nTop = zoomRect.Y * displayHeight / chaHeight;

                currentZoomRect.nRight = (zoomRect.X + pWidth) * displayWidth / chaWidth;
                currentZoomRect.nBottom = (zoomRect.Y + pHeight) * displayHeight / chaHeight;
                NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, hwnd, false);
                IsZooming = true;
                AllowMoving = true;
                preParentWidth = chaWidth;
                preParentHeight = chaHeight;
            }

            NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, hwnd, true);
            NETPlayClient.PLAY_RigisterDrawFunEx(PlayPort, 0, fDrawCBFunEx, IntPtr.Zero);
        }


        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                if (IsZooming)
                {
                    pm2 = new Point(e.X, e.Y);
                    ZoomInPlay();
                }
                else
                {
                    var chaWidth = RealPictureBox.Width;
                    var chaHeight = RealPictureBox.Height;
                    p2 = new Point(e.X, e.Y);
                    if (e.X < 0)
                    {
                        p2.X = 0;
                    }

                    if (e.Y < 0)
                    {
                        p2.Y = 0;
                    }

                    if (e.X > chaWidth)
                    {
                        p2.X = chaWidth;
                    }

                    if (e.Y > chaHeight)
                    {
                        p2.Y = chaHeight;
                    }

                    SetZoomRegionRect();
                }
            }
        }


        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                LiveStreamPage.Instance.HandleSelectLiveBox(RowIndex, ColumnIndex);
                HandleOpenContextMenu();
                return;
            }

            isMouseUp = false;
            _pictureBoxMouseEventArgs = e;
            if (IsZooming)
            {
                PictureBox_MouseSingleClick();
                return;
            }

            LiveStreamPage.Instance.HandleSelectLiveBox(RowIndex, ColumnIndex);
            if (_inDoubleClick)
            {
                _inDoubleClick = false;

                TimeSpan length = DateTime.Now - _lastClick;

                // If double click is valid, respond
                var isContainClick = _doubleClickArea.Contains(e.Location);
                var isInDoubleTime = length < _doubleClickMaxTime;
                if (isContainClick && isInDoubleTime)
                {
                    _clickTimer.Stop();
                    _doubleClickAction();
                }

                return;
            }

            // Double click was invalid, restart 
            _clickTimer.Stop();
            _clickTimer.Start();
            _lastClick = DateTime.Now;
            _inDoubleClick = true;
            var location = new Point
            {
                X = e.Location.X - (SystemInformation.DoubleClickSize.Width / 2),
                Y = e.Location.Y - (SystemInformation.DoubleClickSize.Height / 2),
            };
            _doubleClickArea = new Rectangle(location, SystemInformation.DoubleClickSize);
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMouseDown && RealPlayId != IntPtr.Zero)
            {
                isMouseDown = false;
                if (IsZooming) return;
                zoomRect.Width = 0;
                zoomRect.Height = 0;
                ZoomInPlay();
            }

            isMouseDown = false;
            isMouseUp = true;
        }

        public void SetZoomRegionRect()
        {
            pHeight = Math.Abs(p2.Y - p1.Y);
            pWidth = Math.Abs(p2.X - p1.X);
            var startX = p1.X;
            var startY = p1.Y;
            if (p1.X > p2.X)
            {
                startX = p2.X;
            }

            if (p1.Y > p2.Y)
            {
                startY = p2.Y;
            }

            zoomRect = new Rectangle(startX, startY, pWidth, pHeight);
        }


        private void SetFetching(bool fetching)
        {
            IsFetching = fetching;
        }

        private void SetPlaying(bool playing)
        {
            IsPlaying = playing;
        }

        private void SetShowAction(bool showAction, string message)
        {
            IsShowAction = showAction;
            BoxInfoStr = message;
        }

        private void UserControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            LiveStreamPage.Instance.HandleSelectLiveBox(RowIndex, ColumnIndex);
        }

        private void ZoomLiveStreamButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsZooming)
            {
                // Thoát khỏi zoom
                IsZooming = false;
                AllowMoving = false;
                isMouseDown = false;
                if (PlayPort > 0)
                {
                    p1 = new();
                    p2 = new();
                    pm1 = new();
                    pm2 = new();
                    NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, RealPictureBox.Handle, false);
                    NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0,
                        new NET_RECT { nLeft = 0, nTop = 0, nBottom = displayHeight, nRight = displayWidth },
                        RealPictureBox.Handle, true);
                    NETPlayClient.PLAY_RigisterDrawFunEx(PlayPort, 0, fDrawCBFunEx, IntPtr.Zero);
                }
            }
            else
            {
                if (IsAllowZoom)
                {
                    IsAllowZoom = false;
                }
                else
                {
                    // Cho phép zoom
                    IsAllowZoom = true;
                }
            }
        }

        private void CloseLiveStreamButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsFull)
            {
                HandleDoubleClickScreen();
            }

            ClearLiveBox();
        }

        private void IncidentLiveStreamButton_OnClick(object sender, RoutedEventArgs e)
        {
            MainWindow.IncidentStationModal.Show();
            var channelModel = ChannelTreeModel;
            if (channelModel == null)
            {
                channelModel = _channelTreeModel;
            }

            if (channelModel == null) return;
            MainWindow.IncidentStationModal.SetDataSource(channelModel.Tag);
        }
    }
}