using Microsoft.Extensions.DependencyInjection;
using NLog;
using System.Configuration;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Windows;
using System.Security.Cryptography;
using GCallCenter.Dto;
using GCallCenter.Services;
using System.Windows.Media;
using DeviceId;
using Newtonsoft.Json;
using System.Text;


namespace GCallCenter
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static readonly Logger Logger = LogManager.GetLogger("Application");
        public static IServiceProvider DiServiceProvider { get; set; }

        public static string Username = "";
        public static string AppVersion = "";
        public static string UserAgent = "";
        public static string DeviceId = "";
        public static readonly string Platform = "app_desktop";
        public static string AppSessionFilePath = "GCaller\\session.json";

        private static OAuthDto _oauth;

        public static class AppResources
        {
            public static SolidColorBrush SecondaryGreenBrush;
            public static SolidColorBrush AccentGreenBrush;
            public static SolidColorBrush AccentGreenFocusBrush;
            public static SolidColorBrush AccentRedBrush;
        }

        public static class Services
        {
            public static IAuthService AuthService;
            public static IAuthService Auth2Service;
            public static IDialService DialService;
        }

        public static Dictionary<string, string> MyEnv { get; set; } = new() {
            { "AuthBaseUrl", "https://auth.giaohangtietkiem.vn/" },
            { "BaseUrl", "https://iot.ghtk.vn/" },
            { "ClientId", "01F32NNR1DH43GK7PYH89514AH" },
            { "ClientKey", "eqL4W5648Pv3KSHvXwBTewLBhL8tHR5j" },
        };

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<MainWindow>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDialService, DialService>();
            services.AddScoped<Auth2Service>();
        }

        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            LogManager.LoadConfiguration("nlog.config");
            SetupExceptionHandling();
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            AppVersion = ConfigurationManager.AppSettings["AppVersion"];
            UserAgent = $"GCallCenter_v{AppVersion} {System.Runtime.InteropServices.RuntimeInformation.OSDescription}";
            //DeviceId = new DeviceIdBuilder()
            //    .AddMachineName()
            //    .AddOsVersion()
            //    .AddMacAddress()
            //    .OnWindows(windows => windows
            //        .AddProcessorId()
            //        .AddMotherboardSerialNumber()
            //        .AddSystemDriveSerialNumber())
            //    .ToString();

            var idBuilder = new DeviceIdBuilder()
                .OnWindows(windows => windows
                    .AddProcessorId()
                    .AddMotherboardSerialNumber()
                    .AddSystemDriveSerialNumber()
                    .AddMacAddressFromWmi(excludeWireless: true, excludeNonPhysical: true))
                .ToString();

            // Hash the raw device ID using SHA256
            DeviceId = GenerateFixedLengthId(idBuilder, 60);

            DiServiceProvider = serviceCollection.BuildServiceProvider();
            Services.AuthService = DiServiceProvider.GetService<IAuthService>() ?? new AuthService();
            Services.DialService = DiServiceProvider.GetService<IDialService>() ?? new DialService();
            Services.Auth2Service = DiServiceProvider.GetService<Auth2Service>() ?? new Auth2Service();


            AppResources.SecondaryGreenBrush = TryFindResource("SecondaryGreenBrush") as SolidColorBrush;
            AppResources.AccentGreenBrush = TryFindResource("AccentGreenBrush") as SolidColorBrush;
            AppResources.AccentGreenFocusBrush = TryFindResource("AccentGreenFocusBrush") as SolidColorBrush;
            AppResources.AccentRedBrush = TryFindResource("AccentRedBrush") as SolidColorBrush;

            if (e.Args.Length > 0)
            {
                // Sub Process
                string sKey = e.Args[0];
                string baseDirectory = e.Args[1].Trim();
                string appVersion = e.Args[2];
                if (sKey == "CheckingUpdate")
                {
                    var wlWindow = new CheckUpdateWindow(baseDirectory, appVersion);
                    wlWindow.Show();
                }
            }
            else
            {
                //var mainWindow = DiServiceProvider.GetService<MainWindow>();
                //if (mainWindow != null) mainWindow.Show();

                var mainWindow = DiServiceProvider.GetService<MainWindow>();

                //Kiểm tra xem có session cũ không 
                string filePath = Path.Combine(Path.GetTempPath(), AppSessionFilePath);
                var isLogined = true;

                OAuthDto result = null;

                if (!File.Exists(filePath))
                {

                    isLogined = false;
                }
                else
                {
                    // Đọc nội dung JSON
                    string jsonString = File.ReadAllText(filePath);

                    // Deserialize về kiểu MyClass
                    result = JsonConvert.DeserializeObject<OAuthDto>(jsonString);
                    if (string.IsNullOrEmpty(result.AccessToken))
                        isLogined = false;
                    else
                    {
                        isLogined = IsTokenExpired(result.AccessToken) == false;
                    }
                }

                if (isLogined == false || result == null)
                {
                    if (mainWindow != null) mainWindow.Show();
                }
                else
                {
                    result.SessionExpireAt = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                    App.SetAuth(result);
                    mainWindow?.Show();
                    mainWindow.DoEnterMainScreen();
                    File.WriteAllText(filePath, JsonConvert.SerializeObject(App.GetAuth()));
                }
            }
        }

        static string GenerateFixedLengthId(string input, int length)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                // Convert the hash to a Base64 string
                string base64Hash = Convert.ToBase64String(hashBytes);

                // Trim or pad the Base64 string to ensure it is exactly 'length' characters
                if (base64Hash.Length > length)
                    return base64Hash.Substring(0, length);
                else
                    return base64Hash.PadRight(length, '0'); // Pad with '0' if shorter
            }
        }

        public bool IsTokenExpired(string jwtToken)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwtToken);

            // Tìm claim 'exp'
            var expClaim = token.Claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim == null)
            {
                // Không có exp => không xác định, tuỳ bạn xử lý
                return true; // Giả sử coi như hết hạn
            }

            // Chuyển exp thành số nguyên (Unix time)
            if (!long.TryParse(expClaim.Value, out long expUnix))
            {
                // exp không parse được => coi như hết hạn
                return true;
            }

            // Lấy thời gian hiện tại (UTC) dưới dạng Unix time (giây)
            long nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // So sánh
            // Nếu exp <= now => token đã hết hạn hoặc sắp hết hạn
            return expUnix <= nowUnix;
        }

        private void SetupExceptionHandling()
        {
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
                LogUnhandledException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");

            DispatcherUnhandledException += (_, e) =>
            {
                LogUnhandledException(e.Exception, "Application.Current.DispatcherUnhandledException");
                e.Handled = true;
            };

            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                LogUnhandledException(e.Exception, "TaskScheduler.UnobservedTaskException");
                e.SetObserved();
            };
        }
        private void LogUnhandledException(Exception exception, string source)
        {
            string message = $"Unhandled exception ({source})";
            try
            {
                System.Reflection.AssemblyName assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName();
                message = $"Unhandled exception in {assemblyName.Name} v{assemblyName.Version}";
            }
            catch (Exception ex)
            {
                Logger.Error("Exception in LogUnhandledException", ex);
            }
            finally
            {
                Logger.Error(message, exception);
            }
        }

        public static string GetEnv(string key)
        {
            MyEnv.TryGetValue(key, out string? value);
            return string.IsNullOrEmpty(value) ? string.Empty : value;
        }

        public static void SetAuth(OAuthDto authDto)
        {
            _oauth = authDto;
        }
        public static OAuthDto GetAuth()
        {
            return _oauth;
        }
    }

}
