using DnsClient;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GCallCenter.Dto;
using GCallCenter.Utils;
using Newtonsoft.Json.Linq;
using System.Security.Principal;
using NLog;
using Newtonsoft.Json;
using QRCoder;
using System.Drawing;

namespace GCallCenter.Modules
{
    /// <summary>
    /// Interaction logic for AuthenticationModule.xaml
    /// </summary>
    public partial class AuthenticationModule
    {
        private static readonly Logger _log = LogManager.GetLogger("AuthenticationModule");
        private static System.Timers.Timer _timer = new System.Timers.Timer();
        // Event định nghĩa kiểu dữ liệu của sự kiện
        public event EventHandler LoginSuccess;

        private void OnLoginSuccess()
        {
            // Phát sự kiện khi người dùng đăng nhập thành công
            LoginSuccess?.Invoke(this, EventArgs.Empty);
        }

        private bool _logining = false;
        private AccountFactorsDto _accountFactor = new();
        public AuthenticationModule()
        {
            InitializeComponent();
            _timer.Interval = 1;
            _timer.Elapsed += TimerOnElapsed;
        }

        private async void TimerOnElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (App.GetAuth() != null && App.GetAuth() != null &&
                App.GetAuth().State.Name == "primary_device_required")
            {
                long expiresAt = App.GetAuth().State.ExpiresAt; // Timestamp của thời gian hết hạn
                DateTime currentTime = DateTime.UtcNow; // Lấy thời gian hiện tại (UTC)
                DateTime expirationTime = DateTimeOffset.FromUnixTimeSeconds(expiresAt).UtcDateTime; // Chuyển đổi timestamp sang DateTime

                TimeSpan timeRemaining = expirationTime - currentTime; // Tính thời gian còn lại

                if (timeRemaining.TotalSeconds <= 0)
                {
                    // Nếu thời gian đã hết hạn
                    _timer.Interval = 1;
                    _timer.Stop();
                    Dispatcher.Invoke(() =>
                    {
                        QrExpireLeftRegion.Visibility = Visibility.Collapsed;
                        QrExpireRegion.Visibility = Visibility.Visible;
                    });
                    return;

                }
                // Kiểm tra xem Qr này được quét chưa
                var result = await App.Services.AuthService.CheckQrScanStatus(App.GetAuth().FactorId, App.GetAuth().State.Token, App.GetAuth().State.ExpiresAt);
                if (result is { Success: true, Data: { AccessToken: not null } })
                {
                    _timer.Interval = 1;
                    _timer.Stop();
                    Dispatcher.Invoke(() =>
                    {
                        result.Data.SessionExpireAt = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                        App.SetAuth(result.Data);
                        DoLogin(result.Data);
                        //GetMe(result.Data);
                    });
                    return;
                }
                // Biến lưu kết quả
                string timeRemainingString;

                if (timeRemaining.TotalMinutes < 1)
                {
                    timeRemainingString = $"{timeRemaining.Seconds}s"; // Nếu dưới 1 phút, chỉ hiển thị số giây
                }
                else
                {
                    timeRemainingString = $"{(int)timeRemaining.TotalMinutes}m{timeRemaining.Seconds}s"; // Nếu trên 1 phút, hiển thị phút và giây
                }

                Dispatcher.Invoke(() =>
                {
                    QrExpireLeftTxt.Text = timeRemainingString;
                });
            }
        }

        private void ConfirmOtpButton_Click(object sender, RoutedEventArgs e)
        {
            if (OtpTextBox.Text.Trim().Length > 0)
            {
                ConfirmOtp(App.GetAuth(), OtpTextBox.Text.Trim(), _accountFactor.Id);
            }
        }

        private void OtpTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            if (OtpTextBox.Text.Trim().Length > 0)
            {
                ConfirmOtp(App.GetAuth(), OtpTextBox.Text.Trim(), _accountFactor.Id);
            }
        }

        private void FactorCbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FactorCbBox.SelectedItem is AccountFactorsDto af)
            {
                if (af.Id != _accountFactor.Id)
                {
                    _accountFactor = af;
                    Retry();
                }

            }
        }
        private async void Retry()
        {
            var account = AccountTextBox.Text;
            var password = PasswordTextBox.Password;

            try
            {
                var response = await App.Services.AuthService.GetToken(account, password);
                if (response.Success)
                {
                    App.SetAuth(response.Data);
                    switch (_accountFactor.Type)
                    {
                        case "sms":
                        case "email":
                            // Call api request OTP
                            switch (_accountFactor.Type)
                            {
                                case "sms":
                                    FactorLabel.Content = "Sms";
                                    break;
                                case "email":
                                    FactorLabel.Content = "Email";
                                    break;
                            }
                            RequestOtp(App.GetAuth(), _accountFactor.Id);
                            break;
                        case "factor:totp":
                            FactorLabel.Content = "Google Authenticator";
                            GoToOtp();
                            break;
                    }
                }
                else
                {
                    MessageBox.Show(response.Message);
                }
            }
            catch (Exception)
            {

            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.OtpRegion.Visibility = Visibility.Collapsed;
            this.LoginRegion.Visibility = Visibility.Visible;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // var password = Helpers.Encrypt("H01cungb@ngthu@@@@@@@@@@");
            // var d = Helpers.Decrypt(password);
            ExecuteLogin();
            // OnLoginSuccess();
        }

        private void PasswordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                // Cập nhật thuộc tính Tag dựa trên trạng thái của Password
                passwordBox.Tag = string.IsNullOrEmpty(passwordBox.Password);
            }
        }
        private void PasswordTextBox_OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            ExecuteLogin();
        }

        async private void ExecuteLogin()
        {

            if (_logining == false)
            {
                _logining = true;
            }
            else
            {
                return;
            }
            var account = AccountTextBox.Text;
            var password = PasswordTextBox.Password;
            //if (isRemember)
            //{
            //    account = "printer";
            //    password = "*V*m2X2s!s9";
            //}
            if (string.IsNullOrEmpty(account) ||
            string.IsNullOrWhiteSpace(account) ||
            string.IsNullOrEmpty(password) ||
            string.IsNullOrWhiteSpace(password))
            {
                LoginMessageLabel.Text = "Sai thông tin đăng nhập";
                _logining = false;
            }
            else
            {
                LoginButton.IsEnabled = false;

                try
                {
                    App.Username = account;

                    var checkUserVersionResult = await App.Services.Auth2Service.CheckUserAuthVersion(account);
                    BaseResponse<OAuthDto> result = null;

                    if (checkUserVersionResult is { Data: { Version: var version} }) 
                    {
                        if(version == 2) 
                        {
                            result = await App.Services.Auth2Service.GetToken(account, password);
                        }
                        else
                        {
                            result = await App.Services.AuthService.GetToken(account, password);
                        }
                    }
                    else
                    {
                        result = await App.Services.AuthService.GetToken(account, password);
                    }

                    //var result = await App.Services.AuthService.GetToken(account, password);
                    if (result != null)
                    {
                        if (result.Success)
                        {
                            App.SetAuth(result.Data);
                            // check mfa_required
                            if (result.Data.State != null && result.Data.State.Name == "mfa_required" &&
                                result.Data.AccountFactors is
                                {
                                    Count: > 0
                                })
                            {

                                LoginButton.IsEnabled = true;
                                _logining = false;
                                _accountFactor = result.Data.AccountFactors[0];
                                foreach (var item in result.Data.AccountFactors)
                                {
                                    switch (item.Type)
                                    {
                                        case "factor:totp":
                                            item.Name = "TOTP";
                                            break;
                                        case "sms":
                                            item.Name = "Sms";
                                            break;
                                        case "email":
                                            item.Name = "Email";
                                            break;
                                    }
                                }

                                FactorCbBox.ItemsSource = result.Data.AccountFactors;
                                FactorCbBox.SelectedItem = _accountFactor;
                                switch (_accountFactor.Type)
                                {
                                    case "sms":
                                    case "email":
                                        // Call api request OTP
                                        switch (_accountFactor.Type)
                                        {

                                            case "sms":
                                                FactorLabel.Content = "Sms";
                                                break;
                                            case "email":
                                                FactorLabel.Content = "Email";
                                                break;
                                            default:
                                                break;
                                        }

                                        RequestOtp(result.Data, _accountFactor.Id);
                                        break;
                                    case "factor:totp":
                                        FactorLabel.Content = "Google Authenticator";
                                        GoToOtp();
                                        break;
                                    default:
                                        break;
                                }
                            }
                            else if (result.Data.State != null && result.Data.State.Name == "password_expired")
                            {
                                LoginMessageLabel.Text = "Mật khẩu đã quá hạn.Vui lòng đổi mật khẩu.";
                            }
                            else if(result.Data.State != null && result.Data.State.Name == "primary_device_required")
                            {
                                GoToQr();
                            }    
                            else
                            {
                                DoLogin(result.Data);
                            }

                        }
                        else
                        {
                            LoginMessageLabel.Text = result.Message;
                        }
                    }
                    else
                    {
                        LoginMessageLabel.Text = "Có lỗi. Vui lòng thử lại.";
                    }
                }
                catch (Exception e)
                {
                    LoginMessageLabel.Text = "Tài khoản hoặc Mật khẩu không đúng.";
                }
                finally
                {
                    LoginButton.IsEnabled = true;
                    _logining = false;
                }

            }
        }
        public async void RequestOtp(OAuthDto authModel, string factorId)
        {
            try
            {
                var result = await App.Services.AuthService.RequestOtp(authModel, factorId, authModel.State.Token);


                if (result != null)
                {
                    if (result.Success)
                    {
                        // Hiển thị textBox để nhập mã OTP
                        GoToOtp();
                    }
                    else
                    {
                        MessageBox.Show(result.Message);
                    }
                }
                else
                {
                    MessageBox.Show(result.Message);

                }

            }
            catch (Exception)
            {


            }

        }

        async public void ConfirmOtp(OAuthDto authModel, string passCode, string factorId)
        {
            try
            {
                bool saveDevice = false;
                if (SaveDevice.IsChecked == true)
                {
                    saveDevice = true;

                }
                else
                {
                    saveDevice = false;

                }
                var result = await App.Services.AuthService.ConfirmOtp(authModel, passCode, factorId, saveDevice);
                if (result != null)
                {
                    if (result.Success && result.Data is { } otpOAuth)
                    {
                        // Thực hiện login
                        OtpTextBox.Text = "";
                        otpOAuth.SessionExpireAt = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                        App.SetAuth(otpOAuth);
                        DoLogin(otpOAuth);
                    }
                    else
                    {
                        MessageBox.Show(result.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Có lỗi xin vui lòng thử lại ");

                }
            }

            catch (Exception e)
            {
                MessageBox.Show("Có lỗi xin vui lòng thử lại ");
            }

        }

        public void DoLogin(OAuthDto oauth)
        {
            try
            {
                LoginMessageLabel.Text = "";
                LoginButton.IsEnabled = true;    
                SaveLoginSession();

                //Back to login
                this.QRCodeImage.Visibility = Visibility.Collapsed;
                this.OtpRegion.Visibility = Visibility.Collapsed;
                this.LoginRegion.Visibility = Visibility.Visible;

                _logining = false;
                App.SetAuth(oauth);
                OnLoginSuccess();
                string filePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), App.AppSessionFilePath);
                File.WriteAllText(filePath, JsonConvert.SerializeObject(App.GetAuth()));
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                _logining = false;
                LoginMessageLabel.Text = "Bạn không có quyền truy cập hệ thống\nLiên hệ bộ phận kĩ thuật để cấp quyền";
                LoginButton.IsEnabled = true;
            }
        }

        private void GoToOtp()
        {
            this.LoginRegion.Visibility = Visibility.Collapsed;
            this.OtpRegion.Visibility = Visibility.Visible;
            this.OtpTextBox.Focus();
        }

        private void GoToQr()
        {
            this.LoginRegion.Visibility = Visibility.Collapsed;
            this.QrRegion.Visibility = Visibility.Visible;
            QrExpireLeftRegion.Visibility = Visibility.Visible;
            QrExpireRegion.Visibility = Visibility.Collapsed;
            this.GenerateQrCode(JsonConvert.SerializeObject(App.GetAuth().State));
            _timer.Start();
            _timer.Interval = 2000;
        }

        private void GenerateQrCode(string json)
        {
            // Tạo QR Code từ JSON
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(json, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    // Tạo hình ảnh QR Code
                    var qrCodeImage = qrCode.GetGraphic(20);

                    // Chuyển hình ảnh sang BitmapImage để hiển thị trong WPF
                    BitmapImage bitmapImage = ConvertBitmapToBitmapImage(qrCodeImage);

                    // Gán hình ảnh cho Image control trong WPF
                    QRCodeImage.Source = bitmapImage;
                }
            }
        }

        private BitmapImage ConvertBitmapToBitmapImage(Bitmap bitmap)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
                memoryStream.Position = 0;

                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memoryStream;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();

                return bitmapImage;
            }
        }

        private void SaveLoginSession()
        {
            var account = AccountTextBox.Text;
            var password = PasswordTextBox.Password;
            var isRemember = SaveLoginInfoCheckbox.IsChecked.Value ? "True" : "False";
            account = Helpers.Encrypt(account);
            password = Helpers.Encrypt(password);

            var savedSession = "{\"username\":\"my_username\",\"password\":\"my_password\", \"isRemember\": \"my_remember\"}";
            savedSession = savedSession.Replace("my_username", account);
            savedSession = savedSession.Replace("my_password", password);
            savedSession = savedSession.Replace("my_remember", isRemember);
            File.WriteAllText("session.txt", savedSession);

        }

        private void AuthenticationModule_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (File.Exists("session.txt"))
            {
                string text = File.ReadAllText("session.txt");
                if (!string.IsNullOrEmpty(text))
                {
                    JObject mySession = JObject.Parse(text);
                    string username = "";
                    string password = "";
                    bool isRemember = false;

                    if (mySession["isRemember"] != null)
                    {
                        isRemember = mySession["isRemember"].ToString() == "True" ? true : false;
                        if (isRemember)
                        {
                            if (mySession["username"] != null)
                            {
                                username = Helpers.Decrypt(mySession["username"].ToString());
                            }
                            if (mySession["password"] != null)
                            {
                                password = Helpers.Decrypt(mySession["password"].ToString());
                            }
                            AccountTextBox.Text = username;
                            PasswordTextBox.Password = password;
                            PasswordTextBox.Tag = password;
                        }
                        SaveLoginInfoCheckbox.IsChecked = isRemember;
                    }
                }

            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            this.OtpRegion.Visibility = Visibility.Collapsed;
            this.QrRegion.Visibility = Visibility.Collapsed;
            this.LoginRegion.Visibility = Visibility.Visible;
        }

        private void QrExpireRegion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _logining = false;
            ExecuteLogin();
        }
    }
}
