using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using NReco.VideoConverter;
using static GDevice.Common.Utils.Constants;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for DownloadVideoModal.xaml
    /// </summary>
    public partial class DownloadVideoModal : Window, INotifyPropertyChanged
    {
        private static Dictionary<IntPtr, int> PortHolderByHandleId = new Dictionary<IntPtr, int>();
        private static fDrawCBFunEx fDrawCBFunEx;

        public static DrawPen BigPen = new()
        {
            DrawFont = new Font("Arial", 10),
            DrawBrush = new SolidBrush(System.Drawing.Color.White),
            PositionX = 15,
            PositionY = 15,
        };

        public DownloadVideoModal()
        {
            InitializeComponent();
            fDataCallBack = new fDataCallBack(DownLoadDataCallBack);
            fDrawCBFunEx = new fDrawCBFunEx(DrawCBCallBackEx);
            m_DownloadPosCallBack = new fTimeDownLoadPosCallBack(DownLoadPosCallBack);
            FolderBrowserDialogService = new FolderBrowserDialog();
            FolderBrowserDialogService.RootFolder = Environment.SpecialFolder.Desktop;
        }

        private void DrawCBCallBackEx(int port, IntPtr hdc, IntPtr dwUser)
        {
            var gr = Graphics.FromHdc(hdc);
            var drawPen = BigPen;
            gr.DrawString(MainWindow.user.info.fullname, drawPen.DrawFont, drawPen.DrawBrush, drawPen.PositionX,
                drawPen.PositionY);
        }

        public void HandleShowDownloadFilePathDialog(object sender, RoutedEventArgs e)
        {
            if (FolderBrowserDialogService.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                SelectedDownloadFilePath = FolderBrowserDialogService.SelectedPath;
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

        private void DownLoadPosCallBack(IntPtr lPlayHandle, uint dwTotalSize, uint dwDownLoadSize, int index,
            NET_RECORDFILE_INFO recordfileinfo, IntPtr dwUser)
        {
            var finded = DownloadItems.FirstOrDefault(x => x.DownloadID == lPlayHandle);
            if (finded != null)
            {
                int value = 0;
                if (DOWNLOAD_END == (int)dwDownLoadSize)
                {
                    value = DOWNLOAD_END;
                }
                else if (DOWNLOAD_FAILED == (int)dwDownLoadSize)
                {
                    value = DOWNLOAD_FAILED;
                }
                else
                {
                    if (dwDownLoadSize >= dwTotalSize)
                    {
                        value = 100;
                    }
                    else
                    {
                        value = (int)(dwDownLoadSize * 100 / dwTotalSize);
                    }
                }

                //finded.Size = Math.Round(((double)dwTotalSize / 1024), 2).ToString();
                finded.Size = dwTotalSize.ToString();
                finded.Percentage = value;
                if (value == 100 || value == DOWNLOAD_END || value == DOWNLOAD_FAILED)
                {
                    var isSuccess = false;
                    if (value == 100 || value == DOWNLOAD_END)
                    {
                        isSuccess = true;
                        finded.ShowDownloadProgress = false;
                        finded.ShowDownloadSuccess = true;
                        finded.ShowDownloadFailed = false;
                    }

                    if (value == DOWNLOAD_FAILED)
                    {
                        finded.ShowDownloadProgress = false;
                        finded.ShowDownloadSuccess = false;
                        finded.ShowDownloadFailed = true;
                    }

                    NETPlayClient.PLAY_Stop(finded.FreePort);
                    NETPlayClient.PLAY_CloseStream(finded.FreePort);
                    // if (isSuccess)
                    //     Task.Delay(500).ContinueWith(t =>
                    //     {
                    //         MainWindow.InsertText(MainWindow.user.info.username, finded.DownloadFilePath,
                    //             $"{finded.FilePath}/{finded.FileName}");
                    //     });
                }
            }
        }



        private bool QueryFile(DateTime startTime, DateTime endTime, ref NET_RECORDFILE_INFO[] infos, ref int fileCount,
            IntPtr m_LoginID, int channel)
        {
            //set stream type 设置码流类型
            EM_STREAM_TYPE streamType = (EM_STREAM_TYPE)1;
            IntPtr pStream = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)));
            Marshal.StructureToPtr((int)streamType, pStream, true);
            NETClient.SetDeviceMode(m_LoginID, EM_USEDEV_MODE.RECORD_STREAM_TYPE, pStream);
            //query record file 查询录像文件
            bool ret = NETClient.QueryRecordFile(m_LoginID, channel, EM_QUERY_RECORD_TYPE.ALL, startTime, endTime, null,
                ref infos, ref fileCount, m_WaitTime, false);
            if (false == ret)
            {
                return false;
            }

            return true;
        }

        private int DownLoadDataCallBack(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize,
            IntPtr dwUser)
        {
            if (PortHolderByHandleId.ContainsKey(lRealHandle))
            {
                var result = NETPlayClient.PLAY_InputData(PortHolderByHandleId[lRealHandle], pBuffer, dwBufSize);
            }

            return 0;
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

            var deviceInfo = await MainWindow.LoginWithHighLevelSecurityEx(SelectedCam.Tag.Dvr);

            if (deviceInfo.loginId != IntPtr.Zero)
            {
                // Login thành công
                int fileCount = 0;
                NET_RECORDFILE_INFO[] recordFileArray = new NET_RECORDFILE_INFO[5000];
                DateTime m_startTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, StartTime.Hour,
                    StartTime.Minute, StartTime.Second);
                DateTime m_endTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, EndTime.Hour,
                    EndTime.Minute, EndTime.Second);
                var duration = m_endTime - m_startTime;
                if (duration.TotalMinutes > 60)
                {
                    MessageBox.Show("Thời gian tải video tối đa là 60 phút. Vui lòng thử lại");
                    return;
                }
                var resultQueryFile = QueryFile(m_startTime, m_endTime, ref recordFileArray, ref fileCount,
                    deviceInfo.loginId, SelectedCam.ChannelNo - 1);
                if (false == resultQueryFile)
                {
                    MessageBox.Show("Có lỗi khi tìm kiếm video. Vui lòng thử lại");
                    return;
                }

                if (0 == fileCount)
                {
                    MessageBox.Show("Không tìm thấy video. Vui lòng thử lại");
                    return;
                }

                var downloadFilePath = $"{Path.GetTempPath()}{Guid.NewGuid()}.mp4";
                var isNoConvert = true;
                if (isNoConvert)
                {
                    var unSignFileName = Helpers.ConvertToUnSign(FileName);
                    downloadFilePath = $"{SelectedDownloadFilePath}/{unSignFileName}.mp4";
                }
                int freePort = 0;
                NETPlayClient.PLAY_GetFreePort(ref freePort);
                if (freePort != 0)
                {
                    NETPlayClient.PLAY_SetStreamOpenMode(freePort, 1);
                    NETPlayClient.PLAY_OpenStream(freePort, IntPtr.Zero, 0, 1024 * 1024 * 50);
                    NETPlayClient.PLAY_RigisterDrawFun(freePort, fDrawCBFunEx, IntPtr.Zero);
                    NETPlayClient.PLAY_Play(freePort, IntPtr.Zero);
                    NETPlayClient.PLAY_StartDataRecordEx(freePort, downloadFilePath, 5, null, IntPtr.Zero);
                    var m_DownloadID = NETClient.DownloadByTime(deviceInfo.loginId, SelectedCam.ChannelNo - 1,
                        EM_QUERY_RECORD_TYPE.ALL, m_startTime, m_endTime, null, m_DownloadPosCallBack, IntPtr.Zero,
                        fDataCallBack, IntPtr.Zero, IntPtr.Zero);
                    if (IntPtr.Zero == m_DownloadID)
                    {
                        System.Windows.MessageBox.Show("Có lỗi khi tải video : " + NETClient.GetLastError());
                        MainWindow.Instance.HandleLogAction(LogActionType.Download_Video_Playback,
                            new LogActionInfo()
                            {
                                NoOfCam = SelectedCam.ChannelNo,
                                ChannelId = $"{SelectedCam.Tag.Dvr.StationId}_{SelectedCam.Tag.Dvr.DvrNo}_{SelectedCam.ChannelNo}",
                                ChannelIds = new List<string>()
                                {
                                    $"{SelectedCam.Tag.Dvr.StationId}_{SelectedCam.Tag.Dvr.DvrNo}_{SelectedCam.ChannelNo}"
                                },
                                DvrIds = new List<string>() { SelectedCam.Tag.Dvr.Id },
                                StartTime = m_startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                EndTime = m_endTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            }, string.Empty);
                    }
                    else
                    {
                        if (m_endTime > recordFileArray[fileCount - 1].endtime.ToDateTime())
                        {
                            m_endTime = recordFileArray[fileCount - 1].endtime.ToDateTime();
                        }

                        var videoLength = (m_endTime - m_startTime).ToString(@"hh\:mm\:ss");
                        if (PortHolderByHandleId.ContainsKey(m_DownloadID))
                        {
                            PortHolderByHandleId[m_DownloadID] = freePort;
                        }
                        else
                        {
                            PortHolderByHandleId.Add(m_DownloadID, freePort);
                        }

                        var newDownloadItem = new DownloadItem()
                        {
                            DownloadID = m_DownloadID,
                            FileName = FileName + ".mp4",
                            FilePath = SelectedDownloadFilePath,
                            DownloadFilePath = downloadFilePath,
                            FreePort = freePort,
                            Stt = (DownloadItems.Count + 1).ToString(),
                            Cam = SelectedCam.ChannelName,
                            Length = videoLength.ToString(),
                            LengthSecond = (m_endTime - m_startTime).TotalSeconds,
                            channelModel = SelectedCam,
                            Percentage = 0,
                            Size = "0",
                            StartTime = m_startTime,
                            EndTime = m_endTime
                        };

                        MainWindow.Instance.HandleLogAction(LogActionType.Download_Video_Playback,
                            new LogActionInfo()
                            {
                                Status = 1,
                                Platform = "app_desktop",
                                Version = MainWindow.AppVersion,
                                Length = newDownloadItem.LengthSecond,
                                DvrIds = new List<string>() { newDownloadItem.channelModel.Tag.Dvr.Id },
                                ChannelId = $"{newDownloadItem.channelModel.Tag.Dvr.StationId}_{newDownloadItem.channelModel.Tag.Dvr.DvrNo}_{newDownloadItem.channelModel.ChannelNo}",
                                ChannelIds = new List<string>() { $"{newDownloadItem.channelModel.Tag.Dvr.StationId}_{newDownloadItem.channelModel.Tag.Dvr.DvrNo}_{newDownloadItem.channelModel.ChannelNo}" },
                                StartTime = newDownloadItem.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                EndTime = newDownloadItem.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            }, string.Empty);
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
                }
            }
            else
            {
                MessageBox.Show("Đăng nhập vào đầu thu không thành công. Vui lòng thử lại");
            }
        }

        private void HandleAutoGenerateFileName(object sender, RoutedEventArgs e)
        {
            if (SelectedCam == null)
            {
                MessageBox.Show("Vui lòng chọn CAM.");
                return;
            }

            if (SelectedCam != null && StartTime != null && EndTime != null)
            {
                DateTime m_startTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, StartTime.Hour,
                    StartTime.Minute, StartTime.Second);
                DateTime m_endTime = new(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, EndTime.Hour,
                    EndTime.Minute, EndTime.Second);
                var buildFileName =
                    $"{SelectedCam.ChannelName.Replace("/", "")}_{m_startTime:dd_MM_yyyy_HH_mm_ss}&{m_endTime:dd_MM_yyyy_HH_mm_ss}";
                FileName = buildFileName;
            }
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Visibility = Visibility.Hidden;
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
        }


        private ChannelTreeModel _selectedCam;

        public ChannelTreeModel SelectedCam
        {
            get => this._selectedCam;
            set
            {
                if (value != this._selectedCam)
                {
                    this._selectedCam = value;
                    NotifyPropertyChanged("SelectedCam");
                }
            }
        }


        private DateTime _startTime;

        public DateTime StartTime
        {
            get => this._startTime;
            set
            {
                if (value != this._startTime)
                {
                    this._startTime = value;
                    NotifyPropertyChanged("StartTime");
                }
            }
        }


        private DateTime _endTime;

        public DateTime EndTime
        {
            get => this._endTime;
            set
            {
                if (value != this._endTime)
                {
                    this._endTime = value;
                    NotifyPropertyChanged("EndTime");
                }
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
                if (value != this._selectedDate)
                {
                    this._selectedDate = value;
                    NotifyPropertyChanged("SelectedDate");
                }
            }
        }

        private string _selectedDownloadFilePath = $"{Directory.GetCurrentDirectory()}\\videos";

        public string SelectedDownloadFilePath
        {
            get => this._selectedDownloadFilePath;
            set
            {
                if (value != this._selectedDownloadFilePath)
                {
                    this._selectedDownloadFilePath = value;
                    NotifyPropertyChanged("SelectedDownloadFilePath");
                }
            }
        }


        private ObservableCollection<DownloadItem> _downloadItems = new();

        public ObservableCollection<DownloadItem> DownloadItems
        {
            get => this._downloadItems;
            set
            {
                if (value != this._downloadItems)
                {
                    this._downloadItems = value;
                    NotifyPropertyChanged("DownloadItems");
                }
            }
        }

        private List<ChannelTreeModel> _ListCam = new List<ChannelTreeModel>();

        public List<ChannelTreeModel> ListCam
        {
            get { return this._ListCam; }
            set
            {
                if (value != this._ListCam)
                {
                    this._ListCam = value;
                    NotifyPropertyChanged("ListCam");
                }
            }
        }

        public List<TruckCameraModel> ListTruckCam { get; set; } = new List<TruckCameraModel>();

        private static fDataCallBack fDataCallBack;
        private static fTimeDownLoadPosCallBack m_DownloadPosCallBack;

        private const int DOWNLOAD_END = -1;
        private const int DOWNLOAD_FAILED = -2;

        private bool isStartInterval = false;

        private FolderBrowserDialog FolderBrowserDialogService;

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void SelectCam_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectCam.SelectedItem != null)
            {
                SelectCam.ToolTip = (SelectCam.SelectedItem as ChannelTreeModel)?.ChannelName;
            }
        }
    }
}