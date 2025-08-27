using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DeviceId;
using GEntrance.Services;
using GEntrance.Utils;
using GEntrance.Views;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using ToastNotifications;
using ToastNotifications.Lifetime;
using ToastNotifications.Position;

namespace GEntrance
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        public static readonly Notifier Notifier = new(cfg =>
        {
            cfg.PositionProvider = new PrimaryScreenPositionProvider(Corner.BottomRight, 10, 10);

            cfg.LifetimeSupervisor = new TimeAndCountBasedLifetimeSupervisor(
                notificationLifetime: TimeSpan.FromSeconds(3),
                maximumNotificationCount: MaximumNotificationCount.FromCount(5));

            cfg.Dispatcher = Application.Current.Dispatcher;
        });
        public static class AppResources
        {
            public static SolidColorBrush PrimaryColor;
            public static SolidColorBrush DangerColor;

        }

        public const string TanPhuTrung = "tpt@ghtk.vn";
        public const string Vtv = "vtv@ghtk.vn";

        public static readonly Dictionary<string, bool> StationAccount = new()
        {
            {
                TanPhuTrung, true
            },
            {
                Vtv, true
            }
        };

        private static readonly ILog ApplicationExceptionLog = Functions.GetLogger("ApplicationExceptionLog");
        public static string DeviceId = "";
        public static string AppVersion = "";
        public static string UserAgent = "";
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
            {"ClientId", "01F322W76YME2NA9BS48PJ7A8D" },
        };

        public static string LayoutType;
        public static string GateName;
        public static string BarierBaseUrl;
        public static string VisionBaseUrl;
        public static string ControllerSn;
        public static string ControllerMac;
        public static string ControllerIp;
        public static string ControllerPort;
        public static string ControllerMask;
        public static string ControllerGateway;
        public static string ControllerPcIp;
        public static string StationId;
        public static string LineOne;
        public static string LineTwo;

        public static string LineThree;
        public static string LineFour;

        public static string SerialPortVersion;
        public static string SerialPortNo;

        public static long WaitingVisionDetect = 1000;
        public static long BarrierOpenDuration = 8;
        public static long DelayPushLog = 20000;

        public static Stopwatch CTimer = new Stopwatch();


        public App()
        {
            CTimer = new Stopwatch();
            CTimer.Start();
            MyEnv = ProductionEnv;
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);


            DiServiceProvider = serviceCollection.BuildServiceProvider();

            LayoutType = ConfigurationManager.AppSettings["LayoutType"];
            GateName = ConfigurationManager.AppSettings["GateName"];
            VisionBaseUrl = ConfigurationManager.AppSettings["VisionBaseUrl"];
            BarierBaseUrl = ConfigurationManager.AppSettings["BARRIER_BASE_URL"];
            AppVersion = ConfigurationManager.AppSettings["AppVersion"];
            ControllerSn = ConfigurationManager.AppSettings["ControllerSn"];
            ControllerMac = ConfigurationManager.AppSettings["ControllerMac"];
            ControllerIp = ConfigurationManager.AppSettings["ControllerIp"];
            ControllerPort = ConfigurationManager.AppSettings["ControllerPort"];
            ControllerMask = ConfigurationManager.AppSettings["ControllerMask"];
            ControllerGateway = ConfigurationManager.AppSettings["ControllerGateway"];
            ControllerPcIp = ConfigurationManager.AppSettings["ControllerPcIp"];
            StationId = ConfigurationManager.AppSettings["StationId"];
            LineOne = ConfigurationManager.AppSettings["LineOne"];
            LineTwo = ConfigurationManager.AppSettings["LineTwo"];
            LineThree = ConfigurationManager.AppSettings["LineThree"];
            LineFour = ConfigurationManager.AppSettings["LineFour"];
            SerialPortVersion = ConfigurationManager.AppSettings["SerialPortVersion"];
            SerialPortNo = ConfigurationManager.AppSettings["SerialPortNo"];
            BarrierOpenDuration = Convert.ToInt64(ConfigurationManager.AppSettings["BARRIER_OPEN_DURATION"]);
            DelayPushLog = Convert.ToInt64(ConfigurationManager.AppSettings["DelayPushLog"]);

            // AppVersion = ConfigurationManager.AppSettings["AppVersion"];
            UserAgent = $"GEntrance_v{AppVersion} {System.Runtime.InteropServices.RuntimeInformation.OSDescription}";
            DeviceId = new DeviceIdBuilder()
                .AddMachineName()
                .AddOsVersion()
                .AddMacAddress()
                .OnWindows(windows => windows
                    .AddProcessorId()
                    .AddMotherboardSerialNumber()
                    .AddSystemDriveSerialNumber())
                .ToString();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<MainWindow>();
            services.AddTransient<HumanManageWindow>();
            services.AddTransient<TpTWindow>();
            services.AddTransient<CardManagementWindow>();
            services.AddScoped<IBarrierService, BarrierService>();
        }

        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            AppResources.PrimaryColor = Functions.HexToSolidColor("#069255");
            AppResources.DangerColor = Functions.HexToSolidColor("#cf304a");


            SetupExceptionHandling();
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
