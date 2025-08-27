using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;
using System.Windows.Threading;
using GCallCenter.Utils;
using NLog;
using Path = System.IO.Path;

namespace GCallCenter
{
    /// <summary>
    /// Interaction logic for CheckUpdateWindow.xaml
    /// </summary>
    public partial class CheckUpdateWindow
    {
        private string _baseAppPath;
        private string _appCurrentTempPath = "";
        private string _appVersion = "";
        private static readonly Logger _log = LogManager.GetLogger("Application");
        public CheckUpdateWindow(string appPath, string appVersion)
        {
            InitializeComponent();
            _appVersion = appVersion;
            _baseAppPath = appPath;
            _appCurrentTempPath = $"{Path.GetTempPath()}GCaller\\Current\\GCaller";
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
                        StatusTxt.Text = $"Cập nhật thành công GCaller {_appVersion}.";
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(Close);
                            Process.Start($"{_baseAppPath}\\GCallCenter.exe");
                        });
                    });
                }
                catch (Exception exception)
                {
                    _log.Error($"[CheckUpdateWindow] Copy: {_appCurrentTempPath}, To: {_baseAppPath}.\n{exception.StackTrace}");
                    Dispatcher.Invoke(() =>
                    {
                        StatusTxt.Text = $"Cập nhật không thành công GCaller.\nCopy: {_appCurrentTempPath}, To: {_baseAppPath}\nErrorMessage: {exception.Message}";
                    });
                }

            });

        }
    }
}
