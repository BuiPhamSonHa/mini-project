using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Page;
using GDevice.ViewModel;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Timers;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static GDevice.Common.Utils.Constants;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;
using Timer = System.Timers.Timer;
using UserControl = System.Windows.Controls.UserControl;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for TruckCameraLive.xaml
    /// </summary>
    public partial class TruckCameraLive : INotifyPropertyChanged
    {
        public static TruckCameraLive instance;

        public int RowIndex { get; set; }

        public int ColIndex { get; set; }

        public int BoxIndex { get; set; }

        public bool IsFull { get; set; }

        public bool IsMouseDown { get; set; }

        public bool IsMouseUp { get; set; }

        private TruckCameraModel _truckCameraModel;
        public TruckCameraModel TruckCameraModel { get; set; }
        public CreateIncidentDto createIncidentDto { get; set; }

        public string Sn { get; set; }
        public LiveBoxInfo Info { get; set; }

        public int PlayPort { get; set; }

        public IntPtr Hwnd { get; set; }

        public List<VideoTime> videoTimeArray = new List<VideoTime>();


        private DateTime _lastClick;
        private System.Drawing.Rectangle _doubleClickArea;
        private bool _inDoubleClick;
        private TimeSpan _doubleClickMaxTime;
        private Action _doubleClickAction;
        private Action _singleClickAction;
        private Timer _clickTimer;
        private Brush _IsSelect = Helpers.HexToSolidColor("#FF7070");
        private string _boxInfoStr = "";
        private bool _isError;
        private string _errorMessage = "";
        private bool _isFetching;
        private bool _isShowAction;
        private bool _isPlaying;

        private bool _isBeginningStream = false;

        public Brush IsSelect
        {
            get =>
                this._IsSelect;
            set
            {
                if (!ReferenceEquals(value, this._IsSelect))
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


        private ObservableCollection<LiveStreamContextMenuItem> _LiveContextMenuDataSource = new();
        public ObservableCollection<LiveStreamContextMenuItem> LiveContextMenuDataSource
        {
            get { return this._LiveContextMenuDataSource; }
            set
            {
                if (value != this._LiveContextMenuDataSource)
                {
                    this._LiveContextMenuDataSource = value;
                    NotifyPropertyChanged("LiveContextMenuDataSource");
                }
            }
        }

        public PictureBox RealPictureBox;

        private Timer _beginStreamTimer;

        private bool _isInputingData;
        private Timer _streamĐataTimer;

        private List<string> SubIds = new List<string>();


        public TruckCameraLive()
        {
            InitializeComponent();
            instance = this;
            RealPictureBox = (LiveHost.Child as PictureBox);
            this.Hwnd = RealPictureBox.Handle;
            base.DataContext = this;
            _beginStreamTimer = new();
            _beginStreamTimer.Interval = 30000;
            _beginStreamTimer.Elapsed += _beginStreamTimer_Elapsed;
            _streamĐataTimer = new();
            _streamĐataTimer.Interval = 15000;
            _streamĐataTimer.Elapsed += _streamĐataTimer_Elapsed;
        }

        private void _streamĐataTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_isInputingData && PlayPort != 0)
            {
                var playedTimed = NETPlayClient.PLAY_GetPlayPos(this.PlayPort);
                if(playedTimed < 1)
                {
                    // Chưa play được tí nào
                    this.SetFetching(false);
                    this.SetPlaying(false);
                    this.SetError(true, "Camera gặp vấn đề về mạng.\nKhông lấy được dữ liệu");
                    this.EndStreamAndClosePort();
                }
            }
        }

        private void _beginStreamTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_isBeginningStream)
            {
                this.SetFetching(false);
                this.SetError(true, "Không kết nối được camera");
                this.EndStreamAndClosePort();
            }
        }

        #region Notify Setup Region
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        #endregion

        public void ClearLiveBox()
        {
            this.EndStreamAndClosePort();
            if (string.IsNullOrEmpty(streamAxSessionId) == false)
            {
                 MainWindow.Instance.CameraService.ClosureStreamax(streamAxSessionId).ContinueWith(t =>
                 {
                     this.MyControl.SourceProvider.MediaPlayer.Stop();
                     this.MyControl.SourceProvider.MediaPlayer.Dispose();
                 });
                 streamAxSessionId = "";
            }
            if (string.IsNullOrEmpty(this.Sn) == false)
            {
                this.Sn = "";
                this.Info.Sn = "";
            }
            if (this.TruckCameraModel != null)
            {
                _truckCameraModel = this.TruckCameraModel;
                this.TruckCameraModel.IsChecked = false;
                this.TruckCameraModel = null;
            }
            this.SetShowAction(false, "");
            this.SetFetching(false);
            this.SetPlaying(false);
            this.SetError(false, "");

        }

        private void EndStreamAndClosePort()
        {
            _beginStreamTimer.Stop();
            _streamĐataTimer.Stop();
            _isBeginningStream = false;
            _isInputingData = false;
            TruckStompBody body = new TruckStompBody();
            body.CameraId = this.Sn;
            TruckLiveStreamPage.instance.GClient.Client.Send(body, "/app/end-stream", new Dictionary<string, string>());
            if(this.SubIds.Count > 0)
            {
                this.SubIds.ForEach(x =>
                {
                    TruckLiveStreamPage.instance.GClient.Client.UnSubscribe(x);
                });
            }
            if(this.PlayPort != 0)
            {
                // NETPlayClient.PLAY_Stop(this.PlayPort);
                NETPlayClient.PLAY_CloseStream(this.PlayPort);
                NETPlayClient.PLAY_ReleasePort(this.PlayPort);
                this.PlayPort = 0;
            }
        }


        private string streamAxSessionId = "";

        private async void StreamAxPlay()
        {

            var getStreamResult = await MainWindow.Instance.CameraService.GetStreamaxLink(this.TruckCameraModel.LicensePlate, this.TruckCameraModel.SetupPosition);
            if (getStreamResult.Data == null || string.IsNullOrEmpty(getStreamResult.Data.Url))
            {
                var errorMessage = string.IsNullOrEmpty(getStreamResult.Message)
                    ? "Có lỗi khi xem video. Vui lòng thử lại"
                    : getStreamResult.Message;
                this.SetError(true, errorMessage);
                return;
            };
            var winVer = IntPtr.Size == 4 ? "win-x86" : "win-x64";
            var vlcLibDirectory = new DirectoryInfo($"{Directory.GetCurrentDirectory()}\\libvlc\\{winVer}");

            var options = new string[]
            {
                // VLC options can be given here. Please refer to the VLC command line documentation.
                "--file-logging", "-vvv", "--logfile=Logs.log"
            };
            IsPlaying = true;
            streamAxSessionId = getStreamResult.Data.Url.Split(new string[] { "video/" }, StringSplitOptions.None)[1];
            this.MyControl.SourceProvider.CreatePlayer(vlcLibDirectory, options);

            // Load libvlc libraries and initializes stuff. It is important that the options (if you want to pass any) and lib directory are given before calling this method.
            this.MyControl.SourceProvider.MediaPlayer.Play(getStreamResult.Data.Url);
        }

        public void ExecutePlay(string sn)
        {
            if (this.TruckCameraModel != null)
            {
                if (this.TruckCameraModel.Supplier == "STREAMAX")
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        this.LiveHost.Visibility = Visibility.Collapsed;
                        this.MyControl.Visibility = Visibility.Visible;
                        this.SetShowAction(true, this.TruckCameraModel.CameraName + " [" + this.TruckCameraModel.Sn + "]");
                        StreamAxPlay();

                    });
                    return;
                }
                this.Dispatcher.Invoke(() =>
                {
                    this.LiveHost.Visibility = Visibility.Visible;
                    this.MyControl.Visibility = Visibility.Collapsed;

                });
                MainWindow.Instance.CameraService.LogAction(new LogActionRequest()
                {
                    Action = "liveStreamPlay",
                    Info = new LogActionInfo()
                    {
                        ChannelIds = new List<string>() { $"{this.TruckCameraModel.StationId}_{this.TruckCameraModel.LicensePlate}_{this.TruckCameraModel.SetupPosition}",},
                        Platform = "app_desktop",
                        Version = MainWindow.AppVersion
                    },
                    
                });
                this.Info.Sn = sn;
                string message = this.TruckCameraModel.CameraName + " [" + sn + "]";
                this.SetShowAction(true, message);
                int plPort = 0;
                NETPlayClient.PLAY_GetFreePort(ref plPort);
                this.PlayPort = plPort;
                if (this.PlayPort != 0)
                {
                    NETPlayClient.PLAY_SetStreamOpenMode(this.PlayPort, 1);
                    NETPlayClient.PLAY_OpenStream((long)this.PlayPort, IntPtr.Zero, 0, 0x50_0000);
                    NETPlayClient.PLAY_Play(this.PlayPort, this.Hwnd);
                    string topic = "/user/stream-queue/" + sn;
                    string str2 = this.GenerateSubscribeId(sn, topic);
                    Dictionary<string, string> headers = new Dictionary<string, string>();
                    headers.Add("id", str2);
                    SubIds.Add(str2);
                    TruckLiveStreamPage.instance.GClient.Client.Subscribe<TruckStompMessageQueue>(topic, headers, new EventHandler<TruckStompMessageQueue>(this.HandleSubscribedMessageQueue));
                    TruckLiveStreamPage.instance.HandleUpdateSubscriber(str2, true);
                    this.SetFetching(true);
                    TruckStompBody body = new TruckStompBody
                    {
                        CameraId = sn,
                        Token = MainWindow.OAuth.access_token
                    };
                    TruckLiveStreamPage.instance.GClient.Client.Send(body, "/app/begin-stream", new Dictionary<string, string>());
                    _isBeginningStream = true;
                    _beginStreamTimer.Start();
                }
            }
        }

        private void HandleSubscribedMessageQueue(object sender, TruckStompMessageQueue stompMessageQueue)
        {
            if(this.TruckCameraModel == null)
            {
                return;
            }
            
            var sn = this.TruckCameraModel.Sn;
            string message = this.TruckCameraModel.CameraName + " [" + sn + "]";
            string status = stompMessageQueue.Status;
            if (status == "WAITING")
            {
                string subId = stompMessageQueue.Headers["subscription"];
                TruckLiveStreamPage.instance.GClient.Client.UnSubscribe(subId);
                TruckLiveStreamPage.instance.HandleUpdateSubscriber(subId, false);
                string topic = "/stream-queue/" + sn;
                string str5 = this.GenerateSubscribeId(sn, topic);
                Dictionary<string, string> headers = new Dictionary<string, string>();
                headers.Add("id", str5);
                SubIds.Add(str5);
                TruckLiveStreamPage.instance.GClient.Client.Subscribe(topic, headers, new EventHandler<TruckStompMessageQueue>(this.HandleSubscribedMessageQueue));
            }
            else if (status != "SUCCESS")
            {
                if (status == "FAILED")
                {
                    this.SetFetching(false);
                    this.SetError(true, string.Format("{0}:\n{1}", message, stompMessageQueue.Message));
                    this.EndStreamAndClosePort();
                }
            }
            else
            {
                this.SetFetching(false);
                this.SetError(false, "");
                this.SetPlaying(true);
                string topic = "/stream-data/" + sn;
                string str7 = this.GenerateSubscribeId(sn, topic);
                Dictionary<string, string> headers = new Dictionary<string, string>();
                headers.Add("id", str7);
                SubIds.Add(str7);
                TruckLiveStreamPage.instance.GClient.Client.Subscribe<TruckStompMessage>(topic, headers, new EventHandler<TruckStompMessage>(this.HandleSubscribedMessageData));
                _isBeginningStream = false;
                _beginStreamTimer.Stop();
                _isInputingData = true;
                _streamĐataTimer.Start();
            }
        }

        private void HandleSubscribedMessageData(object sender, TruckStompMessage truckStompMessage)
        {
            if (truckStompMessage.Payload.Length > 0)
            {
                _isInputingData = false;
                byte[] source = Convert.FromBase64String(truckStompMessage.Payload);
                IntPtr destination = Marshal.AllocHGlobal(source.Length);
                Marshal.Copy(source, 0, destination, source.Length);
                Marshal.FreeHGlobal(destination);
                NETPlayClient.PLAY_InputData(this.PlayPort, destination, (uint)source.Length);
            }
        }

        private void SetError(bool isError, string errorMessage)
        {
            this.IsError = isError;
            this.ErrorMessage = errorMessage;
        }

        private void SetPlaying(bool playing)
        {
            this.IsPlaying = playing;
        }

        private void SetFetching(bool fetching)
        {
            this.IsFetching = fetching;
        }

     
        private void SetShowAction(bool showAction, string message)
        {
            this.IsShowAction = showAction;
            this.BoxInfoStr = message;
        }

        public string GenerateSubscribeId(string sn, string topic) =>
        sn + "-" + topic + Guid.NewGuid();

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this._doubleClickMaxTime = TimeSpan.FromMilliseconds((double)(SystemInformation.DoubleClickTime));
            this._clickTimer = new Timer();
            this._clickTimer.Interval = SystemInformation.DoubleClickTime;
            this._clickTimer.Elapsed += new ElapsedEventHandler(this.PictureBox_ClickTimer_Elapsed);
            this._singleClickAction = () => this.PictureBox_MouseSingleClick();
            this._doubleClickAction = () => this.PictureBox_MouseDoubleClick();
        }
        private void TruckCameraLive_OnUnloaded(object sender, RoutedEventArgs e)
        {
           ClearLiveBox();
        }

        private void PictureBox_ClickTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this._inDoubleClick = false;
            this._clickTimer.Stop();
            this._singleClickAction();
        }

        public void HandleDoubleClickScreen()
        {
            if (!string.IsNullOrEmpty(this.Sn))
            {
                if (this.IsFull)
                {
                    TruckLiveStreamPage.instance.FullScreenPanel.Children.Clear();
                    this.IsFull = false;
                    TruckLiveStreamPage.instance.LayoutSetting.IsEnabled = true;
                    TruckLiveStreamPage.instance.LivePanel.Visibility = Visibility.Visible;
                    TruckLiveStreamPage.instance.FullScreenPanel.Visibility = Visibility.Collapsed;
                    TruckLiveStreamPage.instance.LivePanel.Children.Insert(this.BoxIndex, this);
                    TruckLiveStreamPage.instance.LiveScreen_Search.IsEnabled = true;
                }
                else
                {
                    TruckLiveStreamPage.instance.LivePanel.Children.Remove(this);
                    this.IsFull = true;
                    TruckLiveStreamPage.instance.LayoutSetting.IsEnabled = false;
                    TruckLiveStreamPage.instance.LivePanel.Visibility = Visibility.Collapsed;
                    TruckLiveStreamPage.instance.FullScreenPanel.Visibility = Visibility.Visible;
                    TruckLiveStreamPage.instance.FullScreenPanel.Children.Clear();
                    TruckLiveStreamPage.instance.FullScreenPanel.Children.Add(this);
                }
            }
        }

        private void PictureBox_MouseDoubleClick()
        {
            base.Dispatcher.Invoke(() => this.HandleDoubleClickScreen());
            this.IsMouseDown = false;
        }

        private void PictureBox_MouseSingleClick()
        {
            base.Dispatcher.Invoke(() => TruckLiveStreamPage.instance.HandleSelectLiveBox(this.RowIndex, this.ColIndex));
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
            TruckLiveStreamPage.instance.HandleSelectLiveBox(this.RowIndex, this.ColIndex);
        }
        private void RealPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                this.IsMouseUp = false;
                TruckLiveStreamPage.instance.HandleSelectLiveBox(this.RowIndex, this.ColIndex);
                if (this._inDoubleClick)
                {
                    this._inDoubleClick = false;
                    TimeSpan span = (TimeSpan)(DateTime.Now - this._lastClick);
                    if (this._doubleClickArea.Contains(e.Location) & (span < this._doubleClickMaxTime))
                    {
                        this._clickTimer.Stop();
                        this._doubleClickAction();
                    }
                }
                else
                {
                    this._clickTimer.Stop();
                    this._clickTimer.Start();
                    this._lastClick = DateTime.Now;
                    this._inDoubleClick = true;
                    System.Drawing.Point location = new System.Drawing.Point
                    {
                        X = e.Location.X - (SystemInformation.DoubleClickSize.Width / 2),
                        Y = e.Location.Y - (SystemInformation.DoubleClickSize.Height / 2)
                    };
                    this._doubleClickArea = new System.Drawing.Rectangle(location, SystemInformation.DoubleClickSize);
                }
            }
        }

        public void CaptureImage()
        {
            if (PlayPort != 0)
            {
                MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
                {
                    Action = LogActionType.Capture_Photo,
                    Info = new LogActionInfo()
                    {
                        ChannelIds =  new List<string>() { $"{this.TruckCameraModel.StationId}_{this.TruckCameraModel.LicensePlate}_{this.TruckCameraModel.SetupPosition}" },
                        Platform = "app_desktop",
                        Version = MainWindow.AppVersion
                    },

                });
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

        private void HandleOpenContextMenu()
        {
            System.Windows.Controls.ContextMenu cm = this.FindResource("LiveActionMenu") as System.Windows.Controls.ContextMenu;
            cm.PlacementTarget = Live;
            LiveContextMenuDataSource.Clear();
            if (string.IsNullOrEmpty(Sn))
            {
                // Đang không play
            }
            else
            {
                // Đang play
                var turnOffOneItem = new LiveStreamContextMenuItem { Name = LiveContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", TruckCameraLive = this };
                var turnOffAllItem = new LiveStreamContextMenuItem { Name = LiveContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", TruckCameraLive = this };
                var captureItem = new LiveStreamContextMenuItem { Name = LiveContextMenuAction.CAPTURE, Header = "Chụp ảnh", TruckCameraLive = this };
                LiveContextMenuDataSource = new ObservableCollection<LiveStreamContextMenuItem>
                    {
                        turnOffOneItem,
                        turnOffAllItem,
                        captureItem
                    };

                if (IsFull)
                {
                    var exitFullScreenItem = new LiveStreamContextMenuItem { Name = LiveContextMenuAction.EXIT_FULL_SCREEN, Header = "Thoát toàn màn hình", TruckCameraLive = this };
                    LiveContextMenuDataSource.Add(exitFullScreenItem);
                }
                else
                {
                    var goFullScreenItem = new LiveStreamContextMenuItem { Name = LiveContextMenuAction.GO_FULL_SCREEN, Header = "Toàn màn hình", TruckCameraLive = this };
                    LiveContextMenuDataSource.Add(goFullScreenItem);
                }
                cm.ItemsSource = LiveContextMenuDataSource;
                cm.IsOpen = true;
            }
        }

        private void RealPictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                HandleOpenContextMenu();
            }
        }

        private void RealPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            this.IsMouseDown = false;
            this.IsMouseUp = true;
        }

        private void RetryBtn_Click(object sender, RoutedEventArgs e)
        {
            this.SetError(false, "");
            this.ExecutePlay(this.Sn);
        }

        private void Incident_Click(object sender, RoutedEventArgs e)
        {
            if (TruckLiveStreamPage.instance.AddTagTruckIncident != null)
            {
                TruckLiveStreamPage.instance.AddTagTruckIncident.Close();
            }
            TruckLiveStreamPage.instance.AddTagTruckIncident = new AddTagTruckIncident(this.TruckCameraModel);
            TruckLiveStreamPage.instance.AddTagTruckIncident.Show();

        }

        private void ReportErrorButton_OnClick(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void IncidentLiveStreamButton_OnClick(object sender, RoutedEventArgs e)
        {
            MainWindow.IncidentTruckModal.Show();
            var channelModel = this.TruckCameraModel;
            if (channelModel == null)
            {
                channelModel = this._truckCameraModel;
            }

            if (channelModel == null) return;
            MainWindow.IncidentTruckModal.SetDataSource(channelModel);
        }

        private void MyControl_OnPreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            HandleDoubleClickScreen();
        }
    }
}
