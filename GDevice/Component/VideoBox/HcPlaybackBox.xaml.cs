using GDevice.Common.BusinessModel;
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
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using GDevice.Common.Dto;
using static GDevice.Common.Utils.Constants;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Drawing.Color;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;
using Pen = System.Drawing.Pen;
using Point = System.Drawing.Point;
using Rectangle = System.Drawing.Rectangle;

namespace GDevice.Component.VideoBox
{
    /// <summary>
    /// Interaction logic for HcPlaybackBox.xaml
    /// </summary>
    public partial class HcPlaybackBox : INotifyPropertyChanged
    {
        private string _logId;
        private LogActionInfo _lastLogActionInfo;

        #region Notify Setup Region

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        #endregion

        private static log4net.ILog _log = log4net.LogManager.GetLogger(typeof(PlaybackBox));

        #region Field 字段

        private const int m_WaitTime = 10000;

        private IntPtr m_LoginID = IntPtr.Zero;
        private NET_DEVICEINFO_Ex m_DeviceInfo;
        private DateTime m_EndTime;

        public bool m_IsPause = false;

        public PlaybackBoxInfo info = new PlaybackBoxInfo();

        #endregion

        public System.Windows.Forms.PictureBox NetPlayPlayback_pictureBox = new PictureBox();
        public int column_index = 0;
        public int row_index = 0;
        public DateTime searchDateTime { get; set; } = DateTime.Now;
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


        public List<VideoTime> videoTimeArray = new List<VideoTime>();


        public DrawPen SmallPen = new()
        {
            DrawFont = new Font("Arial", 6),
            DrawBrush = new SolidBrush(Color.White),
            PositionX = 5,
            PositionY = 5,
        };

        public DrawPen BigPen = new()
        {
            DrawFont = new Font("Arial", 10),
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

        public int boxIndex = 0;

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
        private DateTime tickDateTime { get; set; }
        private long tick = 0;

        public HcPlaybackBox()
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
                if (HcPage.instance.currentSelectedPlaybackBox != this) return;
                if (MainWindow.CTimer.ElapsedMilliseconds > tick)
                {
                    tick = MainWindow.CTimer.ElapsedMilliseconds + 1000;
                    Dispatcher.Invoke(new Action(() =>
                    {
                        if (m_IsPause) return;
                        if (HcPage.instance.isPause) return;
                        double timeOffset = (((int)tickDateTime.Hour) * 60 + (int)tickDateTime.Minute) * 60 +
                                            (int)tickDateTime.Second;
                        HcPage.instance.playBackProgressBar.Value = timeOffset;
                        HcPage.instance.CurrentTimePicker.Value = new DateTime(_now.Year, _now.Month, _now.Day,
                            tickDateTime.Hour, tickDateTime.Minute, tickDateTime.Second);
                    }));
                }
            }
            catch (Exception ex)
            {
                _log.Error("FCbDecode: " + ex.Message);
            }
        }


        private void DrawCbCallBackEx(int port, IntPtr hdc, IntPtr dwUser)
        {
            if (HcPage.instance.currentSelectedPlaybackBox != this) return;
            if (port == 0) return;
            if (hdc != IntPtr.Zero)
            {
                var drawPen = IsFull ? BigPen : SmallPen;
                var pen = Graphics.FromHdc(hdc);

                pen.DrawString(MainWindow.user.info.username, drawPen.DrawFont, drawPen.DrawBrush, drawPen.PositionX,
                    drawPen.PositionY);

                if (IsAllowZoom && (zoomRect.Width > 0 || zoomRect.Height > 0))
                {
                    pen.DrawRectangle(redPen, zoomRect);
                }
            }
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


        public void HandleDoubleClickScreen()
        {
            if (string.IsNullOrEmpty(info.ProcessId)) return;
            preParentHeight = NetPlayPlayback_pictureBox.Height;
            preParentWidth = NetPlayPlayback_pictureBox.Width;

            if (IsFull)
            {
                // Cho nhỏ lại
                IsFull = false;
                HcPage.instance.PlaybackFullScreenPanel.Children.Clear();
                HcPage.instance.PlaybackContentPanel.Visibility = Visibility.Visible;
                HcPage.instance.PlaybackFullScreenPanel.Visibility = Visibility.Collapsed;
                HcPage.instance.PlaybackContentPanel.Children.Insert(boxIndex, this);
            }
            else
            {
                // Phóng to ra
                IsFull = true;
                HcPage.instance.PlaybackContentPanel.Children.Remove(this);
                HcPage.instance.PlaybackContentPanel.Visibility = Visibility.Collapsed;
                HcPage.instance.PlaybackFullScreenPanel.Visibility = Visibility.Visible;
                HcPage.instance.PlaybackFullScreenPanel.Children.Clear();
                HcPage.instance.PlaybackFullScreenPanel.Children.Add(this);
                HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
            }
        }


        public async void RunPlay(double seekTime)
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
            var statusMessage = Helpers.GetDvrStatus(info.ChannelModel.Parent.status);
            var boxInfoStr =
                $"{info.ChannelModel.Channel_Name} ({info.ChannelModel.Parent.station_name} - {info.ChannelModel.Parent.dvr_name})";
            var message = "";
            var deviceInfo = await MainWindow.LoginWithHighLevelSecurityEx(new DvrDto()
            {
                PublicIp = info.ChannelModel.Parent.public_ip,
                Username = info.ChannelModel.Parent.username,
                Password = info.ChannelModel.Parent.password,
                LocalIp = info.ChannelModel.Parent.local_ip, PublicPortTcp = info.ChannelModel.Parent.public_port_tcp,
                LocalPortTcp = info.ChannelModel.Parent.local_port_tcp
            });
            if (IntPtr.Zero != deviceInfo.loginId)
            {
                m_LoginID = deviceInfo.loginId;
                var earliest_storage_date = "";
                var dvr = info.ChannelModel.Parent;
                if (dvr.earliest_storage_date != null)
                {
                    earliest_storage_date = ((DateTimeOffset)dvr.earliest_storage_date.Value).ToLocalTime().DateTime
                        .ToString("dd/MM");
                }

                dvr.DvrNameDisplay = $"{dvr.dvr_name} [{dvr.Channels.Count}] /";
                if (!string.IsNullOrEmpty(earliest_storage_date))
                {
                    dvr.DvrNameDisplay += $" [{earliest_storage_date}]";
                }

                dvr.DvrNameDisplay += $" {Helpers.GetDvrStatus(1)}";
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

                _lastLogActionInfo = new LogActionInfo()
                {
                    Version = MainWindow.AppVersion,
                    Platform = "app_desktop",
                    ChannelIds = new List<string>(),
                    DvrIds = new List<string>(),
                    StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    PlaybackAt = startTime.ToString("yyyy-MM-dd HH:mm:ss")
                };
                _lastLogActionInfo.DvrIds.Add(info.ChannelModel.Parent._id);
                _lastLogActionInfo.ChannelIds.Add(
                    $"{info.ChannelModel.Parent.station_id}_{info.ChannelModel.Parent.dvr_no}_{info.ChannelModel.Channel_No}");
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
                if (freePort != 0 && !string.IsNullOrEmpty(info.ProcessId))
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


                    PlaybackId = NETClient.PlayBackByTime(m_LoginID, info.ChannelModel.Channel_No - 1, stuInfo,
                        ref stuOut);
                    if (IntPtr.Zero == PlaybackId)
                    {
                        var statusMessage = Helpers.GetDvrStatus(info.ChannelModel.Parent.status);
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
                        if (this.info.ChannelModel.AdminChecked.Tagged == 1)
                        {
                            this.Dispatcher.BeginInvoke((Action)(() =>
                            {
                                this.AddTagButton.Background = Brushes.DimGray;
                            }));
                        }

                        if (this.info.ChannelModel.AdminChecked.Passed == 1)
                        {
                            this.Dispatcher.BeginInvoke((Action)(() =>
                            {
                                this.ConfirmButton.Background = Brushes.DimGray;
                            }));
                        }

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
                // NETPlayClient.PLAY_Stop(PlayPort);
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
            if (info.ChannelModel != null)
            {
                info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                info.ChannelModel.IsChecked = false;
            }

            info.Dvr_id = "";
            info.Channel = "";
            info.ProcessId = "";
            info.Port = "";
            searchDateTime = DateTime.Now;
            videoTimeArray.Clear();
            IsAllowZoom = false;
            SetShowAction(false, "");
            SetFetching(false);
            SetPlaying(false);
            SetErrorMessage(false, "");
            this.Dispatcher.BeginInvoke((Action)(() =>
            {
                this.AddTagButton.Background = Helpers.HexToSolidColor("#069255");
                this.ConfirmButton.Background = Helpers.HexToSolidColor("#069255");
            }));
            IsZooming = false;
            AllowMoving = false;
            isRunPlaying = false;
            BoxInfoStr = "";
            MySpeed = 1;
            if (HcPage.instance.currentSelectedPlaybackBox != null)
            {
                if (HcPage.instance.currentSelectedPlaybackBox.row_index == row_index &&
                    HcPage.instance.currentSelectedPlaybackBox.column_index == column_index)
                {
                    HcPage.instance.HandleShowVideoTimeLine(videoTimeArray);
                    Dispatcher.Invoke(() =>
                    {
                        HcPage.instance.SelectedDateTime = DateTime.Now;
                        HcPage.instance.play_button.IsEnabled = false;
                        HcPage.instance.stop_button.IsEnabled = false;
                    });
                }
            }
        }

        private void PlayBackStandBy_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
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
            bool ret = NETClient.QueryRecordFile(m_LoginID, info.ChannelModel.Channel_No - 1, EM_QUERY_RECORD_TYPE.ALL,
                startOfDay, endOfDay, null, ref infos, ref fileCount, m_WaitTime, false);
            if (false == ret)
            {
                return false;
            }

            return true;
        }

        public BitmapImage CaptureImage()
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
                    return null;
                }

                MainWindow.Instance.HandleLogAction(LogActionType.Capture_Photo, new LogActionInfo()
                {
                    ChannelId = $"{info.ChannelModel.Parent.station_id}_{info.ChannelModel.Parent.dvr_no}_{info.ChannelModel.Channel_No}",
                    DvrIds = new List<string>() {info.ChannelModel.Parent._id},
                    ChannelIds = new List<string>() { $"{info.ChannelModel.Parent.station_id}_{info.ChannelModel.Parent.dvr_no}_{info.ChannelModel.Channel_No}" }, Version = MainWindow.AppVersion, Platform = "app_desktop"
                }, string.Empty);
                Bitmap image = new(filePath);
                var newFilePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day,
                    now.Hour, now.Minute, now.Second) + "_ghtk_" + ".jpg";
                image.Save(newFilePath);
                image.Dispose();
                File.Delete(filePath);
                return new BitmapImage(new Uri(newFilePath));
            }

            return null;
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
                    if (HcPage.instance.currentSelectedPlaybackBox != null)
                    {
                        if (HcPage.instance.currentSelectedPlaybackBox.row_index == row_index &&
                            HcPage.instance.currentSelectedPlaybackBox.column_index == column_index)
                        {
                            HcPage.instance.pause_button.Visibility = Visibility.Collapsed;
                            HcPage.instance.play_button.Visibility = Visibility.Visible;
                            HcPage.instance.play_button.IsEnabled = false;
                            HcPage.instance.stop_button.IsEnabled = false;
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
            if (IsPlaying == false)
            {
                // Đang không play
                var turnOffOneItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", HcBox = this };
                var turnOffAllItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", HcBox = this };
                PlaybackContextMenuDataSource = new ObservableCollection<PlaybackContextMenuItem>
                {
                    turnOffOneItem,
                    turnOffAllItem,
                };
                cm.ItemsSource = PlaybackContextMenuDataSource;
                cm.IsOpen = true;
            }
            else
            {
                // Đang play
                var turnOffOneItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", HcBox = this };
                var turnOffAllItem = new PlaybackContextMenuItem
                    { Name = PlayBackContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", HcBox = this };

                PlaybackContextMenuDataSource = new ObservableCollection<PlaybackContextMenuItem>
                {
                    turnOffOneItem,
                    turnOffAllItem,
                };
                if (IsFull)
                {
                    var exitFullScreenItem = new PlaybackContextMenuItem
                    {
                        Name = PlayBackContextMenuAction.EXIT_FULL_SCREEN, Header = "Thoát toàn màn hình", HcBox = this
                    };
                    PlaybackContextMenuDataSource.Add(exitFullScreenItem);
                }
                else
                {
                    var goFullScreenItem = new PlaybackContextMenuItem
                        { Name = PlayBackContextMenuAction.GO_FULL_SCREEN, Header = "Toàn màn hình", HcBox = this };
                    PlaybackContextMenuDataSource.Add(goFullScreenItem);
                }

                cm.ItemsSource = PlaybackContextMenuDataSource;
                cm.IsOpen = true;
            }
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
            Dispatcher.Invoke(HandleDoubleClickScreen);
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
            HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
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
                HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
                HandleOpenContextMenu();
            }
        }

        #endregion


        private void UserControl_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
        }

        private void AddTagButton_Click(object sender, RoutedEventArgs e)
        {
            if (HcPage.instance.AddTagModal != null)
            {
                HcPage.instance.AddTagModal.Close();
            }

            HcPage.instance.AddTagModal = new AddTagHcModal();
            if (m_IsPause)
            {
                var bitmapSource = this.CaptureImage();
                if (bitmapSource == null) return;
                if (info.ChannelModel.Parent.station_id != null)
                    HcPage.instance.AddTagModal.SetData(bitmapSource, info.ChannelModel.Parent.station_id.Value,
                        info.ChannelModel.Id, info.ChannelModel.Channel_Name);
                HcPage.instance.AddTagModal.Show();
            }
            else
            {
                var startTime = tickDateTime;
                var endTime = tickDateTime.AddSeconds(31);
                HcPage.instance.AddTagModal.SetVideoData(info.ChannelModel.Parent.station_id.Value, m_LoginID,
                    info.ChannelModel.Channel_No, startTime, endTime, info.ChannelModel.Id,
                    info.ChannelModel.Channel_Name);
                HcPage.instance.AddTagModal.Show();
            }
        }


        private void Grid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            HcPage.instance.HandleSelectPlaybackBox(row_index, column_index);
            HandleOpenContextMenu();
        }

        private void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (info.ChannelModel == null) return;
            var channelId = $"{DateTime.Now:d}_{info.ChannelModel.Id}";
            if (HcPage.instance.ConfirmTagString.Contains(channelId) == false)
            {
                HcPage.instance.ConfirmTagString += channelId + "\n";
            }

            File.WriteAllText("hcConfirmHistory", HcPage.instance.ConfirmTagString);
            HcPage.instance.ChangeConfirmTagButton(info.ChannelModel.Id);
        }
    }
}