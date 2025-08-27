using NetSDKCS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GDevice.Common.BusinessModel;
using GDevice.Common.Utils;
using ToastNotifications.Messages.Error;

namespace GEntrance.Control
{
    /// <summary>
    /// Interaction logic for LiveBox.xaml
    /// </summary>
    public partial class LiveBox : INotifyPropertyChanged
    {

        private IntPtr _mLoginId = IntPtr.Zero;

        private NET_DEVICEINFO_Ex m_DeviceInfo;

        public IntPtr RealPlayId { get; set; } = IntPtr.Zero;

        public int PlayPort { get; set; } = 0;
        public IntPtr Hwnd { get; set; } = IntPtr.Zero;
        public EM_RealPlayType Type = EM_RealPlayType.Realplay_1;
        private fRealDataCallBackEx2 m_RealDataCallBackEx2;
        private fDrawCBFunEx fDrawCBFunEx;

        public PictureBox RealPictureBox { get; set; }

        public LiveBox()
        {
            InitializeComponent();
            m_RealDataCallBackEx2 = new fRealDataCallBackEx2(RealDataCallBackEx);
            DataContext = this;
            RealPictureBox = (LiveHost.Child as PictureBox);
            if (RealPictureBox != null) Hwnd = RealPictureBox.Handle;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private void Play()
        {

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
            var mDeviceInfo = new NET_DEVICEINFO_Ex();
            var loginId  = NETClient.LoginWithHighLevelSecurity("115.75.21.162", 37701, "admin", "28*LAwxq", EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref mDeviceInfo);
            if (IntPtr.Zero != loginId)
            {
                // Nếu login thành công
                _mLoginId = loginId;
            }
            var freePort = 0;
            NETPlayClient.PLAY_GetFreePort(ref freePort);
            PlayPort = freePort;
            if (PlayPort != 0)
            {
                NETPlayClient.PLAY_SetStreamOpenMode(PlayPort, 1);
                NETPlayClient.PLAY_OpenStream(PlayPort, IntPtr.Zero, 0, 1024 * 1024 * 5);
                NETPlayClient.PLAY_Play(PlayPort, Hwnd);
            
                RealPlayId = NETClient.RealPlay(_mLoginId, 0, IntPtr.Zero, Type);
                if (IntPtr.Zero == RealPlayId)
                {
                    return;
                }
                NETClient.SetRealDataCallBack(RealPlayId, m_RealDataCallBackEx2, IntPtr.Zero, EM_REALDATA_FLAG.RAW_DATA);
            
             
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    this.RealPictureBox.Refresh();
                }));
            
            }
            else
            {
            }
        }

        private void RealDataCallBackEx(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr param, IntPtr dwUser)
        {
            if (lRealHandle != IntPtr.Zero)
            {
                NETPlayClient.PLAY_InputData(PlayPort, pBuffer, dwBufSize);
            }
        }

        private void LiveBox_OnLoaded(object sender, RoutedEventArgs e)
        {
            Play();
        }

        public BitmapImage CaptureImage()
        {
            if (RealPlayId != IntPtr.Zero)
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "image";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                DateTime now = DateTime.Now;
                string filePath = path + "\\" +
                                  $"{now.Year}-{now.Month}-{now.Day}-{now.Hour}-{now.Minute}-{now.Second}" + ".jpg";
                bool ret = NETPlayClient.PLAY_CatchPicEx(PlayPort, filePath, 1);
                if (!ret)
                {
                    System.Windows.MessageBox.Show(NETPlayClient.PLAY_GetLastErrorEx().ToString());
                    return null;
                }

                if (File.Exists(filePath))
                {
                    var image = new BitmapImage(new Uri(filePath));
                    return image;
                }
            }

            return null;

        }
    }
}
