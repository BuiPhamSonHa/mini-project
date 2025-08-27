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
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using GDevice.Common.Dto;
using static GDevice.Common.Utils.Constants;
using Brush = System.Windows.Media.Brush;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;

namespace GDevice.Component.VideoBox
{
    /// <summary>
    /// Interaction logic for FiveLiveBox.xaml
    /// </summary>
    public partial class FiveLiveBox : System.Windows.Controls.UserControl, INotifyPropertyChanged
    {
        private string _logId;
        private LogActionInfo _lastLogActionInfo;
        public LiveBoxInfo info = new();
        private static log4net.ILog Log = log4net.LogManager.GetLogger(typeof(LiveBox));
        public int column_index = 0;
        public int row_index = 0;
        private IntPtr m_LoginID = IntPtr.Zero;

        private IntPtr _realPlayID = IntPtr.Zero;

        public IntPtr RealPlayID
        {
            get => _realPlayID;
            set { _realPlayID = value; }
        }

        private int _playPort = 0;

        public int PlayPort
        {
            get => _playPort;
            set { _playPort = value; }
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

        private double _isShowExtraAction = 36;

        public double IsShowExtraAction
        {
            get => _isShowExtraAction;
            set
            {
                if (_isShowExtraAction != value)
                {
                    _isShowExtraAction = value;
                    NotifyPropertyChanged("IsShowExtraAction");
                }
            }
        }


        private Brush _IsSelect = Helpers.HexToSolidColor("#FF7070");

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

        bool isMouseDown = false;
        bool isMouseUp = false;

        public PictureBox RealPictureBox;

        private fRealDataCallBackEx2 m_RealDataCallBackEx2;
        private fDrawCBFunEx fDrawCBFunEx;

        public IntPtr hwnd = IntPtr.Zero;

        public int boxIndex = 0;

        private DateTime _lastClick;
        private System.Drawing.Rectangle _doubleClickArea;
        private bool _inDoubleClick;
        private TimeSpan _doubleClickMaxTime;
        private Action _doubleClickAction;
        private Action _singleClickAction;
        private MouseEventArgs _pictureBoxMouseEventArgs;
        private System.Timers.Timer _clickTimer;
        public bool FetchingVideo { get; set; }

        public ObservableCollection<LiveStreamContextMenuItem> LiveContextMenuDataSource { get; set; } = new();

        public FiveLiveBox()
        {
            InitializeComponent();
            m_RealDataCallBackEx2 = new fRealDataCallBackEx2(RealDataCallBackEx);

            DataContext = this;
            RealPictureBox = (LiveHost.Child as PictureBox);
            hwnd = RealPictureBox.Handle;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }


        private void RealDataCallBackEx(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize,
            IntPtr param, IntPtr dwUser)
        {
            if (lRealHandle != IntPtr.Zero)
            {
                NETPlayClient.PLAY_InputData(PlayPort, pBuffer, dwBufSize);
            }
        }

        private void AddTagButton_Click(object sender, RoutedEventArgs e)
        {
            if (FiveSPage.instance.AddTagModal != null)
            {
                FiveSPage.instance.AddTagModal.Close();
            }

            FiveSPage.instance.AddTagModal = new AddTagModal();
            var bitmapSource = this.CaptureImage();
            if (bitmapSource == null) return;
            FiveSPage.instance.AddTagModal.SetData(bitmapSource, info.ChannelModel.Parent.station_id.Value);
            FiveSPage.instance.AddTagModal.Show();
        }


        public Task RunEx()
        {
            var statusMessage = Helpers.GetDvrStatus(info.ChannelModel.Parent.status);
            FetchingVideo = true;
            try
            {
                var runTask = Task.Run(async () =>
                {
                    if (RealPlayID != IntPtr.Zero)
                    {
                        NETClient.StopRealPlay(RealPlayID);
                    }

                    if (PlayPort != 0)
                    {
                        NETPlayClient.PLAY_CloseStream(PlayPort);
                    }

                    RealPlayID = IntPtr.Zero;
                    PlayPort = 0;
                    var boxInfoStr =
                        $"{info.ChannelModel.Channel_Name} ({info.ChannelModel.Parent.station_name} - {info.ChannelModel.Parent.dvr_name})";
                    SetFetching(true);
                    ushort port = 0;
                    try
                    {
                        port = Convert.ToUInt16(info.ChannelModel.Parent.public_port_tcp);
                    }
                    catch (Exception ex)
                    {
                        SetShowAction(true, boxInfoStr);
                        SetFetching(false);
                        IsShowExtraAction = 0;
                        var msg = $"Xem cam lỗi \nTrạng thái đầu thu: {statusMessage}.\nLỗi: Sai port";
                        if (statusMessage == "Main connection failed")
                        {
                            msg = "Xem cam lỗi, hãy báo bộ phận kỹ thuật";
                            msg += "\n" + $"Trạng thái đầu thu: {statusMessage}.\nLỗi: {NETClient.GetLastError()}";
                        }
                        else if (statusMessage == "Inactive")
                        {
                            msg = "Cam không hoạt động, kiểm tra nguồn điện và dây mạng";
                            msg += $"\nTrạng thái đầu thu: {statusMessage}.\nLỗi: {NETClient.GetLastError()}";
                        }

                        IsError = true;
                        ErrorMessage = msg;
                        Log.Error($"LiveBox Run() {boxInfoStr} Error message: " + ex.Message);
                        Log.Error($"LiveBox Run() {boxInfoStr} StackTrace: " + ex.StackTrace);
                        return;
                    }

                    var deviceInfo = await MainWindow.LoginWithHighLevelSecurityEx(new DvrDto()
                    {
                        PublicIp = info.ChannelModel.Parent.public_ip,
                        Username = info.ChannelModel.Parent.username,
                        Password = info.ChannelModel.Parent.password,
                        LocalIp = info.ChannelModel.Parent.local_ip,
                        PublicPortTcp = info.ChannelModel.Parent.public_port_tcp,
                        LocalPortTcp = info.ChannelModel.Parent.local_port_tcp
                    });
                    if (IntPtr.Zero != deviceInfo.loginId)
                    {
                        m_LoginID = deviceInfo.loginId;
                        Play();
                        _lastLogActionInfo = new LogActionInfo()
                        {
                            Version = MainWindow.AppVersion,
                            Platform = "app_desktop",
                            ChannelIds = new List<string>(),
                            DvrIds = new List<string>(),
                            StartTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        };
                        _lastLogActionInfo.DvrIds.Add(info.ChannelModel.Parent._id);
                        _lastLogActionInfo.ChannelIds.Add(
                            $"{info.ChannelModel.Parent.station_id}_{info.ChannelModel.Parent.dvr_no}_{info.ChannelModel.Channel_No}");
                        _logId = await MainWindow.Instance.HandleLogAction(LogActionType.LiveStream_Play,
                            _lastLogActionInfo,
                            string.Empty);
                    }
                    else
                    {
                        ClearLiveBox();
                        SetFetching(false);
                        SetShowAction(true, boxInfoStr);
                        IsShowExtraAction = 0;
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
                });
                return runTask.ContinueWith(t => { FetchingVideo = false; });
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

                IsError = true;
                ErrorMessage = msg;
                FetchingVideo = false;
                return Task.Delay(0);
            }
        }

        private void Play()
        {
            var boxInfoStr =
                $"{info.ChannelModel.Channel_Name} ({info.ChannelModel.Parent.station_name} - {info.ChannelModel.Parent.dvr_name})";
            var freePort = 0;
            var statusMessage = Helpers.GetDvrStatus(info.ChannelModel.Parent.status);
            NETPlayClient.PLAY_GetFreePort(ref freePort);
            PlayPort = freePort;
            if (PlayPort != 0)
            {
                NETPlayClient.PLAY_SetStreamOpenMode(PlayPort, 1);
                NETPlayClient.PLAY_OpenStream(PlayPort, IntPtr.Zero, 0, 1024 * 1024 * 5);
                //NETPlayClient.PLAY_RigisterDrawFun(PlayPort, fDrawCBFunEx, IntPtr.Zero);
                NETPlayClient.PLAY_Play(PlayPort, hwnd);

                RealPlayID = NETClient.RealPlay(m_LoginID, info.ChannelModel.Channel_No - 1, IntPtr.Zero,
                    EM_RealPlayType.Realplay_0);

                if (IntPtr.Zero == RealPlayID)
                {
                    ClearLiveBox();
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
                    SetShowAction(true, boxInfoStr);
                    return;
                }

                SetFetching(false);
                SetPlaying(true);
                SetShowAction(true, boxInfoStr);
                IsShowExtraAction = 55;
                NETClient.SetRealDataCallBack(RealPlayID, m_RealDataCallBackEx2, IntPtr.Zero,
                    EM_REALDATA_FLAG.RAW_DATA);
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
            if (string.IsNullOrEmpty(_logId) == false && info != null && info.ChannelModel != null &&
                _lastLogActionInfo != null)
            {
                _lastLogActionInfo.EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _ = MainWindow.Instance.HandleLogAction(LogActionType.LiveStream_Play, _lastLogActionInfo, _logId);
                _lastLogActionInfo = null;
                _logId = string.Empty;
            }

            if (RealPlayID != IntPtr.Zero)
            {
                NETClient.StopRealPlay(RealPlayID);
                RealPlayID = IntPtr.Zero;
            }

            if (PlayPort != 0)
            {
                // NETPlayClient.PLAY_Stop(PlayPort);
                NETPlayClient.PLAY_CloseStream(PlayPort);
                NETPlayClient.PLAY_ReleasePort(PlayPort);
                PlayPort = 0;
            }

            IsShowExtraAction = 0;
            m_LoginID = IntPtr.Zero;
            info.Dvr_id = "";
            info.Channel = "";
            info.ProcessId = "";
            info.Port = "";


            if (info.ChannelModel != null)
            {
                info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                info.ChannelModel.IsChecked = false;
            }

            SetShowAction(false, "");
            SetFetching(false);
            SetPlaying(false);
            BoxInfoStr = "";
        }

        private void UserControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            FiveSPage.instance.HandleSelectLiveBox(row_index, column_index);
        }

        private void PictureBox_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                FiveSPage.instance.HandleSelectLiveBox(row_index, column_index);
                HandleOpenContextMenu();
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) return;
            isMouseUp = false;
            _pictureBoxMouseEventArgs = e;
            FiveSPage.instance.HandleSelectLiveBox(row_index, column_index);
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
            var location = new System.Drawing.Point()
            {
                X = e.Location.X - (SystemInformation.DoubleClickSize.Width / 2),
                Y = e.Location.Y - (SystemInformation.DoubleClickSize.Height / 2),
            };
            _doubleClickArea = new System.Drawing.Rectangle(location, SystemInformation.DoubleClickSize);
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
            isMouseUp = true;
        }

        private void HandleOpenContextMenu()
        {
            System.Windows.Controls.ContextMenu cm =
                this.FindResource("LiveActionMenu") as System.Windows.Controls.ContextMenu;
            cm.PlacementTarget = Live;
            LiveContextMenuDataSource.Clear();
            if (string.IsNullOrEmpty(info.ProcessId))
            {
                // Đang không play
            }
            else
            {
                // Đang play
                var turnOffOneItem = new LiveStreamContextMenuItem
                    { Name = LiveContextMenuAction.CLOSE_VIDEO, Header = "Tắt video", FiveLiveBox = this };
                var turnOffAllItem = new LiveStreamContextMenuItem
                    { Name = LiveContextMenuAction.CLOSE_ALL_VIDEO, Header = "Tắt tất cả video", FiveLiveBox = this };
                LiveContextMenuDataSource = new ObservableCollection<LiveStreamContextMenuItem>
                {
                    turnOffOneItem,
                    turnOffAllItem,
                };

                if (IsFull)
                {
                    var exitFullScreenItem = new LiveStreamContextMenuItem
                    {
                        Name = LiveContextMenuAction.EXIT_FULL_SCREEN, Header = "Thoát toàn màn hình",
                        FiveLiveBox = this
                    };
                    LiveContextMenuDataSource.Add(exitFullScreenItem);
                }
                else
                {
                    var goFullScreenItem = new LiveStreamContextMenuItem
                        { Name = LiveContextMenuAction.GO_FULL_SCREEN, Header = "Toàn màn hình", FiveLiveBox = this };
                    LiveContextMenuDataSource.Add(goFullScreenItem);
                }

                cm.ItemsSource = LiveContextMenuDataSource;
                cm.IsOpen = true;
            }
        }

        public BitmapImage CaptureImage()
        {
            if (RealPlayID != IntPtr.Zero)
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _doubleClickMaxTime = TimeSpan.FromMilliseconds(SystemInformation.DoubleClickTime);

            _clickTimer = new System.Timers.Timer();
            _clickTimer.Interval = SystemInformation.DoubleClickTime;
            _clickTimer.Elapsed += new System.Timers.ElapsedEventHandler(PictureBox_ClickTimer_Elapsed);
            _singleClickAction = () => PictureBox_MouseSingleClick();
            _doubleClickAction = () => PictureBox_MouseDoubleClick();
        }

        private void PictureBox_MouseSingleClick()
        {
            Dispatcher.Invoke(() => { FiveSPage.instance.HandleSelectLiveBox(row_index, column_index); });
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

        public void HandleDoubleClickScreen()
        {
            if (string.IsNullOrEmpty(info.ProcessId)) return;
            if (IsFull)
            {
                // Cho nhỏ lại
                FiveSPage.instance.FullScreenPanel.Children.Clear();
                IsFull = false;
                FiveSPage.instance.LivePanel.Visibility = Visibility.Visible;
                FiveSPage.instance.FullScreenPanel.Visibility = Visibility.Collapsed;
                FiveSPage.instance.LivePanel.Children.Insert(boxIndex, this);
            }
            else
            {
                // Phóng to ra
                FiveSPage.instance.LivePanel.Children.Remove(this);
                IsFull = true;
                FiveSPage.instance.LivePanel.Visibility = Visibility.Collapsed;
                FiveSPage.instance.FullScreenPanel.Visibility = Visibility.Visible;
                FiveSPage.instance.FullScreenPanel.Children.Clear();
                FiveSPage.instance.FullScreenPanel.Children.Add(this);
            }
        }
    }
}