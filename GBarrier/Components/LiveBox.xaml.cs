using GBarrier.Model;
using GDevice.Common.Utils;
using NetSDKCS;
using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GBarrier.Utils;
using static GBarrier.Model.RecognitionData;
using Helpers = GDevice.Common.Utils.Helpers;
using UserControl = System.Windows.Controls.UserControl;

namespace GBarrier.Components
{
    /// <summary>
    /// Interaction logic for LiveBox.xaml
    /// </summary>
    public partial class LiveBox : UserControl, INotifyPropertyChanged
    {
        public MainWindow refParentWindow;

        #region Notification

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        #endregion Notification

        private string _boxInfoStr = "";

        public string BoxInfoStr
        {
            get => _boxInfoStr; set
            {
                if (_boxInfoStr != value)
                {
                    _boxInfoStr = value;
                    NotifyPropertyChanged(nameof(BoxInfoStr));
                }
            }
        }

        private bool _isFetching = false;

        public bool IsFetching
        {
            get => _isFetching; set
            {
                if (_isFetching != value)
                {
                    _isFetching = value;
                    NotifyPropertyChanged(nameof(IsFetching));
                }
            }
        }

        private bool _isPlaying = false;

        public bool IsPlaying
        {
            get => _isPlaying; set
            {
                if (_isPlaying != value)
                {
                    _isPlaying = value;
                    NotifyPropertyChanged(nameof(IsPlaying));
                }
            }
        }

        private bool _isShowAction = false;

        public bool IsShowAction
        {
            get => _isShowAction; set
            {
                if (_isShowAction != value)
                {
                    _isShowAction = value;
                    NotifyPropertyChanged(nameof(IsShowAction));
                }
            }
        }

        private Brush _IsSelect = Helpers.HexToSolidColor("#2E313A");

        public Brush IsSelect
        {
            get { return this._IsSelect; }
            set
            {
                if (value != this._IsSelect)
                {
                    this._IsSelect = value;
                    NotifyPropertyChanged(nameof(IsSelect));
                }
            }
        }

        private bool _isFull = false;

        public bool IsFull
        {
            get => _isFull; set
            {
                if (_isFull != value)
                {
                    _isFull = value;
                    NotifyPropertyChanged(nameof(IsFull));
                }
            }
        }

        private IntPtr _realPlayID = IntPtr.Zero;

        public IntPtr RealPlayID
        {
            get => _realPlayID;
            set
            {
                _realPlayID = value;
            }
        }

        private int _playPort = 0;

        public int PlayPort
        {
            get => _playPort;
            set
            {
                _playPort = value;
            }
        }

        public PictureBox RealPictureBox;
        public IntPtr hwnd = IntPtr.Zero;
        private IntPtr m_LoginID = IntPtr.Zero;
        private NET_DEVICEINFO_Ex m_DeviceInfo;

        public LiveBoxData info;
        public int column_index = 0;
        public int row_index = 0;
        public int box_index = 0;

        private fRealDataCallBackEx2 m_RealDataCallBackEx2;

        public LiveBox()
        {
            InitializeComponent();
            DataContext = this;
            RealPictureBox = (LiveHost.Child as PictureBox);
            RealPictureBox.MouseDown += RealPictureBox_MouseDown;
            hwnd = RealPictureBox.Handle;
            m_RealDataCallBackEx2 = new fRealDataCallBackEx2(RealDataCallBackEx);
        }

        public Task Run()
        {
            try
            {
                return Task.Factory.StartNew(new Action(() =>
                {
                    if (RealPlayID != IntPtr.Zero)
                    {
                        NETClient.StopRealPlay(RealPlayID);
                        if (PlayPort != 0)
                        {
                            NETPlayClient.PLAY_CloseStream(PlayPort);
                        }
                    }
                    RealPlayID = IntPtr.Zero;
                    PlayPort = 0;
                    var boxInfoStr = info.Name;
                    SetFetching(true);
                    ushort port = 0;
                    try
                    {
                        port = Convert.ToUInt16(info.Port);
                    }
                    catch (Exception ex)
                    {
                        SetShowAction(true, $"Có lỗi xem cam port: {boxInfoStr}");
                        SetFetching(false);
                        return;
                    }
                    var deviceInfo = MainWindow.LoginDevice(info.PublicIp, port, info.Username, info.Password);
                    if (IntPtr.Zero == deviceInfo.loginId)
                    {
                        // Retry lại với ip local
                        //if (info.ChannelModel.Parent.local_port_tcp != null && info.ChannelModel.Parent.local_ip.Length > 0)
                        //{
                        //    port = Convert.ToUInt16(info.ChannelModel.Parent.local_port_tcp);
                        //    deviceInfo = LoginDevice(info.ChannelModel.Parent.local_ip, port, info.ChannelModel.Parent.username, info.ChannelModel.Parent.real_password);
                        //}

                        //if (IntPtr.Zero == deviceInfo.loginId)
                        //{
                            Dispose();
                            SetFetching(false);
                            SetShowAction(true, $"Có lỗi xem cam IntPtr.Zero == deviceInfo.loginId : {boxInfoStr}");
                            return;
                        //}
                    }
                    else
                    {
                        m_LoginID = deviceInfo.loginId;
                        //1
                    }
                    Task.Run(() => Play(boxInfoStr));
                }));
            }
            catch (Exception ex)
            {
                SetFetching(false);
                return Task.Delay(0);
            }
        }

        private void Play(string boxInfoStr)
        {
            var freePort = 0;
            NETPlayClient.PLAY_GetFreePort(ref freePort);
            PlayPort = freePort;
            if (PlayPort != 0)
            {
                NETPlayClient.PLAY_SetStreamOpenMode(PlayPort, 1);
                NETPlayClient.PLAY_OpenStream(PlayPort, IntPtr.Zero, 0, 1024 * 1024 * 5);
                NETPlayClient.PLAY_Play(PlayPort, hwnd);
                int inforchanel = info.ChannelNo;
                RealPlayID = NETClient.RealPlay(m_LoginID, info.ChannelNo, IntPtr.Zero, EM_RealPlayType.Realplay_0);
                if (IntPtr.Zero == RealPlayID)
                {
                    Dispose();
                    SetShowAction(true, $"Có lỗi xem cam lỗi Channel No : {boxInfoStr + inforchanel}");
                    return;
                }
                SetFetching(false);
                SetPlaying(true);
                SetShowAction(true, boxInfoStr);
                NETClient.SetRealDataCallBack(RealPlayID, m_RealDataCallBackEx2, IntPtr.Zero, EM_REALDATA_FLAG.RAW_DATA);
                //2
            }
            else
            {
                Dispose();
                SetShowAction(true, $"Có lỗi xem cam Channel no: {boxInfoStr}");
            }
        }

        public void Dispose()
        {
            if (RealPlayID != IntPtr.Zero)
            {
                NETClient.StopRealPlay(RealPlayID);
                NETPlayClient.PLAY_CloseStream(PlayPort);
            }
            RealPlayID = IntPtr.Zero;
            PlayPort = 0;
            m_LoginID = IntPtr.Zero;
            SetShowAction(false, "");
            SetFetching(false);
            SetPlaying(false);
            BoxInfoStr = "";
        }

        #region Callback Function

        private void RealDataCallBackEx(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr param, IntPtr dwUser)
        {
            if (lRealHandle != IntPtr.Zero)
            {
                NETPlayClient.PLAY_InputData(PlayPort, pBuffer, dwBufSize);
            }
        }

        #endregion Callback Function

        #region Ui Functions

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

        #endregion Ui Functions

        private void CloseLiveStreamButton_Click(object sender, RoutedEventArgs e)
        {
        }

        public void SetAlprData(LicensePlate licensePlate)
        {
            return;
            Dispatcher.Invoke(() =>
            {
                byte[] binaryData1 = Convert.FromBase64String(licensePlate.Image);

                BitmapImage licenseImg1 = new BitmapImage();
                licenseImg1.BeginInit();
                licenseImg1.StreamSource = new MemoryStream(binaryData1);
                licenseImg1.EndInit();

                byte[] binaryData2 = Convert.FromBase64String(licensePlate.LicensePlateImage);
                BitmapImage licenseImg2 = new BitmapImage();
                licenseImg2.BeginInit();
                licenseImg2.StreamSource = new MemoryStream(binaryData2);
                licenseImg2.EndInit();

                //overImage.Source = licenseImg1;
                //licensePlateImage.Source = licenseImg2;
                //licensePlateTxt.Text = licensePlate.LicensePlateStr;
            });
            
        }

        private void RealPictureBox_MouseDown(object sender, EventArgs e)
        {
            if (refParentWindow != null)
            {
                refParentWindow.ChangeLiveBox(column_index, row_index, box_index);
            }
        }
    }
}