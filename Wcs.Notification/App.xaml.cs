using log4net.Config;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Wcs.Notification
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static readonly log4net.ILog ApplicationExceptionLog = log4net.LogManager.GetLogger(typeof(App));
        public static string BaseUrl;
        public static string NeverMindThisLine;
        public static int GetConfigInterval;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            NeverMindThisLine = ConfigurationManager.AppSettings["NeverMindThisLine"];
            BaseUrl = ConfigurationManager.AppSettings["BaseUrl"];
            var getConfigInterval = ConfigurationManager.AppSettings["GetConfigInterval"].ToString();
            GetConfigInterval = string.IsNullOrEmpty(getConfigInterval) ? 2000 : int.Parse(getConfigInterval);
            XmlConfigurator.Configure(new System.IO.FileInfo("log4net.config"));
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
