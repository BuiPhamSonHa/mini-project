using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Page;
using Newtonsoft.Json.Linq;
using static GDevice.Common.Utils.Constants;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;
using Timer = System.Timers.Timer;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for DownloadTruckVideoModal.xaml
    /// </summary>
    public partial class DownloadTruckVideoModal : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        private FolderBrowserDialog _folderBrowserDialogService;

        private bool isStartInterval = false;

        private readonly List<string> _subIds = new List<string>();

        private TruckCameraModel _selectedCam;

        public TruckCameraModel SelectedCam
        {
            get => this._selectedCam;
            set
            {
                if (value == this._selectedCam) return;
                this._selectedCam = value;
                NotifyPropertyChanged("SelectedCam");
            }
        }


        private DateTime _startTime;

        public DateTime StartTime
        {
            get => this._startTime;
            set
            {
                if (value == this._startTime) return;
                this._startTime = value;
                NotifyPropertyChanged("StartTime");
            }
        }


        private DateTime _endTime;

        public DateTime EndTime
        {
            get => this._endTime;
            set
            {
                if (value == this._endTime) return;
                this._endTime = value;
                NotifyPropertyChanged("EndTime");
            }
        }


        private string _fileName;

        public string FileName
        {
            get => this._fileName;
            set
            {
                if (value != this._fileName)
                {
                    this._fileName = value;
                    NotifyPropertyChanged("FileName");
                }
            }
        }


        private const int m_WaitTime = 5000;


        private string _selectedDateText;

        public string SelectedDateText
        {
            get => this._selectedDateText;
            set
            {
                if (value != this._selectedDateText)
                {
                    this._selectedDateText = value;
                    NotifyPropertyChanged("SelectedDateText");
                }
            }
        }

        private DateTime _selectedDate;

        public DateTime SelectedDate
        {
            get => this._selectedDate;
            set
            {
                if (value == this._selectedDate) return;
                this._selectedDate = value;
                NotifyPropertyChanged("SelectedDate");
            }
        }

        private string _selectedDownloadFilePath = $"{Directory.GetCurrentDirectory()}\\videos";

        public string SelectedDownloadFilePath
        {
            get => this._selectedDownloadFilePath;
            set
            {
                if (value == this._selectedDownloadFilePath) return;
                this._selectedDownloadFilePath = value;
                NotifyPropertyChanged("SelectedDownloadFilePath");
            }
        }


        private ObservableCollection<DownloadItem> _downloadItems = new ObservableCollection<DownloadItem>();

        public ObservableCollection<DownloadItem> DownloadItems
        {
            get => this._downloadItems;
            set
            {
                if (value == this._downloadItems) return;
                this._downloadItems = value;
                NotifyPropertyChanged("DownloadItems");
            }
        }

        private List<TruckCameraModel> _listCam = new List<TruckCameraModel>();

        public List<TruckCameraModel> ListCam
        {
            get => this._listCam;
            set
            {
                if (value == this._listCam) return;
                this._listCam = value;
                NotifyPropertyChanged("ListCam");
            }
        }

        private ConcurrentDictionary<string, DownloadItem> _downloadItemsHolder =
            new ConcurrentDictionary<string, DownloadItem>();

        private Timer _myTimer = null;

        public DownloadTruckVideoModal()
        {
            InitializeComponent();
            _folderBrowserDialogService = new FolderBrowserDialog();
            _folderBrowserDialogService.RootFolder = Environment.SpecialFolder.Desktop;
            _myTimer = new Timer();
            _myTimer.Interval = 500;
            _myTimer.Elapsed += MyTimerOnElapsed;
            _myTimer.Start();
            if (Directory.Exists(_selectedDownloadFilePath) == false)
            {
                Directory.CreateDirectory(_selectedDownloadFilePath);
            }
        }

        private void MyTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (DownloadItems.Count == 0) return;
            foreach (var downloadItem in DownloadItems.Where(x =>
                         (x.Percentage < 100 || x.State != 3) && x.ShowDownloadFailed == false))
            {
                MainWindow.Instance.CameraService.TruckQueryDownloadTaskStatus(downloadItem
                    .TruckDownloadTaskId).ContinueWith(t =>
                {
                    if (t.Result is { Data: { Count: > 0 } })
                    {
                        downloadItem.Percentage = t.Result.Data[0].Percent;
                        downloadItem.State = t.Result.Data[0].State;
                        if (downloadItem.Percentage == 100 && downloadItem.State == 3)
                        {
                            Task.Run(() =>
                            {
                                Task.Delay(500);
                                MainWindow.Instance.CameraService
                                    .TruckQueryDownloadFileList(downloadItem.TruckDownloadTaskId).ContinueWith(
                                        downloadFileListTask =>
                                        {
                                            var listFileRes = downloadFileListTask.Result;
                                            if (listFileRes != null && listFileRes.Data is { Count: > 0 })
                                            {
                                                var file = listFileRes.Data.First();
                                                var fileContent =
                                                    MainWindow.Instance.CameraService.TruckQueryDownloadFileToLocal(
                                                        file.Name,
                                                        file.Directory);
                                                if (fileContent != null && fileContent.Length > 0)
                                                {
                                                    downloadItem.ShowDownloadProgress = false;
                                                    downloadItem.ShowDownloadSuccess = true;
                                                    downloadItem.ShowDownloadFailed = false;
                                                    File.WriteAllBytes(
                                                        $"{downloadItem.FilePath}\\{downloadItem.FileName}",
                                                        fileContent);
                                                    MainWindow.Instance.CameraService.TruckDeleteTask(downloadItem
                                                        .TruckDownloadTaskId);
                                                }
                                                else
                                                {
                                                    downloadItem.ShowDownloadProgress = false;
                                                    downloadItem.ShowDownloadSuccess = false;
                                                    downloadItem.ShowDownloadFailed = true;
                                                    downloadItem.ErrorMessage =
                                                        string.IsNullOrEmpty(listFileRes.Message)
                                                            ? "Có lỗi khi tải video.Vui lòng thử lại"
                                                            : listFileRes.Message;
                                                    MainWindow.Instance.CameraService.TruckDeleteTask(downloadItem
                                                        .TruckDownloadTaskId);
                                                }
                                            }
                                            else
                                            {
                                                downloadItem.ShowDownloadProgress = false;
                                                downloadItem.ShowDownloadSuccess = false;
                                                downloadItem.ShowDownloadFailed = true;
                                                if (listFileRes != null)
                                                    downloadItem.ErrorMessage =
                                                        string.IsNullOrEmpty(listFileRes.Message)
                                                            ? "Có lỗi khi tải video.Vui lòng thử lại"
                                                            : listFileRes.Message;
                                                MainWindow.Instance.CameraService.TruckDeleteTask(downloadItem
                                                    .TruckDownloadTaskId);
                                            }
                                        });
                            });
                        }
                    }
                    else
                    {
                        downloadItem.ShowDownloadProgress = false;
                        downloadItem.ShowDownloadSuccess = false;
                        downloadItem.ShowDownloadFailed = true;
                        downloadItem.ErrorMessage = string.IsNullOrEmpty(t.Result.Message)
                            ? "Có lỗi khi tải video.Vui lòng thử lại"
                            : t.Result.Message;
                        MainWindow.Instance.CameraService.TruckDeleteTask(downloadItem.TruckDownloadTaskId);
                    }
                });
            }
        }

        private void SelectCam_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectCam.SelectedItem != null)
            {
                SelectCam.ToolTip = (SelectCam.SelectedItem as TruckCameraModel)?.CameraName;
            }
        }

        public void HandleShowDownloadFilePathDialog(object sender, RoutedEventArgs e)
        {
            if (_folderBrowserDialogService.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                SelectedDownloadFilePath = _folderBrowserDialogService.SelectedPath;
        }

        private void HandleOpenFileInFolder(object sender, RoutedEventArgs e)
        {
            var downloadItemFilePath = (sender as Button).Tag.ToString();
            if (!string.IsNullOrEmpty(downloadItemFilePath))
            {
                Process.Start(downloadItemFilePath);
            }
        }

        public async Task SetInterval(Action action, TimeSpan timeout)
        {
            await Task.Delay(timeout).ConfigureAwait(false);
            action();
            var prevList = DownloadItems.ToList();
            if (prevList.Any(x => x.ShowDownloadProgress))
            {
                await SetInterval(action, timeout);
            }
            else
            {
                isStartInterval = false;
            }
        }

        private void HandleAutoGenerateFileName(object sender, RoutedEventArgs e)
        {
            if (SelectedCam == null)
            {
                System.Windows.Forms.MessageBox.Show("Vui lòng chọn CAM.");
                return;
            }

            if (SelectedCam != null && StartTime != null && EndTime != null)
            {
                DateTime m_startTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, StartTime.Hour,
                    StartTime.Minute, StartTime.Second);
                DateTime m_endTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, EndTime.Hour,
                    EndTime.Minute, EndTime.Second);
                var buildFileName =
                    $"{SelectedCam.CameraName.Replace("/", "")}_{m_startTime:dd_MM_yyyy_HH_mm_ss}&{m_endTime:dd_MM_yyyy_HH_mm_ss}";
                FileName = buildFileName;
            }
        }

        private async void HandleDownloadFile(object sender, RoutedEventArgs e)
        {
            #region Validate dữ liệu

            if (SelectedCam == null)
            {
                MessageBox.Show("Vui lòng chọn CAM.");
                return;
            }

            if (string.IsNullOrEmpty(SelectedDownloadFilePath))
            {
                MessageBox.Show("Vui lòng chọn đường dẫn lưu video.");
                return;
            }

            if (StartTime == null || EndTime == null)
            {
                MessageBox.Show("Vui lòng chọn thời gian tải video.");
                return;
            }

            if (StartTime == EndTime)
            {
                MessageBox.Show("Thời gian bắt đầu và kết thúc không được giống nhau");
                return;
            }

            if (StartTime > EndTime)
            {
                MessageBox.Show("Thời gian kết thúc phải lớn hơn thời gian bắt đầu");
                return;
            }

            if (string.IsNullOrEmpty(FileName))
            {
                MessageBox.Show("Vui lòng nhập tên video.");
                return;
            }

            #endregion


            StartTime = new DateTime(this.SelectedDate.Year, this.SelectedDate.Month, this.SelectedDate.Day,
                this.StartTime.Hour, this.StartTime.Minute, this.StartTime.Second);
            EndTime = new DateTime(this.SelectedDate.Year, this.SelectedDate.Month, this.SelectedDate.Day,
                this.EndTime.Hour, this.EndTime.Minute, this.EndTime.Second);
            var newId = Guid.NewGuid();

            MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
            {
                Action = "downloadVideoPlayBack",
                Info = new LogActionInfo()
                {
                    ChannelId = $"{this.SelectedCam.StationId}_{this.SelectedCam.LicensePlate}_{this.SelectedCam.SetupPosition}",
                    ChannelIds = new List<string>()
                    {
                        $"{this.SelectedCam.StationId}_{this.SelectedCam.LicensePlate}_{this.SelectedCam.SetupPosition}"
                    },
                    Platform = "app_desktop",
                    Version = MainWindow.AppVersion,
                    Status = 1,
                    Length = (EndTime - StartTime).TotalSeconds,

                    StartTime = StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                },
            });


            var videoLength = (EndTime - StartTime).ToString(@"hh\:mm\:ss");
            var newDownloadItem = new DownloadItem()
            {
                TruckDownloadID = newId.ToString(),
                FileName = FileName + ".mp4",
                FilePath = SelectedDownloadFilePath,
                Stt = (DownloadItems.Count + 1).ToString(),
                Cam = SelectedCam.CameraName,
                Length = videoLength,
                LengthSecond = (EndTime - StartTime).TotalSeconds,
                TruckCameraModel = SelectedCam,
                Percentage = 0,
                Size = "0"
            };

            var createRes = await MainWindow.Instance.CameraService.TruckCreateDownloadTask(SelectedCam.LicensePlate,
                SelectedCam.SetupPosition, StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime.ToString("yyyy-MM-dd HH:mm:ss"));
            if (createRes != null && createRes.Data != null)
            {
                newDownloadItem.TruckDownloadTaskId = createRes.Data.TaskId;
                DownloadItems.Add(newDownloadItem);
                if (isStartInterval == false)
                {
                    isStartInterval = true;
                    _ = SetInterval(() =>
                    {
                        var prevList = DownloadItems.ToList();
                        DownloadItems = new ObservableCollection<DownloadItem>(prevList);
                    }, TimeSpan.FromSeconds(2));
                }
            }
            else
            {
                var noti = new NotificationModal();
                if (createRes != null) noti.SetMessage(createRes.Message);
                noti.Show();
            }
        }


        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Visibility = Visibility.Hidden;
        }

        private void ClearHistory_OnClick(object sender, RoutedEventArgs e)
        {
            DownloadItems.Clear();
        }
    }
}