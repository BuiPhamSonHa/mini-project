using System;
using System.Threading.Tasks;
using System.Windows;

namespace GBarrier
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static readonly log4net.ILog ApplicationExceptionLog = log4net.LogManager.GetLogger(typeof(App));
        public static IServiceProvider DiServiceProvider { get; set; }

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
/*                var mainWindown = (MainWindow)DiServiceProvider.GetService(typeof(MainWindow));
                if (mainWindown != null) mainWindown.Show();*/
                var mainWindown = new MainWindow();
                mainWindown.Show();
            }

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
