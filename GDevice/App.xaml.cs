using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using ControlzEx.Standard;
using DeviceId;
using GDevice.Common.BusinessModel;
using GDevice.Services;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace GDevice
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        public static long KillSessionTimeStamp = 5 * 60 * 1000;
        private static readonly log4net.ILog ApplicationExceptionLog = log4net.LogManager.GetLogger(typeof(App));
        public static string DeviceId = "";
        public static string AppVersion = "";
        public static string UserAgent = "";
        public static string MinAppVersion = "";
        public static string AppDesktopReleaseKey = "APP_DESKTOP_RELEASE";
        public static string AppSessionFilePath = "GDevice\\session.json";
        public static IServiceProvider DiServiceProvider { get; set; }
        public static Dictionary<string, string> MyEnv { get; set; } = new() {
            { "AuthBaseUrl", "https://auth.giaohangtietkiem.vn/" },
            { "BaseUrl", "https://iot.ghtk.vn/" },
            { "BaseDvrUrl", "https://dvr.giaohangtietkiem.vn/" },
            { "ClientId", "01F32NNR1DH43GK7PYH89514AH" },
        };

        public static Dictionary<string, string> ProductionEnv { get; set; } = new()
        {
            { "AuthBaseUrl", "https://auth.giaohangtietkiem.vn/" },
            { "BaseUrl", "https://iot.ghtk.vn/" },
            { "BaseDvrUrl", "https://dvr.giaohangtietkiem.vn/" },
            { "ClientId", "01F32NNR1DH43GK7PYH89514AH" },
        };
        public static Dictionary<string, string> LabEnv = new() {
            {"AuthBaseUrl","https://auth.ghtklab.com/"},
            {"BaseUrl", "https://iot.ghtklab.com/" },
            { "BaseDvrUrl", "https://dvr.ghtklab.com/" },
            {"ClientId", "01F322W76YME2NA9BS48PJ7A8D" },
        };
        // public static Dictionary<string, string> MyEnv { get; set; } = new() {
        //     {"AuthBaseUrl","https://auth.ghtklab.com/"},
        //     {"BaseUrl","https://iot.ghtklab.com/"},
        //     {"BaseDvrUrl","https://dvr.ghtklab.com/"},
        //     {"ClientId", "01F322W76YME2NA9BS48PJ7A8D" },
        // };

        public App()
        {
            // MyEnv = LabEnv;
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            DiServiceProvider = serviceCollection.BuildServiceProvider();
            AppVersion = ConfigurationManager.AppSettings["AppVersion"];
            MinAppVersion = ConfigurationManager.AppSettings["MinAppVersion"];
            if (string.IsNullOrEmpty(ConfigurationManager.AppSettings["AppDesktopReleaseKey"]) == false)
            {
                AppDesktopReleaseKey = ConfigurationManager.AppSettings["AppDesktopReleaseKey"];
            }
            if (ConfigurationManager.AppSettings["KillSessionTimeStamp"] != null)
            {
                KillSessionTimeStamp = Convert.ToInt32(ConfigurationManager.AppSettings["KillSessionTimeStamp"]);
                if (KillSessionTimeStamp == 0 || KillSessionTimeStamp < 5 * 60 * 1000)
                    KillSessionTimeStamp = 5 * 60 * 1000;
            }
            UserAgent = $"GDevice_v{AppVersion} {System.Runtime.InteropServices.RuntimeInformation.OSDescription}";

            //var idBuilder = new DeviceIdBuilder()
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
        private void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<LoginWindow>();
            services.AddTransient<MainWindow>();
            services.AddScoped<ICameraService, CameraService>();
            services.AddScoped<IAdmcsmService, AdmcsmService>();
            services.AddScoped<ITrackerService, TrackerService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDvrService, DvrService>();
            services.AddScoped<IGdmsService, GdmsService>();

            services.AddScoped<Auth2Service>();

        }

        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            SetupExceptionHandling();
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
                var loginWindow = DiServiceProvider.GetService<LoginWindow>();

                // Kiểm tra xem có session cũ không
                string filePath = Path.Combine(Path.GetTempPath(), AppSessionFilePath);
                var isLogined = true;
                OAuthModel result = null;
                if (!File.Exists(filePath))
                {
                    
                    isLogined = false;
                }
                else
                {
                    // Đọc nội dung JSON
                    string jsonString = File.ReadAllText(filePath);

                    // Deserialize về kiểu MyClass
                    result = JsonConvert.DeserializeObject<OAuthModel>(jsonString);
                    if (string.IsNullOrEmpty(result.access_token))
                        isLogined = false;
                    else
                    {
                        isLogined = IsTokenExpired(result.access_token) == false;
                    }
                }

                if (isLogined == false || result == null)
                {
                    if (loginWindow != null) loginWindow.Show();
                }
                else
                {
                    GDevice.MainWindow.OAuth = result;
                    GDevice.MainWindow.OAuth.session_expire_at = ((DateTimeOffset)DateTime.Now.AddHours(30)).ToUnixTimeSeconds();
                    loginWindow.GetMe(result);
                }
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
                ApplicationExceptionLog.Error("Exception in LogUnhandledException", ex);
            }
            finally
            {
                ApplicationExceptionLog.Error(message, exception);
            }
        }
    }
}
