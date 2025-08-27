using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using GDevice.Common.Utils;

namespace GDevice
{
    /// <summary>
    /// Interaction logic for CheckUpdateWindow.xaml
    /// </summary>
    public partial class CheckUpdateWindow
    {
        private string _baseAppPath;
        private string _appCurrentTempPath = "";
        private string _appVersion = "";
        private log4net.ILog _log = log4net.LogManager.GetLogger(typeof(CheckUpdateWindow));
        public CheckUpdateWindow(string appPath, string appVersion)
        {
            InitializeComponent();
            _appVersion = appVersion;
            _baseAppPath = appPath;
            _appCurrentTempPath = $"{Path.GetTempPath()}GDevice\\Current\\GDevice";
        }

        private void CheckUpdateWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            Task.Delay(2000).ContinueWith(t =>
            {
                try
                {
                    _log.Info($"[CheckUpdateWindow] Copy: {_appCurrentTempPath}, To: {_baseAppPath}");
                    Helpers.DeleteInFolder(_baseAppPath);
                    Helpers.CopyFilesRecursively(_appCurrentTempPath, _baseAppPath);
                    Dispatcher.Invoke(() =>
                    {
                        StatusTxt.Text = $"Cập nhật thành công GDevice {_appVersion}.";
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(Close);
                            Process.Start($"{_baseAppPath}\\GDevice.exe");
                        });
                    });
                }
                catch (Exception exception)
                {
                    _log.Error($"[CheckUpdateWindow] Copy: {_appCurrentTempPath}, To: {_baseAppPath}.\n{exception.StackTrace}");
                    Dispatcher.Invoke(() =>
                    {
                        StatusTxt.Text = $"Cập nhật không thành công GDevice.\nCopy: {_appCurrentTempPath}, To: {_baseAppPath}\nErrorMessage: {exception.Message}";
                    });
                }
                
            });
            
        }
    }
}
