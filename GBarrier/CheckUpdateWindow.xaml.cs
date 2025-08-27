using System;
using System.Collections.Generic;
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
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Path = System.IO.Path;

namespace GBarrier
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
            _appCurrentTempPath = $"{Path.GetTempPath()}GBarrier\\Current\\GBarrier";
        }

        private void CheckUpdateWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            Task.Delay(2000).ContinueWith(t =>
            {
                try
                {
                    _log.Info($"[CheckUpdateWindow] Copy: {_appCurrentTempPath}, To: {_baseAppPath}");
                    MainWindow.DeleteInFolder(_baseAppPath);
                    MainWindow.CopyFilesRecursively(_appCurrentTempPath, _baseAppPath);
                    Dispatcher.Invoke(() =>
                    {
                        StatusTxt.Text = $"Cập nhật thành công GBarrier {_appVersion}.";
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(Close);
                            Process.Start($"{_baseAppPath}\\GBarrier.exe");
                        });
                    });
                }
                catch (Exception exception)
                {
                    _log.Error($"[CheckUpdateWindow] Copy: {_appCurrentTempPath}, To: {_baseAppPath}.\n{exception.StackTrace}");
                    Dispatcher.Invoke(() =>
                    {
                        StatusTxt.Text = $"Cập nhật không thành công GBarrier.\nCopy: {_appCurrentTempPath}, To: {_baseAppPath}\nErrorMessage: {exception.Message}";
                    });
                }

            });

        }
    }
}
