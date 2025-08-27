using GBarrier.Model;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Threading;
using System.Net;
using System.IO.Compression;
using System.ComponentModel;
using System.Windows.Controls;

namespace GBarrier.Components
{
    /// <summary>
    /// Interaction logic for HandleUpdate.xaml
    /// </summary>
    public partial class HandleUpdate : Window
    {

        public static HandleUpdate instance;

        public string AppTempPath = "";
        public string AppCurrentTempPath = "";
        public static Process CheckUpdateProcess;

        public HandleUpdate()
        {
            InitializeComponent();
            AppTempPath = $"{Path.GetTempPath()}GBarrier";
            if (Directory.Exists(AppTempPath) == false)
                Directory.CreateDirectory(AppTempPath);
            AppCurrentTempPath = $"{AppTempPath}\\Current";
            if (Directory.Exists(AppCurrentTempPath) == false)
                Directory.CreateDirectory(AppCurrentTempPath);
        }

        private void UpdateApplicationNowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: AppVersionDto appVersionDto })
            {
                // Tải file mới về
                var pid = Process.GetCurrentProcess();
                var GBarriers = Process.GetProcessesByName("GBarrier");
                foreach (var process in GBarriers)
                {
                    if (process.Id != pid.Id)
                    {
                        process.Kill();
                    }
                }
                var folderPath = $"{AppTempPath}\\{appVersionDto.Name}_v{appVersionDto.Version}";
                if (Directory.Exists(folderPath) == false)
                    Directory.CreateDirectory(folderPath);
                var zipPath = $"{folderPath}\\{appVersionDto.Name}_v{appVersionDto.Version}.zip";
                UpdateBtnIcon.Visibility = Visibility.Visible;
                UpdateBtnIcon.Spin = true;
                UpdateBtnIcon.IsEnabled = false;
                DownloadFile(appVersionDto.DownloadLink, folderPath, zipPath, appVersionDto.Version);
            }
        }

        private async void DownloadFile(string url, string folderName, string filename, string appVersion)
        {
            if (File.Exists(filename))
            {
                File.Delete(filename);
            }
            if (Directory.Exists(folderName))
            {
                DeleteInFolder(folderName);
            }
            var webClient = new WebClient();
            webClient.DownloadFileCompleted += delegate (object sender, AsyncCompletedEventArgs args)
            {

                if (File.Exists(filename))
                {
                    ZipFile.ExtractToDirectory(filename, folderName);
                    var folders = Directory.GetDirectories(folderName, "GBarrier_v*");
                    if (folders.Length > 0)
                    {
                        DeleteInFolder(AppCurrentTempPath);
                        var folder = folders[0];
                        CopyFilesRecursively(folder, AppCurrentTempPath);
                        // Tắt app 
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                UpdateBtnIcon.Visibility = Visibility.Collapsed;
                                UpdateBtnIcon.Spin = false;
                                UpdateBtnIcon.IsEnabled = true;
                                this.Close();
                            });
                            string sAppPath = $"{AppCurrentTempPath}\\GBarrier\\GBarrier.exe";
                            var processInfo = new ProcessStartInfo(sAppPath);
                            var format = string.Format(
                                "CheckingUpdate \" {0} \" {1}",
                                AppDomain.CurrentDomain.BaseDirectory, appVersion);
                            processInfo.Arguments = format;
                            CheckUpdateProcess = CreateProcess(processInfo);
                        });
                    }
                }
            };
            await webClient.DownloadFileTaskAsync(new Uri(url), filename);
        }

        public static void DeleteInFolder(string path)
        {
            var di = new DirectoryInfo(path);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                if (dir.Name == "videos" || dir.Name == "image" || dir.Name == "data" || dir.Name == "logs")
                    continue;
                dir.Delete(true);
            }
        }

        public static void CopyFilesRecursively(string sourcePath, string targetPath)
        {

            //Now Create all of the directories
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }

            //Copy all the files & Replaces any files with the same name
            foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
            }
        }

        public Process CreateProcess(ProcessStartInfo startInfo)
        {
            var newProcess = Process.Start(startInfo);
            return newProcess;
        }

    }
}
