using Microsoft.Extensions.DependencyInjection;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GDevice.Common.BusinessModel;
using GEntrance.Dto;
using RestSharp.Authenticators;

namespace GEntrance.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow
    {
        private Timer _timer;
        public LoginWindow()
        {
            InitializeComponent();
            _timer = new Timer(300000);
            _timer.Elapsed += TimerOnElapsed;
        }

        private void TimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            SendCameraStatus(App.ControllerIp);
        }

        private void LoginBtn_OnClick(object sender, RoutedEventArgs e)
        {
            var username = AccountBox.Text;
            var password = PasswordBox.Password;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                LoginMessageTxt.Text = "Thông tin đăng nhập không hợp lệ";
                return;
            }

            if (App.StationAccount.ContainsKey(username) == false)
            {
                LoginMessageTxt.Text = "Thông tin kho đăng nhập không hợp lệ";
                return;
            }

            SendCameraStatus(App.ControllerPcIp);
            switch (username)
            {
                case App.TanPhuTrung:
                    var tpt = App.DiServiceProvider.GetService<TpTWindow>();
                    tpt.Show();
                    break;
                case App.Vtv:
                    var vtv = App.DiServiceProvider.GetService<MainWindow>();
                    vtv.Show();
                    break;
            }
            this.Hide();
        }

        public static CameraInfo SendCameraStatus(String ip)
        {
            try
            {
                var client = new RestClient(App.BarierBaseUrl);
                client.Authenticator = new JwtAuthenticator("eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJHQkFSUklFUiIsInJvbGVzIjpbIlJPTEVfVVNFUiJdLCJpc3MiOiIvYXBpL2xvZ2luIn0.2OviYd6fMRnCOnyHru3-pv_v86JlTGvwyu_leVywGD8");
                var request = new RestRequest("/api/camera/ip", Method.PUT);
                request.AddParameter("ip", ip);

                IRestResponse<BaseResponse<CameraInfo>> response = client.Execute<BaseResponse<CameraInfo>>(request);

                if (response != null && response.Data != null && response.Data.Success)
                {
                    return response.Data.Data;
                }
                else
                {
                    throw new Exception("Không gửi được thông tin máy tính");
                }
            }
            catch (Exception e)
            {
                throw new Exception("Không gửi được thông tin máy tính");
            }
        }
    }
}
