using GDevice.Common.Utils;
using GDevice.Page;
using NetSDKCS;
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using UserControl = System.Windows.Controls.UserControl;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for OrderVideoBox.xaml
    /// </summary>
    public partial class OrderVideoBox : UserControl
    {
        public Grid Parent;
        public int boxIndex;
        public string dataPath = AppDomain.CurrentDomain.BaseDirectory + @"data\";
        public string fileName = "";
        public string url = "";
        public string thumb = "";
        public IntPtr hwnd = IntPtr.Zero;
        public int play_port = 0;

        public string play_character = "\U000023F5";
        public string pause_character = "\U000023F8";
        public string stop_character = "\U000023F9";
        public string fullscreen_character = "\U000026F6";


        private bool isPlaying = false;
        private bool isPause = false;

        public System.Timers.Timer my_timer = new System.Timers.Timer();

        private readonly fpFileEndCBFun _fDrawCbFunEx;

        public UserControl RefPage;

        public OrderVideoBox()
        {
            InitializeComponent();
            _fDrawCbFunEx = new fpFileEndCBFun(CallbackFpFileEndCbFun);
            my_timer.Interval = 1000;
            my_timer.Elapsed += My_timer_Elapsed;
        }

        private void My_timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
           if(play_port != 0 && isPlaying)
           {
                if (PlayedTimeTxt.Visibility == Visibility.Collapsed)
                {
                    PlayedTimeTxt.Visibility = Visibility.Collapsed;
                    TotalLengthTxt.Visibility = Visibility.Collapsed;
                    PlayButton.Visibility = Visibility.Collapsed;
                }
               var playedTime = NETPlayClient.PLAY_GetPlayedTime(play_port);
               var currentTime = Helpers.SecondToTimeEx(playedTime);
               Dispatcher.BeginInvoke((Action)(() =>
               {
                   PlayedTimeTxt.Text = currentTime;
                   var fileTime = NETPlayClient.PLAY_GetFileTime(play_port);
                   var totalLenght = Helpers.SecondToTimeEx(fileTime);
                   MySlider.Maximum = fileTime;
                   MySlider.Value = playedTime;
                   TotalLengthTxt.Text = totalLenght;
               }));
           }
        }

        private void CallbackFpFileEndCbFun(int port, IntPtr dwUser)
        {
            Dispatcher.BeginInvoke((Action)(() =>
            {
                PauseButton.Visibility = Visibility.Collapsed;
                PlayButton.Visibility = Visibility.Visible;
                my_timer.Stop();
                isPlaying = false;
                if (isFull)
                {
                    isFull = false;
                    if (RefPage is VideoOrderPage refVideoInstance)
                    {
                        refVideoInstance.ExitFullScreen(this);
                    }
                    else if (RefPage is BagOrderPage refBagOrderInstance)
                    {
                        refBagOrderInstance.ExitFullScreen(this);
                    }
                    else if (RefPage is GreenBoxPage refGreenBoxInstance)
                    {
                        refGreenBoxInstance.ExitFullScreen(this);
                    }
                }
                NETPlayClient.PLAY_Stop(port);
                NETPlayClient.PLAY_CloseFile(port);
                PlayedTimeTxt.Text = "00:00";
                MySlider.Visibility = Visibility.Collapsed;
                MySlider.Value = 0;
                if(string.IsNullOrEmpty(this.thumb) == false)
                {
                    Dispatcher.BeginInvoke((Action)(() =>
                    {
                        RealPicture.LoadAsync(this.thumb);
                    }));
                }
                
                FullScreenColDef.Width = new GridLength(0);
                FullscreenButton.Visibility = Visibility.Collapsed;
            }));
        }

        private void PlayButton_Click(object sender, EventArgs e)
        {
            if (isPause && play_port != 0)
            {
                NETPlayClient.PLAY_Pause(play_port, false);
                isPause = false;
                PauseButton.Visibility = Visibility.Visible;
                PlayButton.Visibility = Visibility.Collapsed;
                return;
            }
            // Click vào nút play
            // Kiểm tra xem có file trong thư mục temp
            // Nếu có thì play video lên
            // Nếu không thì tải video về rồi play
            var isExistFile = File.Exists(dataPath + fileName);
            if (isExistFile)
            {
                // Có file thì play luôn
                var myFile = new FileInfo(dataPath + fileName);
                if(myFile.Length == 0)
                {
                    FullscreenButton.Visibility = Visibility.Collapsed;
                    LoadFileFromUri();
                }
                else
                {
                    PlayVideo();
                }
            }
            else
            {
                FullscreenButton.Visibility = Visibility.Collapsed;
                LoadFileFromUri();
            }
        }

        private void LoadFileFromUri()
        {
            using (WebClient wc = new WebClient())
            {
                PlayButton.Visibility = Visibility.Collapsed;
                LoadingButton.Visibility = Visibility.Visible;
                LoadingColumnDef.Width = new GridLength(200);
                TotalLengthTxt.Text += "...đang kéo video";
                wc.DownloadProgressChanged += Wc_DownloadProgressChanged;
                wc.DownloadFileCompleted += Wc_DownloadFileCompleted;
                wc.DownloadFileAsync(
                    // Param1 = Link of file
                    new Uri(this.url),
                   // Param2 = Path to save
                   dataPath + this.fileName
                );
            }
        }
        private void PlayVideo()
        {
            LoadingColumnDef.Width = new GridLength(80);
            LoadingButton.Visibility = Visibility.Collapsed;
            if (play_port != 0)
            {
                NETPlayClient.PLAY_Stop(play_port);
                NETPlayClient.PLAY_CloseFile(play_port);
                play_port = 0;
            }
            var path = dataPath + this.fileName;
            var freePort = 0;
            NETPlayClient.PLAY_GetFreePort(ref freePort);
            play_port = freePort;
            if (play_port != 0)
            {
                var isSuccess = NETPlayClient.PLAY_OpenFile(play_port, path);
                if (isSuccess)
                {
                    isPlaying = true;
                    isPause = false;
                    RealPicture.Image = null;
                    RealPicture.Refresh();
                    NETPlayClient.PLAY_Play(play_port, hwnd);
                    NETPlayClient.PLAY_SetFileEndCallBack(play_port, _fDrawCbFunEx);
                    my_timer.Start();
                    PauseButton.Visibility = Visibility.Visible;
                    PlayButton.Visibility = Visibility.Collapsed;
                    FullscreenButton.Visibility = Visibility.Visible;
                    FullScreenColDef.Width = new GridLength(30);
                }
                else
                {
                    var lastError = NETPlayClient.PLAY_GetLastErrorEx();
                }

            }
        }



        public void SetMediaSource(string url, string thumb)
        {
            if (string.IsNullOrEmpty(url)) {
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    myDesciption.Text = "Không có video";
                    PlayedTimeTxt.Visibility = Visibility.Collapsed;
                    TotalLengthTxt.Visibility = Visibility.Collapsed;
                    PlayButton.Visibility = Visibility.Collapsed;
                }));
            }
            this.url = url;
            var splited = this.url.Split('/');
            if (splited.Length > 0)
            {
                this.fileName = splited[splited.Length - 1];
            }
            this.thumb = thumb;
            RealPicture.ImageLocation = thumb;
            RealPicture.WaitOnLoad = false;
        }

        public void SetDescription(string desc)
        {
            myDesciption.Text = desc;
        }

        

        private void Wc_DownloadFileCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            PlayVideo();
        }

        private void Wc_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (isPlaying) return;
            if (!string.IsNullOrEmpty(this.thumb))
            {
                Task.Delay(200).ContinueWith(t =>
                {
                    Dispatcher.BeginInvoke((Action)(() =>
                    {
                        var request = WebRequest.Create(this.thumb);
                        request.GetResponseAsync().ContinueWith(res=> {
                            RealPicture.Image = Bitmap.FromStream(res.Result.GetResponseStream());
                        });
                        
                    }));
                });
            }
            hwnd = RealPicture.Handle;
        }

        private void RealPicture_LoadCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
        }

        public bool isFull = false;
        private void FullscreenButton_Click(object sender, RoutedEventArgs e)
        {
            if (isFull)
            {
                // thu nhỏ
                isFull = false;
                if(RefPage is VideoOrderPage refVideoInstance)
                {
                    refVideoInstance.ExitFullScreen(this);
                } 
                else if (RefPage is BagOrderPage refBagOrderInstance)
                {
                    refBagOrderInstance.ExitFullScreen(this);
                }
                else if (RefPage is GreenBoxPage refGreenBoxInstance)
                {
                    refGreenBoxInstance.ExitFullScreen(this);
                }

                MySlider.Visibility = Visibility.Collapsed;
            }
            else
            {
                // phóng to
                isFull = true;
                Parent.Children.Remove(this);
                if (RefPage is VideoOrderPage refVideoInstance)
                {
                    refVideoInstance.GoToFullScreen(this);
                }
                else if (RefPage is BagOrderPage refBagOrderInstance)
                {
                    refBagOrderInstance.GoToFullScreen(this);
                }
                else if (RefPage is GreenBoxPage refGreenBoxInstance)
                {
                    refGreenBoxInstance.GoToFullScreen(this);
                }
                MySlider.Visibility = Visibility.Visible;
            }
            
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            PauseButton.Visibility = Visibility.Collapsed;
            PlayButton.Visibility = Visibility.Visible;
            isPause = true;
            NETPlayClient.PLAY_Pause(play_port, true);
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            if (isPlaying) return;
            if (play_port != 0)
            {
                my_timer.Stop();
                NETPlayClient.PLAY_Stop(play_port);
                NETPlayClient.PLAY_CloseFile(play_port);
                play_port = 0;
                isPause = false;
            }
        }

        private void MySlider_OnDragStarted(object sender, DragStartedEventArgs e)
        {
            if (isPlaying)
            {
                NETPlayClient.PLAY_Pause(play_port, true);
                isPlaying = false;
                isPause = true;
            }
        }

        private void MySlider_OnDragCompleted(object sender, DragCompletedEventArgs e)
        {
            var seekTime = MySlider.Value;
            var fileTime = NETPlayClient.PLAY_GetFileTime(play_port);
            NETPlayClient.PLAY_SetPlayPos(play_port, (float)(seekTime/ fileTime));
            NETPlayClient.PLAY_Pause(play_port, false);
            isPlaying = true;
            isPause = false;
        }

        private void MySlider_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var seekTime = MySlider.Value;
            var fileTime = NETPlayClient.PLAY_GetFileTime(play_port);
            NETPlayClient.PLAY_SetPlayPos(play_port, (float)(seekTime / fileTime));
            NETPlayClient.PLAY_Pause(play_port, false);
            isPlaying = true;
            isPause = false;
            my_timer.Start();
        }

        private void MySlider_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isPlaying)
            {
                my_timer.Stop();
                NETPlayClient.PLAY_Pause(play_port, true);
                isPlaying = false;
                isPause = true;
            }
        }
    }
}
