using GDevice.Common.BusinessModel;
using GDevice.Common.Utils;
using GDevice.Component;
using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GDevice.Common.UIModel;
using GDevice.Services;
using Microsoft.Extensions.DependencyInjection;
using log4net;
using QRCoder;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.Timers;
using Newtonsoft.Json;

namespace GDevice
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow
    {
        public static LoginWindow Instance;
        public static UserModel user;
        public bool logining = false;
        public LoginSettingModal loginSettingModal = new();
        public AccountFactorsModel accountFactor = new();
        public readonly ICameraService CameraService;
        public readonly IAuthService AuthService;
        public readonly Auth2Service Auth2Service;

        private static ILog _log = LogManager.GetLogger(typeof(LoginWindow));

        private static Timer _timer = new Timer();

        public LoginWindow(ICameraService cameraService, IAuthService authService, Auth2Service auth2Service)
        {
            InitializeComponent();
            Instance = this;
            AuthService = authService;
            CameraService = cameraService;
            Auth2Service = auth2Service;
            this.Title = $"GHTK CAMERA v{App.AppVersion} - ĐĂNG NHẬP";
            _timer.Interval = 1;
            _timer.Elapsed += TimerOnElapsed;
        }

        private async void TimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (MainWindow.OAuth != null && MainWindow.OAuth.state != null &&
                MainWindow.OAuth.state.name == "primary_device_required")
            {
                long expiresAt = MainWindow.OAuth.state.expires_at; // Timestamp của thời gian hết hạn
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
                var result = await AuthService.CheckQrScanStatus(MainWindow.OAuth.factor_id, MainWindow.OAuth.state.token,
                    MainWindow.OAuth.state.expires_at);
                if (result is { Success: true, Data: { access_token: not null} })
                {
                    _timer.Interval = 1;
                    _timer.Stop();
                    Dispatcher.Invoke(() =>
                    {
                        MainWindow.OAuth = result.Data;
                        MainWindow.OAuth.session_expire_at = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                        GetMe(result.Data);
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

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteLogin();
        }

        async private void ExecuteLogin()
        {
            
            // Check if the device ID has expired

            if (logining == false)
            {
                logining = true;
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
                logining = false;
            }
            else
            {
                LoginButton.IsEnabled = false;

                var checkUserVersionResult = await Auth2Service.CheckUserAuthVersion(account);
                BaseResponse<OAuthModel> result = null;
                if (checkUserVersionResult is { Data: { Version: var version } })
                {
                    if (version == 2)
                    {
                        result = await Auth2Service.GetToken(account, password);
                    }
                    else
                    {
                        result = await AuthService.GetToken(account, password);
                    }
                }
                else
                {
                    result = await AuthService.GetToken(account, password);
                }
                if(result != null)
                {
                    if (result.Success)
                    {
                        MainWindow.OAuth = result.Data;
                        // check mfa_required
                        if (MainWindow.OAuth.state != null && MainWindow.OAuth.state.name == "mfa_required" && MainWindow.OAuth.account_factors != null && MainWindow.OAuth.account_factors.Count > 0)
                        {

                            LoginButton.IsEnabled = true;
                            logining = false;
                            accountFactor = MainWindow.OAuth.account_factors[0];
                            foreach (var item in MainWindow.OAuth.account_factors)
                            {
                                switch (item.type)
                                {
                                    case "factor:totp":
                                        item.name = "TOTP";
                                        break;
                                    case "sms":
                                        item.name = "Sms";
                                        break;
                                    case "email":
                                        item.name = "Email";
                                        break;
                                    default:
                                        break;
                                }
                            }
                            FactorCbBox.ItemsSource = MainWindow.OAuth.account_factors;
                            FactorCbBox.SelectedItem = accountFactor;
                            switch (accountFactor.type)
                            {
                                case "sms":
                                case "email":
                                    // Call api request OTP
                                    switch (accountFactor.type)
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
                                    RequestOtp(MainWindow.OAuth, accountFactor.id);
                                    break;
                                case "factor:totp":
                                    FactorLabel.Content = "Google Authenticator";
                                    GoToOtp();
                                    break;
                                default:
                                    break;
                            }
                        }
                        else if (MainWindow.OAuth.state != null && MainWindow.OAuth.state.name == "password_expired")
                        {
                            LoginMessageLabel.Text = "Mật khẩu đã quá hạn.Vui lòng đổi mật khẩu.";
                        }
                        else if (MainWindow.OAuth.state != null && MainWindow.OAuth.state.name == "primary_device_required")
                        {
                            GoToQr();
                        }
                        else
                        {
                            GetMe(MainWindow.OAuth);
                        }

                    }
                    else
                    {
                        LoginButton.IsEnabled = true;
                        logining = false;
                        LoginMessageLabel.Text = result.Message;
                    }
                }
                else
                {
                    LoginButton.IsEnabled = true;
                    logining = false;
                    LoginMessageLabel.Text = "Có lỗi. Vui lòng thử lại.";
                }
                

            }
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

        public async void RequestOtp(OAuthModel authModel, string factorId)
        {
            try
            {
                var result = await AuthService.RequestOtp( authModel,  factorId,  authModel.state.token);


                if(result != null)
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

        async public void ConfirmOtp(OAuthModel authModel, string passCode, string factorId)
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
                var result = await AuthService.ConfirmOtp( authModel,  passCode,  factorId, saveDevice);
                if( result != null)
                {
                    if (result.Success && result.Data is { } otpOAuth)
                    {
                        // Thực hiện login
                        OtpTextBox.Text = "";
                        MainWindow.OAuth = otpOAuth;
                        MainWindow.OAuth.session_expire_at = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                        GetMe(MainWindow.OAuth);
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
                
            catch (Exception e )
            {
                MessageBox.Show("Exception " +e);

            }

        }

        public async void GetMe(OAuthModel oauth)
        {
            try
            {
                var result = await CameraService.GetMe();
                if (result is { Success: true } && result.Data.info is { forbidden: false })
                {
                    user = result.Data;
                    string miniAppVersion = ConfigurationManager.AppSettings["MinAppVersion"].ToString();
                    user.info.minVersion = miniAppVersion;
                    DoLogin(oauth);
                    string filePath = Path.Combine(Path.GetTempPath(), App.AppSessionFilePath);
                    File.WriteAllText(filePath, JsonConvert.SerializeObject(MainWindow.OAuth));
                }
                else
                {
                    logining = false;
                    LoginMessageLabel.Text = "Bạn không có quyền truy cập hệ thống\nLiên hệ bộ phận kĩ thuật để cấp quyền";
                }
                LoginButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                _log.Error($"GetMe", ex);
                logining = false;
                LoginMessageLabel.Text = "Bạn không có quyền truy cập hệ thống\nLiên hệ bộ phận kĩ thuật để cấp quyền";
                LoginButton.IsEnabled = true;
            }

        }


        private void DoLogin(OAuthModel oAuth)
        {
            LoginMessageLabel.Text = "";
            SaveLoginSession();
            BackToLogin();
            Hide();
            loginSettingModal.Hide();
            logining = false;
            MainWindow.OAuth = oAuth;
            MainWindow.user = user;
            var mainWindow = App.DiServiceProvider.GetService<MainWindow>();
            mainWindow?.Show();
        }

        private void SaveLoginSession()
        {
            var account = AccountTextBox.Text;
            var password = PasswordTextBox.Password;
            var isRemember = SaveLoginInfoCheckbox.IsChecked.Value ? "True" : "False";
            account = Helpers.EncryptEx(account);
            password = Helpers.EncryptEx(password);

            var savedSession = "{\"username\":\"my_username\",\"password\":\"my_password\", \"isRemember\": \"my_remember\"}";
            savedSession = savedSession.Replace("my_username", account);
            savedSession = savedSession.Replace("my_password", password);
            savedSession = savedSession.Replace("my_remember", isRemember);
            File.WriteAllText("session.txt", savedSession);

        }

        private void PasswordTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            ExecuteLogin();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void MetroWindow_Closed(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
        }


        //StompMessageSerializer serializer = new StompMessageSerializer();
        //public WebSocket ws;
        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            AccountTextBox.Focus();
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
                                username = Helpers.DecryptEx(mySession["username"].ToString());
                            }
                            if (mySession["password"] != null)
                            {
                                password = Helpers.DecryptEx(mySession["password"].ToString());
                            }
                            AccountTextBox.Text = username;
                            PasswordTextBox.Password = password;
                        }
                        SaveLoginInfoCheckbox.IsChecked = isRemember;
                    }
                }

            }
        }


        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.OtpRegion.Visibility = Visibility.Collapsed;
            this.LoginRegion.Visibility = Visibility.Visible;
        }

        private void BackToLogin()
        {
            this.OtpRegion.Visibility = Visibility.Collapsed;
            this.LoginRegion.Visibility = Visibility.Visible;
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
            this.GenerateQrCode(JsonConvert.SerializeObject(MainWindow.OAuth.state));
            _timer.Start();
            _timer.Interval = 2000;
        }

        private void ConfirmOtpButton_Click(object sender, RoutedEventArgs e)
        {
            if(OtpTextBox.Text.Trim().Length > 0)
            {
                ConfirmOtp(MainWindow.OAuth, OtpTextBox.Text.Trim(), accountFactor.id);
            }
        }

        private void FactorCbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FactorCbBox.SelectedItem is AccountFactorsModel af)
            {
                if(af.id != accountFactor.id) {
                    accountFactor = af;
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
                var response = await AuthService.GetToken(account, password);
                if (response.Success)
                {
                    MainWindow.OAuth = response.Data;
                    switch (accountFactor.type)
                    {
                        case "sms":
                        case "email":
                            // Call api request OTP
                            switch (accountFactor.type)
                            {
                                case "sms":
                                    FactorLabel.Content = "Sms";
                                    break;
                                case "email":
                                    FactorLabel.Content = "Email";
                                    break;
                            }
                            RequestOtp(MainWindow.OAuth, accountFactor.id);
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

        private void OtpTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            if (OtpTextBox.Text.Trim().Length > 0)
            {
                ConfirmOtp(MainWindow.OAuth, OtpTextBox.Text.Trim(), accountFactor.id);
            }
        }

        private void QrExpireRegion_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            logining = false;
            ExecuteLogin();
        }
    }
}
