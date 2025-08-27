using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Page;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Vlc.DotNet.Core;
using Vlc.DotNet.Core.Interops.Signatures;
using Vlc.DotNet.Wpf;
using static GDevice.Common.Utils.Constants;

namespace GDevice.Component.VideoBox
{
    /// <summary>
    /// Interaction logic for TruckPlaybackBox.xaml
    /// </summary>
    public partial class TruckPlaybackBox : UserControl, INotifyPropertyChanged

    {
        public int RowIndex { get; set; }

        public int ColIndex { get; set; }

        public int BoxIndex { get; set; }

        public bool IsFull { get; set; }

        public bool IsMouseDown { get; set; }

        public bool IsMouseUp { get; set; }

        public TruckCameraModel TruckCameraModel { get; set; }

        public string Sn { get; set; }

        public int PlayPort { get; set; }

        public IntPtr Hwnd { get; set; }

        public LiveBoxInfo Info { get; set; }



        private DateTime _lastClick;
        private System.Drawing.Rectangle _doubleClickArea;
        private bool _inDoubleClick;
        private TimeSpan _doubleClickMaxTime;
        private Action _doubleClickAction;
        private Action _singleClickAction;
        private Timer _clickTimer;
        private Brush _IsSelect = Helpers.HexToSolidColor("#FF707070");
        private string _boxInfoStr = "";
        private bool _isError;
        private string _errorMessage = "";
        private bool _isFetching;
        private bool _isPlaying;
        private bool _isShowAction;
        private bool _isShowClose;
        private VlcControl MyControl;

        public DateTime searchDateTime = DateTime.Now;
        public List<VideoTime> videoTimeArray = new List<VideoTime>();
        public bool m_IsPause = false;
        public System.Timers.Timer my_timer = new System.Timers.Timer();


        NET_RECT currentZoomRect;
        bool AllowMoving = false;

        System.Drawing.Rectangle zoomRect = new(0, 0, 0, 0);

        int pWidth = 0;
        int pHeight = 0;
        Point pm1;
        Point pm2;

        Point p1;
        Point p2;

        private System.Drawing.Graphics gr;
        static System.Drawing.Pen redPen = new(System.Drawing.Color.Red, 1);

        private fDrawCBFunEx fDrawCBFunEx;
        public DrawPen SmallPen = new()
        {
            DrawFont = new System.Drawing.Font("Arial", 6),
            DrawBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White),
            PositionX = 5,
            PositionY = 5,
        };
        public DrawPen BigPen = new()
        {
            DrawFont = new System.Drawing.Font("Arial", 10),
            DrawBrush = new System.Drawing.SolidBrush(System.Drawing.Color.White),
            PositionX = 15,
            PositionY = 15,
        };



        private bool _isAllowZoom = false;
        public bool IsAllowZoom
        {
            get => _isAllowZoom; set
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
            get => _isZooming; set
            {
                if (_isZooming != value)
                {
                    _isZooming = value;
                    NotifyPropertyChanged("IsZooming");
                }
            }
        }

        private bool _isStandBy = false;
        public bool IsStandBy
        {
            get => _isStandBy; set
            {
                if (_isStandBy != value)
                {
                    _isStandBy = value;
                    NotifyPropertyChanged("IsStandBy");
                }
            }
        }

        public Brush IsSelect
        {
            get =>
                this._IsSelect;
            set
            {
                if (value != this._IsSelect)
                {
                    this._IsSelect = value;
                    this.NotifyPropertyChanged("IsSelect");
                }
            }
        }

        public string BoxInfoStr
        {
            get =>
                this._boxInfoStr;
            set
            {
                if (this._boxInfoStr != value)
                {
                    this._boxInfoStr = value;
                    this.NotifyPropertyChanged("BoxInfoStr");
                }
            }
        }

        public bool IsError
        {
            get =>
                this._isError;
            set
            {
                if (this._isError != value)
                {
                    this._isError = value;
                    this.NotifyPropertyChanged("IsError");
                }
            }
        }

        public string ErrorMessage
        {
            get =>
                this._errorMessage;
            set
            {
                if (this._errorMessage != value)
                {
                    this._errorMessage = value;
                    this.NotifyPropertyChanged("ErrorMessage");
                }
            }
        }

        public bool IsFetching
        {
            get =>
                this._isFetching;
            set
            {
                if (this._isFetching != value)
                {
                    this._isFetching = value;
                    if (value)
                    {
                        this.IsError = false;
                        this.ErrorMessage = "";
                    }
                    this.NotifyPropertyChanged("IsFetching");
                }
            }
        }

        public bool IsPlaying
        {
            get =>
                this._isPlaying;
            set
            {
                if (this._isPlaying != value)
                {
                    this._isPlaying = value;
                    this.NotifyPropertyChanged("IsPlaying");
                }
            }
        }

        public bool IsShowAction
        {
            get =>
                this._isShowAction;
            set
            {
                if (this._isShowAction != value)
                {
                    this._isShowAction = value;
                    this.NotifyPropertyChanged("IsShowAction");
                }
            }
        }

        public bool IsShowClose
        {
            get =>
                this._isShowClose;
            set
            {
                if (this._isShowClose != value)
                {
                    this._isShowClose = value;
                    this.NotifyPropertyChanged("IsShowClose");
                }
            }
        }

        public System.Windows.Forms.PictureBox RealPictureBox;
        public double currentSeekTime { get; set; }
        public DateTime startTime;
        public DateTime endTime;


        private List<string> SubIds = new List<string>();

        public string PlayHandleId { get; set; }

        private DateTime _now = DateTime.Now;

        private Dictionary<string, string> PlayHandleHolder = new Dictionary<string, string>();

        private double _lastSelected = 0;
        private double _delaySelectedTimeStamp = 1000;

        private bool _isBeginningStream = false;
        private Timer _beginStreamTimer;

        public TruckPlaybackBox()
        {
            InitializeComponent();
            fDrawCBFunEx = new fDrawCBFunEx(DrawCBCallBackEx);
            my_timer.Interval = 1000f;
            my_timer.Elapsed += new System.Timers.ElapsedEventHandler(my_timer_Elapsed);

            _doubleClickMaxTime = TimeSpan.FromMilliseconds(System.Windows.Forms.SystemInformation.DoubleClickTime);

            _clickTimer = new System.Timers.Timer();
            _clickTimer.Interval = System.Windows.Forms.SystemInformation.DoubleClickTime;
            _clickTimer.Elapsed += new System.Timers.ElapsedEventHandler(PictureBox_ClickTimer_Elapsed);
            _singleClickAction = () => PictureBox_MouseSingleClick();
            _doubleClickAction = () => PictureBox_MouseDoubleClick();

            _beginStreamTimer = new();
            _beginStreamTimer.Interval = 30000;
            _beginStreamTimer.Elapsed += _beginStreamTimer_Elapsed;
        }

        private double _playedTime;

        private void _beginStreamTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_isBeginningStream)
            {
                this.SetFetching(false);
                this.SetError(true, "Không kết nối được camera");
                this.EndStreamAndClosePort();
            }
        }

        private void DrawCBCallBackEx(int port, IntPtr hdc, IntPtr dwUser)
        {
            if (hdc != IntPtr.Zero)
            {
                try
                {
                    gr = System.Drawing.Graphics.FromHdc(hdc);
                    var drawPen = IsFull ? BigPen : SmallPen;
                    gr.DrawString(MainWindow.user.info.username, drawPen.DrawFont, drawPen.DrawBrush, drawPen.PositionX, drawPen.PositionY);
                    if (IsAllowZoom)
                    {
                        var grRec = System.Drawing.Graphics.FromHdc(hdc);
                        grRec.DrawRectangle(redPen, zoomRect);
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine("DrawCBCallBackEx: " + e.Message);
                }
            }

        }
        private void my_timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            return;
            if (TruckCameraModel.SetupPosition == 0)
            {

            }
            if (string.IsNullOrEmpty(streamAxSessionId) == false && IsPlaying)
            {
                _playedTime++;
                var currentOsd = startTime.AddSeconds(_playedTime);
                double timeOffset = (currentOsd.Hour * 60 + currentOsd.Minute) * 60 + currentOsd.Second;
                if (timeOffset == 0) return;
                if (ColIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.ColIndex &&
                    RowIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.RowIndex)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        TruckPlaybackPage.instance.playBackProgressBar.Value = timeOffset;
                        TruckPlaybackPage.instance.CurrentTimePicker.Value = new DateTime(_now.Year, _now.Month, _now.Day, currentOsd.Hour, currentOsd.Minute, currentOsd.Second);
                    }));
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


        public void CaptureImage()
        {
            if (PlayPort != 0)
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "image";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                DateTime now = DateTime.Now;
                string filePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + ".jpg";
                bool ret = NETPlayClient.PLAY_CatchPicEx(PlayPort, filePath, 1);
                if (!ret)
                {
                    System.Windows.MessageBox.Show(NETPlayClient.PLAY_GetLastErrorEx().ToString());
                    return;
                }
             
                var newFilePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + "_ghtk_" + ".jpg";
          
                var finalImage = MainWindow.InsertTextIntoImage(MainWindow.LoadImage(filePath), MainWindow.user.info.username, new System.Windows.Point(20, 20), new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 255, 255, 255)),
                    16);
                MainWindow.SaveRenderTargetBitmapToFile(finalImage, newFilePath);
                File.Delete(filePath);
                var boxInfoStr = $"{TruckCameraModel.StationName} ({TruckCameraModel.LicensePlate} - {TruckCameraModel.CameraName})";
                MainWindow.viewCaptureImageModal.SetData(finalImage, path, boxInfoStr);
            }
        }

        public async void HandleStop()
        {
            my_timer.Stop();
            if (IsPlaying && string.IsNullOrEmpty(streamAxSessionId) == false)
            {
                await MainWindow.Instance.CameraService.ClosureStreamax(streamAxSessionId);
                if (this.MyControl != null)
                {
                    this.MyControl.Dispose();
                    this.MyControl = null;
                    streamAxSessionId = string.Empty;
                    streamAxSessionUrl = string.Empty;
                }
            }
            m_IsPause = false;
        }

        public void HandlePause()
        {
            if (string.IsNullOrEmpty(streamAxSessionId) == false)
            {
                if (this.MyControl != null && this.MyControl.SourceProvider.MediaPlayer != null && this.MyControl.SourceProvider.MediaPlayer.IsPlaying())
                {
                    this.MyControl.SourceProvider.MediaPlayer.Pause();
                }
                m_IsPause = true;
            }
        }
        public void HandlePlay()
        {
            SetFetching(false);
            SetStandBy(false);
            SetPlaying(true);
            m_IsPause = false;
            if (_playedTime > 0)
            {
                this.startTime = startTime.AddSeconds(_playedTime);
                ExecuteStreamMaxLink(startTime, this.endTime);
            }
        }

        public async void ClearLiveBox()
        {
            if (string.IsNullOrEmpty(streamAxSessionId) == false)
            {
                await MainWindow.Instance.CameraService.ClosureStreamax(streamAxSessionId);
                if (this.MyControl != null)
                {
                    this.MyControl.Dispose();
                    this.MyControl = null;
                }
                streamAxSessionId = "";
                streamAxSessionUrl = "";
            }
            if (string.IsNullOrEmpty(this.Sn) == false)
            {
                EndStreamAndClosePort();
            }
            if (this.TruckCameraModel != null)
            {
                this.TruckCameraModel.IsChecked = false;
            }

            _playedTime = 0;
            this.SetShowAction(false, "");
            this.SetFetching(false);
            this.SetPlaying(false);
            this.SetStandBy(false);
            this.SetError(false, "");
            this.videoTimeArray.Clear();
            this.my_timer.Stop();
            if (ColIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.ColIndex &&
                RowIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.RowIndex)
            {
                Dispatcher.Invoke(() =>
                {
                    TruckPlaybackPage.instance.pause_button.Visibility = Visibility.Collapsed;
                    TruckPlaybackPage.instance.stop_button.Visibility = Visibility.Visible;
                    TruckPlaybackPage.instance.stop_button.IsEnabled = false;
                    TruckPlaybackPage.instance.play_button.Visibility = Visibility.Visible;
                });
            }
        }

        private void EndStreamAndClosePort()
        {
            _isBeginningStream = false;
            _beginStreamTimer.Stop();
            var stopBodyCommand = new
            {
                command = "STOP",
                sn = TruckCameraModel.Sn,
                channel = 0

            };
            TruckPlaybackPage.instance.GClient.Client.Send(stopBodyCommand, "/app/playback", new Dictionary<string, string>());
            if (this.SubIds.Count > 0)
            {
                this.SubIds.ForEach(x =>
                {
                    TruckPlaybackPage.instance.GClient.Client.UnSubscribe(x);
                });
            }
            foreach (var item in PlayHandleHolder)
            {
                TruckPlaybackPage.instance.GClient.Client.UnSubscribe(item.Value);

            }
            PlayHandleHolder.Clear();
            if (this.PlayPort != 0)
            {
                // NETPlayClient.PLAY_Stop(this.PlayPort);
                NETPlayClient.PLAY_CloseStream(this.PlayPort);
                NETPlayClient.PLAY_ReleasePort(this.PlayPort);
                this.PlayPort = 0;
            }
            this.PlayHandleId = "";
        }

        private Guid _queryRecordId;
        private List<string> _queryRecordSub = new List<string>();
        private string streamAxSessionId = "";
        private string streamAxSessionUrl = "";


        public DateTime GetBeginOfTimeline()
        {
            if (videoTimeArray.Count == 0) return startTime;
            return videoTimeArray.First().StartTime;
        }


        public async void ExecuteStreamMaxLink(DateTime startTime, DateTime endTime)
        {
            if (TruckCameraModel == null) return;
            if (string.IsNullOrEmpty(streamAxSessionId) == false)
            {
                var closeRes = await MainWindow.Instance.CameraService.ClosureStreamax(streamAxSessionId);
                if (closeRes != null)
                {
                    if (this.MyControl != null)
                    {
                        this.MyControl.Dispose();
                        this.MyControl = null;
                    }
                }
            }
            await this.Dispatcher.Invoke(async () =>
            {
                
                CheckStartTime();

                _playedTime = 0;
                MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
                {
                    Action = LogActionType.Playback,
                    Info = new LogActionInfo()
                    {
                        Version = MainWindow.AppVersion,
                        Platform = "app_desktop",
                        ChannelIds = new List<string>() { $"{TruckCameraModel.StationId}_{TruckCameraModel.LicensePlate}_{TruckCameraModel.SetupPosition}" },
                        PlaybackAt = startTime.ToString("yyyy-MM-dd HH:mm:ss")
                    },

                });
                var getStreamResult = await MainWindow.Instance.CameraService.GetStreamaxPlaybackLink(TruckCameraModel.LicensePlate,
                    TruckCameraModel.SetupPosition, this.startTime, endTime);
                SetFetching(false);
                SetStandBy(false);

                if (getStreamResult.Data == null || getStreamResult.Data.Count == 0 || string.IsNullOrEmpty(getStreamResult.Data.First().Url))
                {
                    var errorMessage = string.IsNullOrEmpty(getStreamResult.Message)
                        ? "Có lỗi khi xem video. Vui lòng thử lại"
                        : getStreamResult.Message;
                    this.SetError(true, errorMessage);
                    return;
                };
                SetPlaying(true);
                var winVer = IntPtr.Size == 4 ? "win-x86" : "win-x64";
                var vlcLibDirectory = new DirectoryInfo($"{Directory.GetCurrentDirectory()}\\libvlc\\{winVer}");

                var options = new string[]
                {
                    // VLC options can be given here. Please refer to the VLC command line documentation.
                    // "--file-logging", "-vvv", "--logfile=Logs.log"
                };
                IsPlaying = true;
                streamAxSessionId = getStreamResult.Data.First().Url.Split(new string[] { "video/" }, StringSplitOptions.None)[1];
                this.PlayBackVideo.Children.Clear();
                this.MyControl = new VlcControl();
                this.PlayBackVideo.Children.Add(MyControl);
                this.MyControl.Visibility = Visibility.Visible;
                this.MyControl.PreviewMouseDoubleClick += MyControl_OnPreviewMouseDoubleClick;
                this.SetShowAction(true, this.TruckCameraModel.CameraName + " [" + this.TruckCameraModel.Sn + "]");
                this.MyControl.SourceProvider.CreatePlayer(vlcLibDirectory, options);
                this.MyControl.SourceProvider.MediaPlayer.PositionChanged -= MediaPlayerOnPositionChanged;
                this.MyControl.SourceProvider.MediaPlayer.PositionChanged += MediaPlayerOnPositionChanged;
                // Load libvlc libraries and initializes stuff. It is important that the options (if you want to pass any) and lib directory are given before calling this method.
                streamAxSessionUrl = getStreamResult.Data.First().Url;
                this.MyControl.SourceProvider.MediaPlayer.Play(streamAxSessionUrl);
                this.my_timer.Start();

            });
            
        }

        public void CheckStartTime()
        {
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
                var newSeekTime = ((((this.searchDateTime.Hour * 60) + this.searchDateTime.Minute) * 60) + this.searchDateTime.Second);
                currentSeekTime = newSeekTime;
                TimeSpan seekTimeSpan = TimeSpan.FromSeconds(currentSeekTime);
                this.startTime = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
            }
        }

        private void MediaPlayerOnPositionChanged(object sender, VlcMediaPlayerPositionChangedEventArgs e)
        {
            var current = TimeSpan.FromMilliseconds(this.MyControl.SourceProvider.MediaPlayer.Time);
            if (string.IsNullOrEmpty(streamAxSessionId) == false && IsPlaying)
            {
                _playedTime = current.TotalSeconds;
                var currentOsd = startTime.AddSeconds(_playedTime);
                double timeOffset = (currentOsd.Hour * 60 + currentOsd.Minute) * 60 + currentOsd.Second;
                if (timeOffset == 0) return;
                if (ColIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.ColIndex &&
                    RowIndex == TruckPlaybackPage.instance.currentSelectedPlaybackBox.RowIndex)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        TruckPlaybackPage.instance.playBackProgressBar.Value = timeOffset;
                        TruckPlaybackPage.instance.CurrentTimePicker.Value = new DateTime(_now.Year, _now.Month, _now.Day, currentOsd.Hour, currentOsd.Minute, currentOsd.Second);
                    }));
                }

            }
        }

        public async Task QueryRecordEx()
        {
            var currentSearchDateTime = searchDateTime;
            var startOfDay = Helpers.StartOfDay(currentSearchDateTime);
            var endOfDay = Helpers.EndOfDay(currentSearchDateTime);
            var historyFileRes = await MainWindow.Instance.CameraService.GetTruckVideoHistoryFile(
                TruckCameraModel.LicensePlate,
                TruckCameraModel.SetupPosition,
                startOfDay.ToString("yyyy-MM-dd HH:mm:ss"), endOfDay.ToString("yyyy-MM-dd HH:mm:ss"));
            if (historyFileRes != null && historyFileRes.Success)
            {
                var listVideo = new List<VideoTime>();
                foreach (var videoTimeDto in historyFileRes.Data)
                {
                    listVideo.Add(new VideoTime()
                    {
                        StartTime = videoTimeDto.StartTime,
                        EndTime = videoTimeDto.EndTime,
                        Length = (videoTimeDto.EndTime - videoTimeDto.StartTime).TotalSeconds,
                    });
                }
                videoTimeArray = listVideo;
            }
            var title = this.GetBoxTitle();
            this.SetShowAction(true, title);
            this.SetStandBy(true);
        }

        private void SetError(bool isError, string errorMessage)
        {
            this.IsError = isError;
            this.ErrorMessage = errorMessage;
        }

        private void SetFetching(bool fetching)
        {
            this.IsFetching = fetching;
        }

        public void SetPlaying(bool playing)
        {
            this.IsPlaying = playing;
        }

        public void SetStandBy(bool standBy)
        {
            IsStandBy = standBy;
        }

        public void SetShowAction(bool showAction, string message)
        {
            this.IsShowAction = showAction;
            this.BoxInfoStr = message;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this._doubleClickMaxTime = TimeSpan.FromMilliseconds((double)(System.Windows.Forms.SystemInformation.DoubleClickTime / 2));
            this._clickTimer = new Timer();
            this._clickTimer.Interval = System.Windows.Forms.SystemInformation.DoubleClickTime;
            this._clickTimer.Elapsed += new ElapsedEventHandler(this.PictureBox_ClickTimer_Elapsed);
            this._singleClickAction = () => this.PictureBox_MouseSingleClick();
            this._doubleClickAction = () => this.PictureBox_MouseDoubleClick();
        }


        private void PictureBox_ClickTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this._inDoubleClick = false;
            this._clickTimer.Stop();
            this._singleClickAction();
        }

        public void HandleDoubleClickScreen()
        {
            if (string.IsNullOrEmpty(Sn)) return;
            if (IsFull)
            {
                // Cho nhỏ lại
                IsFull = false;
                TruckPlaybackPage.instance.FullScreenPanel.Children.Clear();
                TruckPlaybackPage.instance.LayoutPlaybackSetting.IsEnabled = true;
                TruckPlaybackPage.instance.PlaybackContentPanel.Visibility = Visibility.Visible;
                TruckPlaybackPage.instance.FullScreenPanel.Visibility = Visibility.Collapsed;
                TruckPlaybackPage.instance.PlaybackContentPanel.Children.Insert(BoxIndex, this);
                TruckPlaybackPage.instance.LiveScreen_Search.IsEnabled = true;
                TruckPlaybackPage.instance.HandleShowVideoTimeLine(videoTimeArray);
            }
            else
            {
                // Phóng to ra
                IsFull = true;
                TruckPlaybackPage.instance.PlaybackContentPanel.Children.Remove(this);
                TruckPlaybackPage.instance.LayoutPlaybackSetting.IsEnabled = false;
                TruckPlaybackPage.instance.LiveScreen_Search.IsEnabled = false;
                TruckPlaybackPage.instance.PlaybackContentPanel.Visibility = Visibility.Collapsed;
                TruckPlaybackPage.instance.FullScreenPanel.Visibility = Visibility.Visible;
                TruckPlaybackPage.instance.FullScreenPanel.Children.Clear();
                TruckPlaybackPage.instance.FullScreenPanel.Children.Add(this);
                TruckPlaybackPage.instance.HandleSelectPlaybackBox(RowIndex, ColIndex);
                TruckPlaybackPage.instance.HandleShowVideoTimeLine(videoTimeArray);
            }
        }

        private void PictureBox_MouseDoubleClick()
        {
            base.Dispatcher.Invoke(() => this.HandleDoubleClickScreen());
            this.IsMouseDown = false;
        }

        private void PictureBox_MouseSingleClick()
        {
            if (MainWindow.CTimer.ElapsedMilliseconds > this._lastSelected)
            {
                this._lastSelected = MainWindow.CTimer.ElapsedMilliseconds + _delaySelectedTimeStamp;
                base.Dispatcher.Invoke(() => TruckPlaybackPage.instance.HandleSelectPlaybackBox(this.RowIndex, this.ColIndex));

            }
        }

        private void CloseLiveStreamButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.IsFull)
            {
                this.HandleDoubleClickScreen();
            }
            this.ClearLiveBox();
        }

        private void UserControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(MainWindow.CTimer.ElapsedMilliseconds > this._lastSelected)
            {
                this._lastSelected = MainWindow.CTimer.ElapsedMilliseconds + _delaySelectedTimeStamp;
                TruckPlaybackPage.instance.HandleSelectPlaybackBox(this.RowIndex, this.ColIndex);
            }
        }

        private void PlayBackStandBy_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (MainWindow.CTimer.ElapsedMilliseconds > this._lastSelected)
            {
                this._lastSelected = MainWindow.CTimer.ElapsedMilliseconds + _delaySelectedTimeStamp;
                TruckPlaybackPage.instance.HandleSelectPlaybackBox(this.RowIndex, this.ColIndex);
            }
        }

        public void RunPlay(double seekTime)
        {
            currentSeekTime = seekTime;
            if (m_IsPause) return;
            var title = GetBoxTitle();
            SetPlaying(false);
            SetStandBy(false);
            SetShowAction(true, title);
            SetFetching(true);

            // Config thời gian play
            TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
            startTime = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
            endTime = searchDateTime.AddDays(1).AddSeconds(-1);

            if (TruckCameraModel.Supplier == "STREAMAX")
            {
                ExecuteStreamMaxLink(startTime, Helpers.EndOfDay(startTime));
            }
        }

     
        private string GetBoxTitle()
        {
            string sn = this.TruckCameraModel.Sn;
            string message = this.TruckCameraModel.CameraName + " [" + sn + "]";
            return message;
        }

        private void RetryBtn_Click(object sender, RoutedEventArgs e)
        {
            this.SetError(false, "");
            this.RunPlay(this.currentSeekTime);
        }

        private void MyControl_OnPreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            HandleDoubleClickScreen();
        }
    }
}
