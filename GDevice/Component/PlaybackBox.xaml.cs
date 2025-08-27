using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Page;
using GDevice.ViewModel;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GDevice.Common.Dto;
using MahApps.Metro.IconPacks;
using static GDevice.Common.Utils.Constants;
using Brush = System.Windows.Media.Brush;
using Color = System.Drawing.Color;
using Pen = System.Drawing.Pen;
using Point = System.Drawing.Point;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for PlaybackBox.xaml
    /// </summary>
    public partial class PlaybackBox : INotifyPropertyChanged
    {
        private string _logId;
        private LogActionInfo _lastLogActionInfo;
        private static log4net.ILog _log = log4net.LogManager.GetLogger(typeof(PlaybackBox));

        #region Field 字段

        private const int m_WaitTime = 10000;

        private IntPtr m_LoginID = IntPtr.Zero;
        private NET_DEVICEINFO_Ex m_DeviceInfo;
        private DateTime m_EndTime;

        public bool m_IsPause = false;

        #endregion

        public System.Windows.Forms.PictureBox NetPlayPlayback_pictureBox = new PictureBox();
        public int ColumnIndex = 0;
        public int RowIndex = 0;
        public DateTime searchDateTime = DateTime.Now;
        public DateTime startTime { get; set; }
        public long currentSeekTime = 0;
        public IntPtr NetPlayHwnd = IntPtr.Zero;

        private ObservableCollection<PlaybackContextMenuItem> _PlaybackContextMenuDataSource = new();

        public ObservableCollection<PlaybackContextMenuItem> PlaybackContextMenuDataSource
        {
            get { return this._PlaybackContextMenuDataSource; }
            set
            {
                if (value != this._PlaybackContextMenuDataSource)
                {
                    this._PlaybackContextMenuDataSource = value;
                    NotifyPropertyChanged("PlaybackContextMenuDataSource");
                }
            }
        }

        #region Notify Setup Region

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        #endregion


        public List<VideoTime> videoTimeArray = new List<VideoTime>();


        public DrawPen SmallPen = new()
        {
            DrawFont = new Font("Arial", 20),
            DrawBrush = new SolidBrush(Color.White),
            PositionX = 5,
            PositionY = 5,
        };

        public DrawPen BigPen = new()
        {
            DrawFont = new Font("Arial", 50),
            DrawBrush = new SolidBrush(Color.White),
            PositionX = 15,
            PositionY = 15,
        };

        public int displayHeight = 0;
        public int displayWidth = 0;

        static Pen redPen = new(Color.Red, 1);

        Point pm1;
        Point pm2;

        Point p1;
        Point p2;

        int pWidth = 0;
        int pHeight = 0;

        bool AllowMoving = false;
        bool isMouseDown = false;
        bool isMouseUp = false;

        NET_RECT currentZoomRect;

        Rectangle zoomRect = new(0, 0, 0, 0);

        public int BoxIndex = 0;

        private fDataCallBack fDataCallBack;
        private fDrawCBFunEx fDrawCBFunEx;
        private fCBDecode _fCbDecode;


        #region Binding Region

        private int _playPort = 0;

        public int PlayPort
        {
            get => _playPort;
            set { _playPort = value; }
        }

        private IntPtr _playbackId = IntPtr.Zero;

        public IntPtr PlaybackId
        {
            get { return this._playbackId; }
            set
            {
                if (value != this._playbackId)
                {
                    this._playbackId = value;
                    NotifyPropertyChanged("PlaybackId");
                }
            }
        }

        private Brush _IsSelect = Helpers.HexToSolidColor("#FF707070");

        public Brush IsSelect
        {
            get { return this._IsSelect; }
            set
            {
                if (value != this._IsSelect)
                {
                    this._IsSelect = value;
                    NotifyPropertyChanged("IsSelect");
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

        private bool _isError = false;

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

        private bool _isFetching = false;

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

        private bool _isStandBy = false;

        public bool IsStandBy
        {
            get => _isStandBy;
            set
            {
                if (_isStandBy != value)
                {
                    _isStandBy = value;
                    NotifyPropertyChanged("IsStandBy");
                }
            }
        }

        private bool _isPlaying = false;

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


        private bool _isAllowZoom = false;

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

        private bool _isZooming = false;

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

        private bool _isShowAction = false;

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

        private bool _isFull = false;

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

        #endregion

        private int preParentHeight = 0;
        private int preParentWidth = 0;

        private DateTime _lastClick;
        private Rectangle _doubleClickArea;
        private bool _inDoubleClick;
        private TimeSpan _doubleClickMaxTime;
        private Action _doubleClickAction;
        private Action _singleClickAction;
        private MouseEventArgs _pictureBoxMouseEventArgs;
        private System.Timers.Timer _clickTimer;

        private DateTime _now = DateTime.Now;
        public float MySpeed = 1;

        private bool isRunPlaying { get; set; }
        private long startTs = 0;
        private long currentTs = 0;
        private DateTime currentTimelineDateTime;
        public DateTime tickDateTime { get; set; }
        private long tick = 0;

        public ChannelTreeModel ChannelTreeModel { get; set; }

        public PlaybackBox()
        {
            InitializeComponent();
            fDataCallBack = new fDataCallBack(RealDataCallBackEx);
            fDrawCBFunEx = new fDrawCBFunEx(DrawCbCallBackEx);
            _fCbDecode = new fCBDecode(FCbDecode);

            NetPlayPlayback_pictureBox = (this.NetPlayHost.Child as System.Windows.Forms.PictureBox);
            NetPlayHwnd = NetPlayPlayback_pictureBox.Handle;

            _doubleClickMaxTime = TimeSpan.FromMilliseconds(SystemInformation.DoubleClickTime);

            _clickTimer = new System.Timers.Timer();
            _clickTimer.Interval = SystemInformation.DoubleClickTime;
            _clickTimer.Elapsed += new System.Timers.ElapsedEventHandler(PictureBox_ClickTimer_Elapsed);
            _singleClickAction = PictureBox_MouseSingleClick;
            _doubleClickAction = PictureBox_MouseDoubleClick;
        }


        private void FCbDecode(int nport, FRAME_DECODE_INFO fredecodeinfo, FRAME_INFO_EX frameinfo, IntPtr dwuser)
        {
            if (nport == 0) return;
            if (m_IsPause) return;
            try
            {
                if (currentTs > frameinfo.nStamp)
                {
                    currentTimelineDateTime = this.tickDateTime;
                    startTs = 1;
                }
                else if (currentTimelineDateTime.Year != this.startTime.Year)
                {
                    currentTimelineDateTime = this.startTime;
                }

                currentTs = frameinfo.nStamp;
                if (startTs == 0)
                {
                    startTs = frameinfo.nStamp;
                }


                var offset = frameinfo.nStamp - startTs;
                tickDateTime = currentTimelineDateTime.AddMilliseconds(offset);
                if (PlaybackPage.Instance.CurrentSelectedPlaybackBox != this) return;
                if (MainWindow.CTimer.ElapsedMilliseconds > tick)
                {
                    tick = MainWindow.CTimer.ElapsedMilliseconds + 1000;
                    Dispatcher.Invoke(new Action(() =>
                    {
                        if (m_IsPause) return;
                        if (PlaybackPage.Instance.isPause) return;
                        double timeOffset = (((int)tickDateTime.Hour) * 60 + (int)tickDateTime.Minute) * 60 +
                                            (int)tickDateTime.Second;
                        PlaybackPage.Instance.playBackProgressBar.Value = timeOffset;
                        PlaybackPage.Instance.CurrentTimePicker.Value = new DateTime(_now.Year, _now.Month, _now.Day,
                            tickDateTime.Hour, tickDateTime.Minute, tickDateTime.Second);
                    }));
                }
            }
            catch (Exception ex)
            {
                _log.Error("FCbDecode: " + ex.Message);
            }
        }

        private long _autoMarkStamp = 0;
        private int _lastAutoMarkX = 15;
        private int _lastAutoMarkY = 15;

        private SolidBrush _autoMarkColor =
            new SolidBrush(Color.FromArgb(50, Colors.White.R, Colors.White.G, Colors.White.B));

        private void DrawCbCallBackEx(int port, IntPtr hdc, IntPtr dwUser)
        {
            if (port == 0) return;
            if (hdc != IntPtr.Zero)
            {
                var drawPen = IsFull ? BigPen : SmallPen;
                var pen = Graphics.FromHdc(hdc);

                if (_autoMarkStamp < MainWindow.CTimer.ElapsedMilliseconds)
                {
                    _autoMarkStamp = MainWindow.CTimer.ElapsedMilliseconds + 3000;
                    _lastAutoMarkX = GenerateRandomNumber(15, (int)ActualWidth - 15);
                    _lastAutoMarkY = GenerateRandomNumber(15, (int)ActualHeight - 15);
                }

                var pend = Graphics.FromHdc(hdc);
                pend.DrawString(MainWindow.user.info.username, drawPen.DrawFont, _autoMarkColor,
                    _lastAutoMarkX, _lastAutoMarkY);

                if (IsAllowZoom && (zoomRect.Width > 0 || zoomRect.Height > 0))
                {
                    pen.DrawRectangle(redPen, zoomRect);
                }
            }
        }

        private readonly Random _random = new Random();

        public int GenerateRandomNumber(int min, int max)
        {
            return _random.Next(min, max);
        }

        private int RealDataCallBackEx(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize,
            IntPtr dwUser)
        {
            if (lRealHandle != IntPtr.Zero)
            {
                NETPlayClient.PLAY_InputData(PlayPort, pBuffer, dwBufSize);
            }

            return 1;
        }

        public void HandleChangeChannelStatus(int channelType)
        {
            PlaybackPage.Instance.HandleChangeChannelStatus(this.ChannelTreeModel, channelType);
        }

        public void HandleDoubleClickScreen()
        {
            if (this.ChannelTreeModel == null || this.IsPlaying == false) return;
            preParentHeight = NetPlayPlayback_pictureBox.Height;
            preParentWidth = NetPlayPlayback_pictureBox.Width;

            if (IsFull)
            {
                // Cho nhỏ lại
                IsFull = false;
                PlaybackPage.Instance.FullScreenPanel.Children.Clear();
                PlaybackPage.Instance.LayoutPlaybackSetting.IsEnabled = true;
                PlaybackPage.Instance.PlaybackContentPanel.Visibility = Visibility.Visible;
                PlaybackPage.Instance.FullScreenPanel.Visibility = Visibility.Collapsed;
                PlaybackPage.Instance.PlaybackContentPanel.Children.Insert(BoxIndex, this);
                PlaybackPage.Instance.LiveScreen_Search.IsEnabled = true;
            }
            else
            {
                // Phóng to ra
                IsFull = true;
                PlaybackPage.Instance.PlaybackContentPanel.Children.Remove(this);
                PlaybackPage.Instance.LayoutPlaybackSetting.IsEnabled = false;
                PlaybackPage.Instance.LiveScreen_Search.IsEnabled = false;
                PlaybackPage.Instance.PlaybackContentPanel.Visibility = Visibility.Collapsed;
                PlaybackPage.Instance.FullScreenPanel.Visibility = Visibility.Visible;
                PlaybackPage.Instance.FullScreenPanel.Children.Clear();
                PlaybackPage.Instance.FullScreenPanel.Children.Add(this);
                PlaybackPage.Instance.HandleSelectPlaybackBox(RowIndex, ColumnIndex);
            }
        }

        private string GetBoxInfo()
        {
            return this.ChannelTreeModel != null
                ? $"{ChannelTreeModel.ChannelName} ({ChannelTreeModel.Tag.Dvr.StationName} - {ChannelTreeModel.Tag.Dvr.DvrName})"
                : "";
        }

        public List<DvrLockInfoTimeDto> LastLockDvrCheck;

        public bool IsLockByTime(List<DvrLockInfoTimeDto> lockTimeConfigs, DateTime checkTime)
        {
            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                return false;
            var isLock = false;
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

        public async Task RunPlay(double seekTime)
        {
            if (this.isRunPlaying)
            {
                // Đang lấy video
                return;
            }

            currentSeekTime = (long)seekTime;
            if (m_IsPause)
            {
                return;
            }

            SetPlaying(false);
            SetStandBy(false);
            SetFetching(true);
            isRunPlaying = true;
            var statusMessage = Helpers.GetDvrStatus(ChannelTreeModel.Tag.Dvr.Status);
            var boxInfoStr = GetBoxInfo();
            TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
            var checkTime = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day,
                seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
            var checkResult =
                await MainWindow.Instance.CameraService.DvrLockingByTimeCheck(new List<string>()
                    { this.ChannelTreeModel.Dvr.Tag.Id });
            var isLock = false;
            var errorMessage = "Đầu thu này đang bị khóa.Vui lòng thử lại sau";
            if (checkResult is { Success: true, Data: not null })
            {
                if (checkResult.Data.LockStatus.TryGetValue(this.ChannelTreeModel.Dvr.Tag.Id,
                        out var lockInfoDto) && lockInfoDto != null)
                {
                    LastLockDvrCheck = lockInfoDto.LockTimeConfigs;
                    if (lockInfoDto.LockFlag == 1)
                        isLock = true;
                    else
                    {
                        isLock = IsLockByTime(lockInfoDto.LockTimeConfigs, checkTime);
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
                isRunPlaying = false;
                ChannelTreeModel.Dvr.IsLock = true;
                ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                SetErrorMessage(true, errorMessage);
                return;
            }

            ChannelTreeModel.Dvr.IsLock = false;
            ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.LockOpen;
            var message = "";
            var deviceInfo = await MainWindow.LoginWithHighLevelSecurityEx(ChannelTreeModel.Tag.Dvr);
            if (IntPtr.Zero != deviceInfo.loginId)
            {
                m_LoginID = deviceInfo.loginId;
                // var earliest_storage_date = "";
                // var dvr = ChannelTreeModel.Tag.Dvr;
                // if (dvr.EarliestStorageDate != null)
                // {
                //     earliest_storage_date = ((DateTimeOffset)dvr.EarliestStorageDate.Value).ToLocalTime().DateTime.ToString("dd/MM");
                // }
                // dvr.DvrNameDisplay = $"{dvr.dvr_name} [{dvr.channels.Count}] /";
                // if (!string.IsNullOrEmpty(earliest_storage_date))
                // {
                //     dvr.DvrNameDisplay += $" [{earliest_storage_date}]";
                // }
                // dvr.DvrNameDisplay += $" {Helpers.GetDvrStatus(1)}";
                SetupSearchTime(seekTime);
                message = "";
                bool isSuccess = PlayBackPayLoad(startTime, m_EndTime, ref message);
                if (isSuccess)
                {
                    SetPlaying(true);
                    SetShowAction(true, boxInfoStr);
                }
                else
                {
                    SetErrorMessage(true, message);
                    SetShowAction(true, $"{boxInfoStr}");
                }

                if (_lastLogActionInfo != null && string.IsNullOrEmpty(_logId) == false)
                {
                    _lastLogActionInfo.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    _lastLogActionInfo.EndPlaybackAt = tickDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    await MainWindow.Instance.HandleLogAction(LogActionType.Playback, _lastLogActionInfo,
                        _logId);
                }

                _lastLogActionInfo = new LogActionInfo() {
                    Version = MainWindow.AppVersion, Platform = "app_desktop", ChannelIds = new List<string>(),
                    DvrIds = new List<string>(),
                    StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    PlaybackAt = startTime.ToString("yyyy-MM-dd HH:mm:ss")
                };
                _lastLogActionInfo.DvrIds.Add(ChannelTreeModel.Tag.Dvr.Id);
                _lastLogActionInfo.ChannelIds.Add(
                    $"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.Tag.ChannelNo}");
                _logId = await MainWindow.Instance.HandleLogAction(LogActionType.Playback, _lastLogActionInfo,
                    string.Empty);
            }
            else
            {
                var msg = $"Xem cam lỗi: Đăng nhập không thành công. \nTrạng thái đầu thu: {statusMessage}.";
                if (statusMessage == "Main connection failed")
                {
                    msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                }
                else if (statusMessage == "Inactive")
                {
                    msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                }

                SetErrorMessage(true, msg);
            }

            isRunPlaying = false;
        }

        public void SetupSearchTime(double seekTime)
        {
            if (m_IsPause)
                return;
            if (PlaybackId != IntPtr.Zero)
            {
                NETClient.PlayBackControl(PlaybackId, PlayBackType.Stop);
            }

            TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
            startTime = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day, seekTimeSpan.Hours,
                seekTimeSpan.Minutes, seekTimeSpan.Seconds);
            var beginOfDay = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day, 0, 0, 0);
            tickDateTime = startTime;
            currentTimelineDateTime = startTime;
            m_EndTime = beginOfDay.AddDays(1).AddSeconds(-1);
        }

        private bool PlayBackPayLoad(DateTime startTime, DateTime endTime, ref string message)
        {
            try
            {
                videoTimeArray.Clear();
                // Query 
                int fileCount = 0;
                NET_RECORDFILE_INFO[] recordFileArray = new NET_RECORDFILE_INFO[5000];
                bool ret = QueryFile(startTime, endTime, ref recordFileArray, ref fileCount);
                if (ret == false || fileCount == 0)
                {
                    message = "Không tìm thấy video ngày " + startTime.ToString("dd/MM/yyyy");
                    _log.Error($"PlaybackBox PlayBackPayLoad() Error message: " + message);
                    return false;
                }

                for (int i = 0; i < fileCount; i++)
                {
                    var count = videoTimeArray.Count;
                    var videoTime = new VideoTime
                    {
                        StartTime = recordFileArray[i].starttime.ToDateTime(),
                        EndTime = recordFileArray[i].endtime.ToDateTime()
                    };
                    if (videoTime.StartTime.Year != startTime.Year || videoTime.StartTime.Month != startTime.Month ||
                        videoTime.StartTime.Day != startTime.Day)
                    {
                        videoTime.StartTime = new DateTime(startTime.Year, startTime.Month, startTime.Day, 0, 0, 0);
                    }

                    if (videoTime.EndTime.Year != startTime.Year || videoTime.EndTime.Month != startTime.Month ||
                        videoTime.EndTime.Day != startTime.Day)
                    {
                        videoTime.EndTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, 23, 59, 59);
                    }

                    if (count == 0)
                    {
                        videoTimeArray.Add(videoTime);
                    }
                    else
                    {
                        var index = count - 1;
                        if (videoTimeArray[index].EndTime == videoTime.StartTime)
                        {
                            // Nếu cuối cái trước trùng với đầu của cái tiếp theo
                            // Thì gán cuối của cái trước bằng cuối của cái tiếp theo
                            videoTimeArray[index].EndTime = videoTime.EndTime;
                            videoTimeArray[index].Length =
                                (videoTimeArray[index].EndTime - videoTimeArray[index].StartTime).TotalSeconds;
                        }
                        else
                        {
                            videoTime.Length = (videoTime.EndTime - videoTime.StartTime).TotalSeconds;
                            videoTimeArray.Add(videoTime);
                        }
                    }
                }

                videoTimeArray[videoTimeArray.Count - 1].EndTime =
                    videoTimeArray[videoTimeArray.Count - 1].EndTime.AddSeconds(-1);
                HandleStop();

                var isStartTimeFinded = false;
                var nearStartTimeFindedIndex = -1;
                for (int i = 0; i < videoTimeArray.Count; i++)
                {
                    var videoTimeItem = videoTimeArray[i];
                    if (nearStartTimeFindedIndex == -1 && this.startTime <= videoTimeItem.StartTime)
                    {
                        nearStartTimeFindedIndex = i;
                    }

                    if (videoTimeItem.StartTime < this.startTime && videoTimeItem.EndTime > this.startTime)
                    {
                        isStartTimeFinded = true;
                    }
                }

                // Nếu startTime không nằm trong khoảng video nào thì sẽ lấy startTime của khoảng gần nhất
                if (isStartTimeFinded == false && nearStartTimeFindedIndex > -1)
                {
                    this.searchDateTime = videoTimeArray[nearStartTimeFindedIndex].StartTime;
                    var newSeekTime = ((((this.searchDateTime.Hour * 60) + this.searchDateTime.Minute) * 60) +
                                       this.searchDateTime.Second);
                    currentSeekTime = newSeekTime;
                    SetupSearchTime(newSeekTime);
                }


                NET_IN_PLAY_BACK_BY_TIME_INFO stuInfo = new NET_IN_PLAY_BACK_BY_TIME_INFO();
                NET_OUT_PLAY_BACK_BY_TIME_INFO stuOut = new NET_OUT_PLAY_BACK_BY_TIME_INFO();
                var freePort = 0;
                NETPlayClient.PLAY_GetFreePort(ref freePort);
                if (freePort != 0 && ChannelTreeModel != null)
                {
                    PlayPort = freePort;
                    NETPlayClient.PLAY_SetStreamOpenMode(freePort, 1);
                    NETPlayClient.PLAY_SetDecCBStream(freePort, 1);
                    NETPlayClient.PLAY_OpenStream(freePort, IntPtr.Zero, 0, 1024 * 1024 * 500);
                    NETPlayClient.PLAY_RigisterDrawFun(freePort, fDrawCBFunEx, IntPtr.Zero);
                    NETPlayClient.PLAY_AntiAliasEnable(freePort, false);
                    NETPlayClient.PLAY_SetPicQuality(freePort, false);

                    NETPlayClient.PLAY_SetVisibleDecodeCallBack(freePort, _fCbDecode, IntPtr.Zero);
                    NETPlayClient.PLAY_Play(freePort, NetPlayHwnd);


                    // Info
                    stuInfo.stStartTime = NET_TIME.FromDateTime(startTime);
                    stuInfo.stStopTime = NET_TIME.FromDateTime(endTime);
                    stuInfo.cbDownLoadPos = null;
                    stuInfo.dwPosUser = IntPtr.Zero;
                    stuInfo.fDownLoadDataCallBack = fDataCallBack;
                    stuInfo.dwDataUser = IntPtr.Zero;
                    stuInfo.nPlayDirection = 0;
                    stuInfo.nWaittime = m_WaitTime;


                    PlaybackId =
                        NETClient.PlayBackByTime(m_LoginID, ChannelTreeModel.ChannelNo - 1, stuInfo, ref stuOut);
                    if (IntPtr.Zero == PlaybackId)
                    {
                        var statusMessage = Helpers.GetDvrStatus(ChannelTreeModel.Tag.Dvr.Status);
                        _log.Error($"PlaybackBox PlayBackByTime() Không phát được video: " + message);
                        message = $"Xem cam lỗi: Không phát được video. \nTrạng thái đầu thu: {statusMessage}.";
                        if (statusMessage == "Main connection failed")
                        {
                            message = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                        }
                        else if (statusMessage == "Inactive")
                        {
                            message = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                        }

                        return false;
                    }
                    else
                    {
                        HandlePause();
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("PlayBackPayLoad Error: " + ex.Message);
                return false;
            }
        }

        #region Play Control

        public void HandleStop()
        {
            if (PlaybackId != IntPtr.Zero)
            {
                NETClient.PlayBackControl(PlaybackId, PlayBackType.Stop);
                PlaybackId = IntPtr.Zero;
            }

            if (PlayPort != 0)
            {
                // var a = NETPlayClient.PLAY_Stop(PlayPort);
                NETPlayClient.PLAY_CloseStream(PlayPort);
                NETPlayClient.PLAY_ReleasePort(PlayPort);
                PlayPort = 0;
            }

            m_IsPause = false;
            startTs = 0;
            currentTs = 0;
            currentTimelineDateTime = startTime;
            tickDateTime = startTime;
            tick = 0;
            NetPlayPlayback_pictureBox.Invoke(new Action(() => { NetPlayPlayback_pictureBox.Refresh(); }));
        }

        public void HandlePause()
        {
            if (PlaybackId != IntPtr.Zero)
            {
                m_IsPause = true;
                NETClient.PlayBackControl(PlaybackId, PlayBackType.Pause);
                NETPlayClient.PLAY_Pause(PlayPort, true);
            }
        }

        public void HandlePlay()
        {
            if (PlaybackId != IntPtr.Zero)
            {
                SetFetching(false);
                SetStandBy(false);
                SetPlaying(true);
                m_IsPause = false;


                NETClient.PlayBackControl(PlaybackId, PlayBackType.Play);
                NETPlayClient.PLAY_Pause(PlayPort, false);
                if (IsZooming)
                {
                    ZoomInPlay();
                }
            }
        }

        public void HandleSetSpeed(float speed, PlayBackType type, int times)
        {
            if (PlaybackId != IntPtr.Zero)
            {
                NETClient.PlayBackControl(PlaybackId, PlayBackType.Normal);
                for (int i = 0; i < times; i++)
                {
                    NETClient.PlayBackControl(PlaybackId, type);
                }

                this.MySpeed = speed;
            }

            if (this.PlayPort != 0)
            {
                NETPlayClient.PLAY_SetPlaySpeed(PlayPort, speed);
            }
        }

        #endregion


        public void ClearLiveBox()
        {
            if (_lastLogActionInfo != null && string.IsNullOrEmpty(_logId) == false)
            {
                _lastLogActionInfo.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _lastLogActionInfo.EndPlaybackAt = tickDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                _ = MainWindow.Instance.HandleLogAction(LogActionType.Playback, _lastLogActionInfo,
                    _logId);
                _lastLogActionInfo = null;
                _logId = string.Empty;
            }
            if (PlaybackId != IntPtr.Zero)
            {
                NETClient.PlayBackControl(PlaybackId, PlayBackType.Stop);
                // NETPlayClient.PLAY_Stop(PlayPort);
                NETPlayClient.PLAY_CloseStream(PlayPort);
                NETPlayClient.PLAY_ReleasePort(PlayPort);
                PlaybackId = IntPtr.Zero;
                m_LoginID = IntPtr.Zero;
            }

            PlayPort = 0;
            if (ChannelTreeModel != null)
            {
                ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                ChannelTreeModel.IsChecked = false;
                ChannelTreeModel = null;
            }

            if (PlaybackPage.Instance.layout_playback_setting != "1x1")
            {
                searchDateTime = DateTime.Now;
            }

            videoTimeArray.Clear();
            IsAllowZoom = false;
            SetShowAction(false, "");
            SetFetching(false);
            SetPlaying(false);
            SetErrorMessage(false, "");
            IsZooming = false;
            AllowMoving = false;
            isRunPlaying = false;
            BoxInfoStr = "";
            MySpeed = 1;
            if (PlaybackPage.Instance.CurrentSelectedPlaybackBox != null)
            {
                if (PlaybackPage.Instance.CurrentSelectedPlaybackBox.RowIndex == RowIndex &&
                    PlaybackPage.Instance.CurrentSelectedPlaybackBox.ColumnIndex == ColumnIndex)
                {
                    PlaybackPage.Instance.HandleShowVideoTimeLine(videoTimeArray);
                    Dispatcher.Invoke(() =>
                    {
                        if (PlaybackPage.Instance.layout_playback_setting != "1x1")
                        {
                            PlaybackPage.Instance.SelectedDateTime = DateTime.Now;
                        }

                        PlaybackPage.Instance.play_button.IsEnabled = false;
                        PlaybackPage.Instance.stop_button.IsEnabled = false;
                    });
                }
            }
        }

        private void PlayBackStandBy_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PlaybackPage.Instance.HandleSelectPlaybackBox(RowIndex, ColumnIndex);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
        }


        private bool QueryFile(DateTime startTime, DateTime endTime, ref NET_RECORDFILE_INFO[] infos, ref int fileCount)
        {
            var startOfDay = new DateTime(startTime.Year, startTime.Month, startTime.Day, 0, 0, 0);
            var endOfDay = new DateTime(startTime.Year, startTime.Month, startTime.Day, 23, 59, 59);
            //set stream type 设置码流类型
            EM_STREAM_TYPE streamType = (EM_STREAM_TYPE)1;
            IntPtr pStream = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)));
            Marshal.StructureToPtr((int)streamType, pStream, true);
            NETClient.SetDeviceMode(m_LoginID, EM_USEDEV_MODE.RECORD_STREAM_TYPE, pStream);
            //query record file 查询录像文件
            bool ret = NETClient.QueryRecordFile(m_LoginID, ChannelTreeModel.ChannelNo - 1, EM_QUERY_RECORD_TYPE.ALL,
                startOfDay, endOfDay, null, ref infos, ref fileCount, m_WaitTime, false);
            if (false == ret)
            {
                return false;
            }

            return true;
        }

        public void CaptureImage()
        {
            if (PlaybackId != IntPtr.Zero)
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
                    System.Windows.MessageBox.Show(NETPlayClient.PLAY_GetLastErrorEx().ToString());
                    return;
                }

                MainWindow.Instance.HandleLogAction(LogActionType.Capture_Photo,
                    new LogActionInfo()
                    {
                        ChannelId = $"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.ChannelNo}",
                        DvrIds = new List<string>() {ChannelTreeModel.Tag.Dvr.Id},
                        ChannelIds  = new List<string>() {$"{ChannelTreeModel.Tag.Dvr.StationId}_{ChannelTreeModel.Tag.Dvr.DvrNo}_{ChannelTreeModel.ChannelNo}"},
                        Version = MainWindow.AppVersion, Platform = "app_desktop"
                    }, string.Empty);
                var newFilePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day,
                    now.Hour, now.Minute, now.Second) + "_ghtk_" + ".jpg";
                var finalImage = MainWindow.InsertTextIntoImage(MainWindow.LoadImage(filePath), MainWindow.user.info.username, new System.Windows.Point(20, 20), new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 255, 255, 255)),
                    16);
                MainWindow.SaveRenderTargetBitmapToFile(finalImage, newFilePath);
                File.Delete(filePath);
                var boxInfoStr = GetBoxInfo();
                MainWindow.viewCaptureImageModal.SetData(finalImage, path, boxInfoStr);
            }
        }


        public void ZoomInPlay()
        {
            var chaWidth = NetPlayPlayback_pictureBox.Width;
            var chaHeight = NetPlayPlayback_pictureBox.Height;
            if (preParentHeight > 0 && preParentWidth > 0 && IsZooming)
            {
                if (chaHeight != preParentHeight || chaWidth != preParentWidth)
                {
                    // 500 => 1000 => 1px ở pre => 2px
                    var perWidth = (float)chaWidth / (float)preParentWidth;
                    var perHeight = (float)chaHeight / (float)preParentHeight;
                    zoomRect.X = (int)((float)zoomRect.X * perWidth);
                    zoomRect.Y = (int)((float)zoomRect.Y * perHeight);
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

                zoomRect.X += (int)deltaX1;
                zoomRect.Y += (int)deltaY1;
                p2.X += (int)deltaX1;
                p2.Y += (int)deltaY1;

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

                currentZoomRect.nLeft = zoomRect.X * displayWidth / (int)chaWidth;
                currentZoomRect.nTop = zoomRect.Y * displayHeight / (int)chaHeight;

                currentZoomRect.nRight = (zoomRect.X + pWidth) * displayWidth / (int)chaWidth;
                currentZoomRect.nBottom = (zoomRect.Y + pHeight) * displayHeight / (int)chaHeight;
            }
            else
            {
                currentZoomRect.nLeft = zoomRect.X * displayWidth / (int)chaWidth;
                currentZoomRect.nTop = zoomRect.Y * displayHeight / (int)chaHeight;

                currentZoomRect.nRight = (zoomRect.X + pWidth) * displayWidth / (int)chaWidth;
                currentZoomRect.nBottom = (zoomRect.Y + pHeight) * displayHeight / (int)chaHeight;
                NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, NetPlayHwnd, false);
                IsZooming = true;
                AllowMoving = true;
                preParentWidth = chaWidth;
                preParentHeight = chaHeight;
            }

            NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, NetPlayHwnd, true);
            NETPlayClient.PLAY_RigisterDrawFunEx(PlayPort, 0, fDrawCBFunEx, IntPtr.Zero);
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


        public void SetFetching(bool fetching)
        {
            IsFetching = fetching;
        }

        public void SetStandBy(bool standBy)
        {
            IsStandBy = standBy;
        }

        public void SetPlaying(bool playing)
        {
            IsPlaying = playing;
            if (IsPlaying)
            {
                SetErrorMessage(false, "");
            }
        }

        public void SetShowAction(bool showAction, string message)
        {
            IsShowAction = showAction;
            BoxInfoStr = message;
        }

        public void SetErrorMessage(bool showError, string message)
        {
            IsError = showError;
            ErrorMessage = message;
            SetStandBy(false);
            if (IsError)
            {
                Dispatcher.Invoke(() =>
                {
                    if (PlaybackPage.Instance.CurrentSelectedPlaybackBox != null)
                    {
                        if (PlaybackPage.Instance.CurrentSelectedPlaybackBox.RowIndex == RowIndex &&
                            PlaybackPage.Instance.CurrentSelectedPlaybackBox.ColumnIndex == ColumnIndex)
                        {
                            PlaybackPage.Instance.pause_button.Visibility = Visibility.Collapsed;
                            PlaybackPage.Instance.play_button.Visibility = Visibility.Visible;
                            PlaybackPage.Instance.play_button.IsEnabled = true;
                            PlaybackPage.Instance.stop_button.IsEnabled = false;
                        }
                    }
                });
            }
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
                    NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0, currentZoomRect, NetPlayHwnd, false);
                    NETPlayClient.PLAY_SetDisplayRegion(PlayPort, 0,
                        new NET_RECT() { nLeft = 0, nTop = 0, nBottom = displayHeight, nRight = displayWidth },
                        NetPlayHwnd, true);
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

        private void HandleOpenContextMenu()
        {
            System.Windows.Controls.ContextMenu cm =
                this.FindResource("PlaybackActionMenu") as System.Windows.Controls.ContextMenu;
            cm.PlacementTarget = PlayBackVideo;
            PlaybackContextMenuDataSource.Clear();
            if (this.IsPlaying)
            {
                // Đang play
                var turnOffOneItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", Box = this };
                var turnOffAllItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", Box = this };
                var captureItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CAPTURE, Header = "Chụp ảnh", Box = this };
                PlaybackContextMenuDataSource = new ObservableCollection<PlaybackContextMenuItem>
                {
                    turnOffOneItem,
                    turnOffAllItem,
                    captureItem
                };

                if (IsFull)
                {
                    var exitFullScreenItem = new PlaybackContextMenuItem
                    {
                        Name = PlayBackContextMenuAction.EXIT_FULL_SCREEN, Header = "Thoát toàn màn hình", Box = this
                    };
                    PlaybackContextMenuDataSource.Add(exitFullScreenItem);
                }
                else
                {
                    var goFullScreenItem = new PlaybackContextMenuItem
                        { Name = PlayBackContextMenuAction.GO_FULL_SCREEN, Header = "Toàn màn hình", Box = this };
                    PlaybackContextMenuDataSource.Add(goFullScreenItem);
                }

                if (ChannelTreeModel.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW))
                {
                    var removeFromOverviewCam = new PlaybackContextMenuItem
                    {
                        Name = PlayBackContextMenuAction.REMOVE_OVERVIEW, Header = "Xóa khỏi camera hành chính",
                        Box = this
                    };
                    PlaybackContextMenuDataSource.Add(removeFromOverviewCam);
                }
                else
                {
                    var addToOverviewCam = new PlaybackContextMenuItem
                    {
                        Name = PlayBackContextMenuAction.ADD_OVERVIEW, Header = "Thêm vào camera hành chính", Box = this
                    };
                    PlaybackContextMenuDataSource.Add(addToOverviewCam);
                }


                cm.ItemsSource = PlaybackContextMenuDataSource;
                cm.IsOpen = true;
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


        #region PictureBox Event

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
        }

        private void PictureBox_MouseDoubleClick()
        {
            Dispatcher.Invoke(() => { HandleDoubleClickScreen(); });
            isMouseDown = false;
        }

        private void PictureBox_ClickTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            _inDoubleClick = false;
            _clickTimer.Stop();
            _singleClickAction();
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
                    var chaWidth = NetPlayPlayback_pictureBox.Width;
                    var chaHeight = NetPlayPlayback_pictureBox.Height;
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
            PlaybackPage.Instance.HandleSelectPlaybackBox(RowIndex, ColumnIndex);
            if (e.Button == MouseButtons.Right) return;
            isMouseUp = false;
            _pictureBoxMouseEventArgs = e;
            if (IsZooming)
            {
                PictureBox_MouseSingleClick();
                return;
            }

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
            var location = new Point()
            {
                X = e.Location.X - (SystemInformation.DoubleClickSize.Width / 2),
                Y = e.Location.Y - (SystemInformation.DoubleClickSize.Height / 2),
            };
            _doubleClickArea = new Rectangle(location, SystemInformation.DoubleClickSize);
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMouseDown && PlaybackId != IntPtr.Zero)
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

        private void PictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                PlaybackPage.Instance.HandleSelectPlaybackBox(RowIndex, ColumnIndex);
                HandleOpenContextMenu();
            }
        }

        #endregion


        private void UserControl_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PlaybackPage.Instance.HandleSelectPlaybackBox(RowIndex, ColumnIndex);
        }
    }
}