using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Component.VideoBox;
using GDevice.Websocket;
using MahApps.Metro.IconPacks;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using static GDevice.Common.Utils.Constants;
using Application = System.Windows.Application;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using ContextMenu = System.Windows.Controls.ContextMenu;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MessageBox = System.Windows.MessageBox;
using Timer = System.Timers.Timer;
using UserControl = System.Windows.Controls.UserControl;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for TruckPlayback.xaml
    /// </summary>
    public partial class TruckPlaybackPage : UserControl
    {


        public static TruckPlaybackPage instance;
        private string _searchText;
        private DispatcherTimer _searchTimer;
        public bool LiveStreamFetching = false;


        public static List<TruckCameraModel> SelectedCameras = new List<TruckCameraModel>();
        public int currentSelectBoxIndex = 0;
        public bool openChannelByDoubleClick = false;

        // Paging
        public int limit = 64;
        public int offset = 1;

        // Danh sách ở TreeView
        public ObservableCollection<ProvinceModel> StationTrees = new();

        private static readonly HttpClient client = new();


        public bool is_fullscreen = false;

        public string layout_setting = "2x2";


        public int numberOfLiveBox = 4;


        private bool FormLoaded = false;

        public List<LiveBoxInfo> PlaybackBoxes = new List<LiveBoxInfo>();

        public List<TruckPlaybackBox> AllPlaybackBox = new List<TruckPlaybackBox>();
        public List<TruckPlaybackBox> ListActivePlaybackBox = new List<TruckPlaybackBox>();

        public List<TruckCameraModel> OrginalListTruckCamera = new List<TruckCameraModel>();
        public TruckCameraWebsocketClient GClient { get; set; } = new TruckCameraWebsocketClient();
        public Dictionary<string, bool> TruckCameraSubscribers { get; set; }

        public TruckPlaybackBox currentSelectedPlaybackBox;
        DownloadTruckVideoModal downloadVideoModal = new DownloadTruckVideoModal();
        private System.Timers.Timer todayGuard_timer = new System.Timers.Timer();
        public Line TodayGuard;
        public Canvas TrackCanvas;
        public bool isPause = false;


        public List<Task> dragTasks = new List<Task>();

        private Timer _killSessionCheckTimer;

        public TruckPlaybackPage()
        {
            InitializeComponent();
            instance = this;
            todayGuard_timer.Interval = 1000;
            todayGuard_timer.Elapsed += new System.Timers.ElapsedEventHandler(todayGuard_timer_Elapsed);
            _searchTimer = new();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(200);
            _searchTimer.Tick += _searchTimer_Tick;
            TruckCameraSubscribers = new Dictionary<string, bool>();
            GClient.TruckPlaybackPage = this;
            _killSessionCheckTimer = new();
            _killSessionCheckTimer.Interval = App.KillSessionTimeStamp;
            _killSessionCheckTimer.Elapsed += KillSessionCheckTimerOnElapsed;
            _killSessionCheckTimer.Start();
            DataContext = this;
        }

        private async void KillSessionCheckTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                return;
            var playedBoxes = AllPlaybackBox.Where(x => x.TruckCameraModel != null && x.TruckCameraModel.Id != null);
            var listDvr = playedBoxes
                .Select(x => x.TruckCameraModel.Id).Distinct().ToList();
            if (listDvr.Any())
            {
                var checkResult =
                    await MainWindow.Instance.CameraService.MobileTruckLockingCheck(listDvr);
                if (checkResult is { Success: true, Data: not null })
                {
                    foreach (var playedBox in playedBoxes)
                    {
                        var dvrId = playedBox.TruckCameraModel.Id;
                        if (checkResult.Data.LockStatus.ContainsKey(dvrId) && checkResult.Data.LockStatus[dvrId] == 1)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                playedBox.TruckCameraModel.IsLock = true;
                                playedBox.TruckCameraModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                                playedBox.ClearLiveBox();
                            });
                        }
                    }
                }
            }
        }

        private void todayGuard_timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                var selectedDate = SelectedDateTime;
                if (IsToday(selectedDate))
                {
                    var now = DateTime.Now;
                    var actualWidth = playBackProgressBar.ActualWidth;
                    var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                    var offset = ((((now.Hour * 60) + now.Minute) * 60) + now.Second) / valuePerPixel;
                    TodayGuard.SetValue(Canvas.LeftProperty, offset);
                }

            }));
        }

        private bool IsToday(DateTime currentDate)
        {
            DateTime now = DateTime.Now;
            if (now.Year == currentDate.Year && now.Month == currentDate.Month && now.Day == currentDate.Day)
            {
                return true;
            }
            return false;
        }

        private void CurrentTimePicker_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (FormLoaded)
            {
                if (CurrentTimePicker.IsEnabled)
                {
                    var changedValue = CurrentTimePicker.Value.Value;
                    double timeOffset = (((int)changedValue.Hour) * 60 + (int)changedValue.Minute) * 60 + (int)changedValue.Second;
                    playBackProgressBar.Value = timeOffset;
                }
            }
        }

        public void HandleSelectPlaybackBox(int row_index, int column_index)
        {
            if(currentSelectedPlaybackBox != null && currentSelectedPlaybackBox.RowIndex == row_index && currentSelectedPlaybackBox.ColIndex == column_index)
            {
                // Đã select rồi thì ko cần làm lại
                return;
            }
            currentSelectBoxIndex = AllPlaybackBox.FindIndex(x => x.RowIndex == row_index && x.ColIndex == column_index);
            if (currentSelectBoxIndex != -1)
            {
                if (currentSelectedPlaybackBox != null)
                {
                    currentSelectedPlaybackBox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                }
                currentSelectedPlaybackBox = AllPlaybackBox[currentSelectBoxIndex];
                currentSelectedPlaybackBox.IsSelect = Helpers.HexToSolidColor("#c00");
                SelectedDateTime = currentSelectedPlaybackBox.searchDateTime;
                SelectedDateText.Text = SelectedDateTime.ToString("dd/MM/yyyy");
                HandleShowVideoTimeLine(currentSelectedPlaybackBox.videoTimeArray);
                if (currentSelectedPlaybackBox.IsPlaying == false)
                {
                    pause_button.Visibility = Visibility.Collapsed;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    // Enable chọn thời gian và nút tìm kiếm
                    TogglePopupButton.IsEnabled = true;
                    var beginTime = currentSelectedPlaybackBox.GetBeginOfTimeline();
                    double timeOffset = (((int)beginTime.Hour) * 60 + (int)beginTime.Minute) * 60 + (int)beginTime.Second;
                    playBackProgressBar.Value = timeOffset;
                }
                else
                {
                    if (currentSelectedPlaybackBox.IsPlaying)
                    {
                        pause_button.Visibility = Visibility.Visible;
                        play_button.Visibility = Visibility.Collapsed;
                    }
                    else if (currentSelectedPlaybackBox.IsStandBy)
                    {
                        play_button.Visibility = Visibility.Visible;
                        pause_button.Visibility = Visibility.Collapsed;
                        play_button.IsEnabled = true;
                        TogglePopupButton.IsEnabled = true;
                    }
                    else
                    {
                        play_button.Visibility = Visibility.Visible;
                        pause_button.Visibility = Visibility.Collapsed;
                        play_button.IsEnabled = false;
                        TogglePopupButton.IsEnabled = true;
                        stop_button.Visibility = Visibility.Visible;
                        stop_button.IsEnabled = false;
                    }
                }
            }
        }

        public async Task GetTimeLineSelectedBox(TruckPlaybackBox truckPlaybackBox)
        {
            var currentSearchDateTime = truckPlaybackBox.searchDateTime;
            var startOfDay = Helpers.StartOfDay(currentSearchDateTime);
            var endOfDay = Helpers.EndOfDay(currentSearchDateTime);
            var historyFileRes = await MainWindow.Instance.CameraService.GetTruckVideoHistoryFile(
                truckPlaybackBox.TruckCameraModel.LicensePlate,
                truckPlaybackBox.TruckCameraModel.SetupPosition,
                startOfDay.ToString("yyyy-MM-dd HH:mm:ss"), endOfDay.ToString("yyyy-MM-dd HH:mm:ss"));
            if (historyFileRes != null && historyFileRes.Success)
            {
                var listVideo = new List<VideoTime>();
                foreach (var videoTimeDto in historyFileRes.Data)
                {
                    listVideo.Add(new VideoTime()
                    {
                        StartTime = videoTimeDto.StartTime,
                        EndTime = videoTimeDto.EndTime,
                        Length = (videoTimeDto.EndTime - videoTimeDto.StartTime).TotalSeconds,
                    });
                }
                truckPlaybackBox.videoTimeArray = listVideo;
            }
        }

        public void HandleShowVideoTimeLine(List<VideoTime> videoTimes)
        {
            if (TrackCanvas != null)
            {
                todayGuard_timer.Stop();
                Dispatcher.Invoke(() => {
                    TrackCanvas.Children.Clear();
                    TrackCanvas.Children.Add(TodayGuard);
                });
                var actualWidth = playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                videoTimes.ForEach(v => {
                    var startOffset = ((((v.StartTime.Hour * 60) + v.StartTime.Minute) * 60) + v.StartTime.Second) / valuePerPixel;
                    var endOffset = ((((v.EndTime.Hour * 60) + v.EndTime.Minute) * 60) + v.EndTime.Second) / valuePerPixel;
                    Dispatcher.Invoke(() => {
                        Rectangle rec = new Rectangle()
                        {
                            Width = Math.Abs(endOffset - startOffset),
                            Height = 12,
                            Fill = Brushes.ForestGreen,
                        };
                        TrackCanvas.Children.Add(rec);
                        Canvas.SetLeft(rec, startOffset);
                    });

                });
                todayGuard_timer.Start();
            }
        }

        private void SearchTruckCameraButton_Click(object sender, RoutedEventArgs e)
        {
            DoSearch();
        }

        private void DoSearch()
        {
            var selectedStations = SelectStation.SelectedValues;
            var selectedPlates = SelectLicesePlate.SelectedValues;
            offset = 1;
            SearchTruckCameraButton.IsEnabled = false;
            HandleBrowseListTruckCamera(selectedStations, selectedPlates);
        }

        private void SearchAllButton_Click(object sender, RoutedEventArgs e)
        {
            offset = 1;
            SelectStation.ExecuteClearAll();
            SelectLicesePlate.ExecuteClearAll();
            HandleBrowseListTruckCamera(new List<DataSourceItemModel>(), new List<DataSourceItemModel>());
        }

        private void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            --offset;
            if (offset == 1)
            {
                PrevButton.IsEnabled = false;
            }
            else { PrevButton.IsEnabled = true; }
            var selectedStations = SelectStation.SelectedValues;
            var selectedPlates = SelectLicesePlate.SelectedValues;
            HandleBrowseListTruckCamera(selectedStations, selectedPlates);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            ++offset;
            var selectedStations = SelectStation.SelectedValues;
            var selectedPlates = SelectLicesePlate.SelectedValues;
            HandleBrowseListTruckCamera(selectedStations, selectedPlates);
        }

        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in ListTruckCameraTreeView.Items)
            {
                TreeViewItem treeViewItem = ListTruckCameraTreeView.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (treeViewItem != null)
                {
                    treeViewItem.IsExpanded = false;
                }
            }
        }

        private void ExpandButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in ListTruckCameraTreeView.Items)
            {
                TreeViewItem treeViewItem = ListTruckCameraTreeView.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (treeViewItem != null)
                {
                    treeViewItem.ExpandSubtree();
                }
            }
        }
        private void TreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            return;
            if (LiveStreamFetching)
            {
                MessageBox.Show("Đang lấy video livestream. Vui lòng chờ.");
                return;
            }
            e.Handled = true;
            var cc = (ContentControl)sender;
            if (cc != null)
            {
                var selectedStation = cc.DataContext as TruckCameraProvinceModel;
                if (selectedStation != null)
                {
                    openChannelByDoubleClick = true;
                    selectedStation.IsExpanded = true;

                    var allPlaybackBoxes = AllPlaybackBox;
                    if (currentSelectBoxIndex == -1)
                        currentSelectBoxIndex = 0;
                    var cameraIndex = 0;

                    // Xóa Cam hiện tại
                    selectedStation.ListCamera.ToList().ForEach((camera) =>
                    {
                        if (camera.IsLock) return;
                        var currentPlay = allPlaybackBoxes.FirstOrDefault(x => x.Sn == camera.Sn);
                        if (currentPlay != null)
                        {
                            currentPlay.HandleStop();
                            currentPlay.ClearLiveBox();
                            SelectedCameras.Remove(currentPlay.TruckCameraModel);
                        }
                    });
                    TruckPlaybackBox lastPlaybackBox = new();
                    for (int i = currentSelectBoxIndex; i < allPlaybackBoxes.Count; i++)
                    {
                        var playBackBox = allPlaybackBoxes[i];
                        lastPlaybackBox = playBackBox;
                        if (cameraIndex == selectedStation.ListCamera.Count)
                            break;
                        if (!string.IsNullOrEmpty(playBackBox.Sn))
                        {
                            playBackBox.TruckCameraModel.IsChecked = false;
                            SelectedCameras.Remove(playBackBox.TruckCameraModel);
                            playBackBox.ClearLiveBox();
                        }
                        var camera = selectedStation.ListCamera[cameraIndex];
                        if(camera.IsLock == false || MainWindow.Instance.IsSuperAdmin)
                        {
                            camera.IsChecked = true;
                            playBackBox.Sn = camera.Sn;
                            playBackBox.TruckCameraModel = camera;
                            SelectedCameras.Add(camera);
                            var standByText = $"{playBackBox.TruckCameraModel.StationName} ({playBackBox.TruckCameraModel.LicensePlate} - {playBackBox.TruckCameraModel.CameraName})";
                            playBackBox.IsStandBy = true;
                            playBackBox.IsPlaying = false;
                            playBackBox.SetShowAction(true, standByText);
                        }
                        else
                        {
                            camera.IsEnableCheckbox = false;
                        }
                        ++cameraIndex;
                    }
                    HandleSelectPlaybackBox(lastPlaybackBox.RowIndex, lastPlaybackBox.ColIndex);
                    openChannelByDoubleClick = false;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    pause_button.Visibility = Visibility.Collapsed;
                    var temList = new List<TruckCameraModel>();

                    SelectedCameras.ForEach(camera =>
                    {
                        var temp = new TruckCameraModel()
                        {
                            CameraName = camera.CameraName,
                           StationName = camera.StationName,
                           LicensePlate = camera.LicensePlate,
                           Sn = camera.Sn
                        };
                        temList.Add(temp);
                    });
                    downloadVideoModal.ListCam = temList;
                    downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
                }
            }
        }

        private void playBackProgressBar_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            Thread.Sleep(500);
            dragTasks.Add(Task.Factory.StartNew(() => { }));
            Task.Factory.ContinueWhenAll(dragTasks.ToArray(), (tasks) => {
                Dispatcher.Invoke(new Action(() => {
                    pause_button.Visibility = Visibility.Collapsed;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = false;
                    var seekTime = playBackProgressBar.Value;
                    TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
                    CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month, SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                    play_button_Click(sender, new RoutedEventArgs());
                }));
            });

        }



        private void _searchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            Search();
        }

        private void Search()
        {
            Task.Run(() =>
            {
                // Execute search
                Dispatcher.Invoke(() =>
                {
                    if (string.IsNullOrEmpty(_searchText))
                    {
                        UpdateUiListTruckCamera(OrginalListTruckCamera);
                        return;
                    }
                    var filtered = OrginalListTruckCamera.FindAll(x => x.CameraName.ToLower().Contains(_searchText.ToLower())).DeepClone();
                    UpdateUiListTruckCamera(filtered);

                });
            });
        }

        private async void HandleCameraCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (openChannelByDoubleClick) return;
            var checkbox = sender as CheckBox;
            if (checkbox != null)
            {
                var selectedCamera = checkbox.DataContext as TruckCameraModel;
                if (selectedCamera != null)
                {
                    if (selectedCamera.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                        MainWindow.Instance.IsBod == false)
                    {
                        selectedCamera.IsChecked = false;
                        return;
                    }
                    int num = SelectedCameras.FindIndex(x => x.Sn == selectedCamera.Sn);
                    if (num == -1)
                    {
                        SelectedCameras.Add(selectedCamera);
                    }
                    else
                    {
                        SelectedCameras[num] = selectedCamera;
                    }
                    TruckPlaybackBox freeLiveBox = AllPlaybackBox[this.currentSelectBoxIndex];
                    if ((freeLiveBox.TruckCameraModel != null) && !string.IsNullOrEmpty(freeLiveBox.Sn))
                    {
                        freeLiveBox.ClearLiveBox();
                    }
                    var seekTime = playBackProgressBar.Value;
                    freeLiveBox.Sn = selectedCamera.Sn;
                    freeLiveBox.TruckCameraModel = selectedCamera;
                    MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
                    {
                        Action = LogActionType.Playback,
                        Info = new LogActionInfo()
                        {
                            ChannelIds = new List<string>() { $"{selectedCamera.StationId}_{selectedCamera.LicensePlate}_{selectedCamera.SetupPosition}", },
                            Platform = "app_desktop",
                            Version = MainWindow.AppVersion
                        },
                    });

                    if (selectedCamera.Supplier == "STREAMAX")
                    {
                        await freeLiveBox.QueryRecordEx();
                    }

                    
                    //freeLiveBox.ExecutePlay(freeLiveBox.Sn);
                    int num2 = AllPlaybackBox.FindIndex(x => (x.RowIndex == freeLiveBox.RowIndex) && (x.ColIndex == freeLiveBox.ColIndex));
                    num2 = (num2 >= (AllPlaybackBox.Count - 2)) ? (AllPlaybackBox.Count - 1) : (num2 + 1);
                    TruckPlaybackBox live = AllPlaybackBox[num2];
                    this.HandleSelectPlaybackBox(live.RowIndex, live.ColIndex);
                    if (currentSelectedPlaybackBox.RowIndex == live.RowIndex &&
                        currentSelectedPlaybackBox.ColIndex == live.ColIndex)
                    {
                        HandleShowVideoTimeLine(currentSelectedPlaybackBox.videoTimeArray);
                    }
                }
            }

        }

        private void HandleCameraCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var selectedTruckCamera = (sender as CheckBox)?.DataContext as TruckCameraModel;
            if (selectedTruckCamera != null)
            {

                //selectedChannel.LiveStatus = LiveStatus.STAND_BY;
                var removeIndex = SelectedCameras.FindIndex(x => x.Sn == selectedTruckCamera.Sn);
                if (removeIndex > -1)
                {
                    SelectedCameras.RemoveAt(removeIndex);
                    var liveboxesNeedRemove = AllPlaybackBox.FindAll(x => x.Sn == selectedTruckCamera.Sn);
                    liveboxesNeedRemove.ForEach(releaseLiveBox =>
                    {
                        if (releaseLiveBox != null)
                        {
                            releaseLiveBox.ClearLiveBox();
                            releaseLiveBox.Sn = "";
                            releaseLiveBox.TruckCameraModel = null;
                            if(this.currentSelectedPlaybackBox == releaseLiveBox)
                            {
                                this.HandleShowVideoTimeLine(releaseLiveBox.videoTimeArray);
                            }
                        }
                    });
                }

            }
        }


        private void GoFullScreenButton_Click(object sender, RoutedEventArgs e)
        {
            if (is_fullscreen) return;
            is_fullscreen = true;
            LiveScreen_Search.Visibility = Visibility.Hidden;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(0);
            Helpers.SetTimeOut(new Action(() => {
                GoFullScreenButton.Dispatcher.Invoke(new Action(() => {
                    MainWindow.Instance.WindowState = WindowState.Maximized;
                    MainWindow.Instance.WindowStyle = WindowStyle.None;
                    MainWindow.Instance.ExitFullScreenButton.Visibility = Visibility.Visible;
                }));
            }), 600);
        }

        public void ExitFullScreen()
        {
            if (!is_fullscreen) return;
            is_fullscreen = false;
            MainWindow.Instance.WindowState = WindowState.Normal;
            MainWindow.Instance.WindowStyle = WindowStyle.SingleBorderWindow;
            GoFullScreenButton.Visibility = Visibility.Visible;
            MainWindow.Instance.ExitFullScreenButton.Visibility = Visibility.Collapsed;
            LiveScreen_Search.Visibility = Visibility.Visible;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(400);
        }

        private void LayoutSetting_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            if (FormLoaded)
            {
                var selectedLayout = (ComboBoxItem)LayoutPlaybackSetting.SelectedItem;
                if (selectedLayout != null)
                {
                    if (selectedLayout.Content.ToString() == layout_setting) return;
                    layout_setting = selectedLayout.Content.ToString();
                    if (layout_setting == "2x2")
                    {
                        numberOfLiveBox = 4;
                    }
                    else if (layout_setting == "1x1")
                    {

                        numberOfLiveBox = 1;
                    }
                    ListActivePlaybackBox = AllPlaybackBox.FindAll(x => !string.IsNullOrEmpty(x.Sn));
                    PlaybackContentPanel.Children.Clear();
                    PlaybackContentPanel.RowDefinitions.Clear();
                    PlaybackContentPanel.ColumnDefinitions.Clear();
                    ScreenPanel.Children.Remove(PlaybackContentPanel);
                    var currentNumberLiveBox = PlaybackBoxes.Count();
                    if (numberOfLiveBox > currentNumberLiveBox)
                    {
                        // Cần thêm box
                        for (int index = 0; index < numberOfLiveBox - currentNumberLiveBox; index++)
                        {
                            var tempLiveBox = new LiveBoxInfo
                            {
                                Id = $"live_box_{index + currentNumberLiveBox + 1}",
                            };
                            PlaybackBoxes.Add(tempLiveBox);
                        }
                    }
                    else
                    {
                        var count = ListActivePlaybackBox.Count();
                        var takeNumber = count;
                        if (count > numberOfLiveBox)
                        {
                            takeNumber = numberOfLiveBox;
                            for (int i = takeNumber; i < count; i++)
                            {
                                ListActivePlaybackBox[i].ClearLiveBox();
                            }
                        }
                        ListActivePlaybackBox = ListActivePlaybackBox.Take(takeNumber).ToList();
                        if (ListActivePlaybackBox.Count == numberOfLiveBox)
                        {
                            PlaybackBoxes = PlaybackBoxes.FindAll(x => ListActivePlaybackBox.FindIndex(y => y.Sn == x.Sn) > -1);
                        }
                        else if (ListActivePlaybackBox.Count() < numberOfLiveBox)
                        {
                            PlaybackBoxes = PlaybackBoxes.FindAll(x => ListActivePlaybackBox.FindIndex(y => y.Sn == x.Sn) > -1);
                            // Cần thêm box
                            currentNumberLiveBox = PlaybackBoxes.Count;
                            for (int index = 0; index < numberOfLiveBox - currentNumberLiveBox; index++)
                            {
                                var tempLiveBox = new LiveBoxInfo
                                {
                                    Id = $"live_box_{index + currentNumberLiveBox + 1}",
                                };
                                PlaybackBoxes.Add(tempLiveBox);
                            }
                        }
                    }
                    currentSelectBoxIndex = 0;
                    AddPlaybackBoxesToLayout();
                    HandleSelectPlaybackBox(0, 0);
                }
            }

        }

        public void Initialize_PlaybackBox()
        {
            var prevLiveBoxes = AllPlaybackBox;
            if (prevLiveBoxes != null && prevLiveBoxes.Count() > 0)
            {
                prevLiveBoxes.ToList().ForEach(box =>
                {
                    box.Sn = "";
                    box.ClearLiveBox();
                });
            }
            if (PlaybackBoxes.Count == 0)
            {
                for (int index = 0; index < numberOfLiveBox; index++)
                {

                    var tempLiveBox = new LiveBoxInfo
                    {
                        Id = $"live_box_{index + 1}",
                        Status = LiveBoxStatus.FREE,
                    };
                    PlaybackBoxes.Add(tempLiveBox);
                }
            }
            AddPlaybackBoxesToLayout();

        }
        private void AddPlaybackBoxesToLayout()
        {
            PlaybackContentPanel.Children.Clear();
            AllPlaybackBox.Clear();
            var index = 0;
            var row_index = 0;
            var column_index = 0;
            int numberOfColumn = 0;
            if (numberOfLiveBox == 4)
            {
                numberOfColumn = 2;
            }
            else if (numberOfLiveBox == 1)
            {
                numberOfColumn = 1;
            }
            for (int i = 0; i < numberOfColumn; i++)
            {
                var gridRow = new System.Windows.Controls.RowDefinition();
                var columnRow = new System.Windows.Controls.ColumnDefinition();
                PlaybackContentPanel.RowDefinitions.Add(gridRow);
                PlaybackContentPanel.ColumnDefinitions.Add(columnRow);
            }
            AllPlaybackBox.Clear();

            PlaybackBoxes.ForEach(box => {
                TruckPlaybackBox live = new TruckPlaybackBox();
                live.Sn = box.Sn;
                live.Info = box;
                live.ColIndex = column_index;
                live.RowIndex = row_index;
                if (!string.IsNullOrEmpty(box.Sn))
                {
                    TruckPlaybackBox activeLiveBox = this.ListActivePlaybackBox.FirstOrDefault<TruckPlaybackBox>(x => x.Sn == box.Sn);
                    if (live != null)
                    {
                        live = activeLiveBox;
                    }
                }
                live.RowIndex = row_index;
                live.ColIndex = column_index;
                live.BoxIndex = this.PlaybackContentPanel.Children.Add(live);
                Grid.SetRow(live, row_index);
                Grid.SetColumn(live, column_index);
                this.AllPlaybackBox.Add(live);
                int num = index + 1;
                index = num;
                num = column_index + 1;
                column_index = num;
                if ((index % numberOfColumn) == 0)
                {
                    column_index = 0;
                    num = row_index + 1;
                    row_index = num;
                }
            });
        }

        private void SelectChannel_Button_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            var buttonEl = sender as Button;
            if (buttonEl != null)
            {
                var dataSource = buttonEl.DataContext as ChannelModel;
                if (dataSource != null)
                {
                    if (dataSource.ChannelTypes.Contains(ChannelType.OVERVIEW) && dataSource.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                    {
                        // TH: Đã có đủ trạng thái
                        dataSource.DvrContextMenuDataSource = new ObservableCollection<DvrContextMenuModel> {
                            new DvrContextMenuModel { Action = MenuItemAction.REMOVE_OVERVIEW, Name = "Xóa khỏi camera hành chính", Channel = dataSource },
                            new DvrContextMenuModel { Action = MenuItemAction.REMOVE_ACCOUNTING, Name = "Xóa khỏi camera kế toán", Channel = dataSource }
                        };
                    }
                    else if (dataSource.ChannelTypes.Contains(ChannelType.OVERVIEW) && !dataSource.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                    {
                        // TH: Chỉ có cam hành chính
                        dataSource.DvrContextMenuDataSource = new ObservableCollection<DvrContextMenuModel> {
                            new DvrContextMenuModel { Action = MenuItemAction.REMOVE_OVERVIEW, Name = "Xóa khỏi camera hành chính", Channel = dataSource },
                            new DvrContextMenuModel { Action = MenuItemAction.ADD_ACCOUNTING, Name = "Thêm vào camera kế toán", Channel = dataSource }
                        };
                    }
                    else if (!dataSource.ChannelTypes.Contains(ChannelType.OVERVIEW) && dataSource.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                    {
                        // TH: Chỉ có cam hành chính
                        dataSource.DvrContextMenuDataSource = new ObservableCollection<DvrContextMenuModel> {
                            new DvrContextMenuModel { Action = MenuItemAction.ADD_OVERVIEW, Name = "Thêm vào camera hành chính", Channel = dataSource },
                            new DvrContextMenuModel { Action = MenuItemAction.REMOVE_ACCOUNTING, Name = "Xóa khỏi camera kế toán", Channel = dataSource }
                        };
                    }
                    else if (!dataSource.ChannelTypes.Contains(ChannelType.OVERVIEW) && !dataSource.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                    {
                        // TH: Chỉ có cam hành chính
                        dataSource.DvrContextMenuDataSource = new ObservableCollection<DvrContextMenuModel> {
                            new DvrContextMenuModel { Action = MenuItemAction.ADD_OVERVIEW, Name = "Thêm vào camera hành chính", Channel = dataSource },
                            new DvrContextMenuModel { Action = MenuItemAction.ADD_ACCOUNTING, Name = "Thêm vào camera kế toán", Channel = dataSource }
                        };
                    }
                    dataSource.DvrContextMenuDataSource.Insert(0, new DvrContextMenuModel { Action = MenuItemAction.CHANGE_TITLE, Name = "Đổi tên cam", Channel = dataSource });
                    ContextMenu cm = buttonEl.ContextMenu;
                    cm.PlacementTarget = buttonEl;
                    cm.IsOpen = true;
                }
            }
            return;
        }

        private void play_button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCameras.Count == 0)
            {
                CurrentTimePicker.IsEnabled = true;
                MessageBox.Show("Vui lòng chọn ít nhất 1 camera.");
                return;
            }
            var seekTime = playBackProgressBar.Value;
            var allPlaybackBoxes = AllPlaybackBox;
            var listPlaybackCanPlay = new List<TruckPlaybackBox>();

            var selectedDate = (DateTime)SelectedDateTime;
            selectedDate = currentSelectedPlaybackBox.searchDateTime;
            if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.Sn))
            {
                listPlaybackCanPlay.Add(currentSelectedPlaybackBox);
            }
            if (listPlaybackCanPlay.Count == 0)
            {
                return;
            }

            listPlaybackCanPlay.ForEach((playbackBox) =>
            {
                playbackBox.searchDateTime = selectedDate;
                Task.Factory.StartNew(() =>
                {
                    playbackBox.RunPlay(seekTime);
                    //playbackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                    if (currentSelectedPlaybackBox != null)
                    {
                        HandleShowVideoTimeLine(currentSelectedPlaybackBox.videoTimeArray);
                    }
                    playbackBox.HandlePlay();
                    Dispatcher.Invoke(new Action(() =>
                    {
                        // Ẩn nút play, hiện nút pause
                        play_button.Visibility = Visibility.Collapsed;
                        pause_button.Visibility = Visibility.Visible;
                        pause_button.IsEnabled = true;
                        stop_button.IsEnabled = true;
                        playBackProgressBar.IsEnabled = true;
                        CurrentTimePicker.IsEnabled = false;
                    }));
                    isPause = false;
                });
            });

        }

        private void play_button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            return;
        }


        public void CloseAllLiveStreamVideo(LiveBox liveBox)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Xác nhận tắt tất cả các Video LiveStream đang xem ?", "", MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                var delay = 0;
                if (liveBox.IsFull)
                {
                    liveBox.HandleDoubleClickScreen();
                    delay = 200;
                }
                currentSelectBoxIndex = 0;
                Task.Delay(delay).ContinueWith(t =>
                {
                    ResetAllSelectedTruckCamera();
                });
                HandleSelectPlaybackBox(0, 0);

            }
        }
        private void ResetAllSelectedTruckCamera()
        {
            this.AllPlaybackBox.ForEach(liveBox => {
                if (string.IsNullOrEmpty(liveBox.Sn) == false && liveBox.TruckCameraModel != null)
                {
                    //liveBox.TruckCameraModel.LiveStatus = Constants.LiveStatus.STAND_BY;
                    liveBox.TruckCameraModel.IsChecked = false;
                }
            });
        }



        #region Update Ui TreeView
        private void UpdateUiListTruckCamera(List<TruckCameraModel> truckCameraModels)
        {
            if (truckCameraModels.Count == 0)
            {
                NoData.Visibility = Visibility.Visible;
            }
            else
            {
                NoData.Visibility = Visibility.Collapsed;
            }

            try
            {
                var truckCameraGroupByStationId = truckCameraModels.GroupBy(x => x.StationId);
                var treeData = new ObservableCollection<TruckCameraProvinceModel>();
                foreach (var item in truckCameraGroupByStationId)
                {
                    var cams = item.ToList();
                    treeData.Add(new TruckCameraProvinceModel
                    {
                        StationId = item.Key,
                        StationName = cams.First().StationName,
                        ListCamera = new ObservableCollection<TruckCameraModel>(cams),
                        NoCam = cams.Count,
                        NoLicensePlate = cams.GroupBy(x => x.LicensePlate).Count()
                    });
                }
                ListTruckCameraTreeView.ItemsSource = treeData;
            }
            catch (Exception e)
            {

                Console.WriteLine("Lỗi [UpdateUiListTruckCamera]:" + e.Message);
            }


        }
        #endregion

        #region Call Api
        public async void HandleBrowseListTruckCamera(List<DataSourceItemModel> stationModels, List<DataSourceItemModel> plateModels)
        {
            var stationQueryString = "";
            if (stationModels.Count > 0)
            {
                stationQueryString = "?station_search=%7B%22region_id%22:[],%22province_id%22:[],%22station_id%22:[";
                var index = 0;
                stationModels.ForEach(station =>
                {
                    if (index < stationModels.Count - 1)
                    {
                        stationQueryString += $"{station.Value},";

                    }
                    else
                    {
                        stationQueryString += $"{station.Value}]%7D";
                    }
                    ++index;
                });
            }

    
            var plateQueryString = "";
            if (plateModels.Count > 0)
            {
                plateQueryString = string.Join(",", plateModels.Select(x => x.Value));
            }
  
            LoadingDvr.Visibility = Visibility.Visible;
            NoData.Visibility = Visibility.Collapsed;
            try
            {

                var result = await  MainWindow.Instance.CameraService.GetTruckCameras(limit, offset, stationQueryString, plateQueryString);
                if (result is {Data: {}})
                {
                    TotalCountLabel.Content = $"{result.Data.Count} / {result.Meta?.Count}";
                    if (result.Data.Count < limit)
                    {
                        NextButton.IsEnabled = false;
                    }
                    else
                    {
                        NextButton.IsEnabled = true;
                    }
                    if (offset > 1)
                    {
                        PrevButton.IsEnabled = true;
                    }
                    else
                    {
                        PrevButton.IsEnabled = false;
                    }
                    OffsetLabel.Content = offset.ToString();
                    StringBuilder sb = new StringBuilder();
                    var data = MainWindow.Instance.FromTruckCameras(result.Data);
                    OrginalListTruckCamera = data.Select(truckCamera => {
                        truckCamera.LatestOnlineStr = string.IsNullOrEmpty(truckCamera.LatestOnline) ? "" : Helpers.GetLastOnlineStr(Convert.ToDateTime(truckCamera.LatestOnline));
                        truckCamera.CameraStatusColor = Helpers.HexToSolidColor(truckCamera.Status == 0 ? "#b5b5c3" : "#01904a");
                        truckCamera.CameraStatusKind = truckCamera.Status == 0 ? "Videocamoff" : "Videocam";
                        var viTri = truckCamera.SetupPosition == 1 ? "Cabin" : "Thùng";
                        var isAutoRegister = truckCamera.IsAutoRegister ? "YES" : "NO";
                        var trangThai = truckCamera.Status == 0 ? "Offline" : "Online";
                        var trangThaiLive = Helpers.GetTruckCameraStatus(truckCamera.LiveStatus);
                        var isCurrentSelected = SelectedCameras.Any(s => s.Sn == truckCamera.Sn);

                        // set up property of truck
                        truckCamera.CameraStatusName = trangThai;
                        if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        {
                            truckCamera.IsEnableCheckbox = true;
                            truckCamera.IsChecked = isCurrentSelected;
                        }
                        else
                        {
                            truckCamera.IsChecked = truckCamera.lock_flg == 1 ? false : isCurrentSelected;
                            truckCamera.IsEnableCheckbox = truckCamera.lock_flg == 0 ? true : false;
                            truckCamera.ChannelNameForeGround = truckCamera.lock_flg == 1 ? Helpers.HexToSolidColor("#a9a9a9") : Helpers.HexToSolidColor("#000000");
                        }
                        truckCamera.IsLockKind = truckCamera.lock_flg == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                        truckCamera.IsLock = truckCamera.lock_flg == 1;

                        sb.Clear();
                        sb.Append($"Tên cam: {truckCamera.CameraName}\n");
                        sb.Append($"Kho: {truckCamera.StationName}\n");
                        sb.Append($"Biển số xe: {truckCamera.LicensePlate}\n");
                        sb.Append($"Vị trí: {viTri}\n");
                        sb.Append($"Trạng thái: {trangThai}\n");
                        sb.Append($"Trạng thái livestream: {trangThaiLive}\n");
                        sb.Append($"SN: {truckCamera.Sn}\n");
                        sb.Append($"AutoRegister: {isAutoRegister}");
                        truckCamera.CameraTooltip = sb.ToString();
                        //var isCurrentSelected = SelectedCameras.Any(s => s.Sn == truckCamera.Sn);
                        //truckCamera.IsChecked = isCurrentSelected;
                        //truckCamera.IsEnableCheckbox = truckCamera.IsAutoRegister == true && truckCamera.Status == 1;
                        return truckCamera;
                    }).ToList();
                    UpdateUiListTruckCamera(data);
                }

            }
            catch (Exception e)
            {
            }
            finally
            {
                LoadingDvr.Visibility = Visibility.Collapsed;
                SearchTruckCameraButton.IsEnabled = true;
            }

        }

        #endregion

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var defaultDate = DateTime.Now;
            SelectedDateTime = new DateTime(defaultDate.Year, defaultDate.Month, defaultDate.Day, 0, 0, 0);
            TodayGuard = playBackProgressBar.Template.FindName("TodayGuard", playBackProgressBar) as Line;
            TrackCanvas = playBackProgressBar.Template.FindName("TrackCanvas", playBackProgressBar) as Canvas;
            TodayGuard.Visibility = Visibility.Visible;
            todayGuard_timer.Start();
            Initialize_PlaybackBox();
            HandleSelectPlaybackBox(0, 0);
            FormLoaded = true;

            playBackProgressBar.Value = 0;
            SearchAllButton.IsEnabled = true;
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = false;
            pause_button.Visibility = Visibility.Collapsed;
            HandleRenderPlaybackTick();
            var now = DateTime.Now;
            CurrentTimePicker.Value = new DateTime((int)now.Year, (int)now.Month, (int)now.Day, 0, 0, 0);
            SelectedDateText.Text = now.ToString("dd/MM/yyyy");

            SelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(MainWindow.ListTruckStation.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false }));
            SelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            SelectStation.SelectContentPlaceHolderTip = "kho";
            

            SelectLicesePlate.SelectContentPlaceHolder = "Chưa chọn biển số";
            SelectLicesePlate.SelectContentPlaceHolderTip = "biển số";
            SelectLicesePlate.ItemsSource = new ObservableCollection<DataSourceItemModel>(MainWindow.ListLicensePlate.Select(x => new DataSourceItemModel { Label = x, Value = x, IsSelected = false }));
            
            HandleBrowseListTruckCamera(new List<DataSourceItemModel>(), new List<DataSourceItemModel>());
            GClient.InitialWebSocketClient();
        }

        public void Client_OnClose(object sender, WebSocketSharp.CloseEventArgs e)
        {
            this.Dispatcher.BeginInvoke((Action)(() =>
            {
                this.ConnectTruckLiveStreamIcon.Kind = MahApps.Metro.IconPacks.PackIconMaterialDesignKind.SignalWifiOff;
                this.ConnectTruckLiveStreamIcon.Foreground = Helpers.HexToSolidColor("#ff0000");

                this.ConnectTruckLiveStreamTxt.Content = "Mất kết nối";
                this.ConnectTruckLiveStreamTxt.Foreground = Helpers.HexToSolidColor("#ff0000");
            }));
        }

        public void Client_OnOpen(object sender, EventArgs e)
        {
            this.Dispatcher.BeginInvoke((Action)(() =>
            {
                this.ConnectTruckLiveStreamIcon.Kind = MahApps.Metro.IconPacks.PackIconMaterialDesignKind.Wifi;
                this.ConnectTruckLiveStreamIcon.Foreground = Helpers.HexToSolidColor("#01904a");

                this.ConnectTruckLiveStreamTxt.Content = "Kết nối ổn định";
                this.ConnectTruckLiveStreamTxt.Foreground = Helpers.HexToSolidColor("#01904a");
            }));
        }

        public void HandleRenderPlaybackTick()
        {
            var hour = "";
            var playbackTickTime = (Grid)playBackProgressBar.Template.FindName("PlaybackTickTime", playBackProgressBar);
            var playbackTick = (Grid)playBackProgressBar.Template.FindName("PlaybackTick", playBackProgressBar);
            var converter = new System.Windows.Media.BrushConverter();
            for (int i = 0; i < 48; i++)
            {
                var showTime = true;
                var offset = i % 4;
                if (offset != 0)
                {
                    showTime = false;
                }
                var hourInt = i / 2;
                if (showTime)
                {
                    if (hourInt < 9)
                    {
                        hour = $"0{hourInt}";

                    }
                    else
                    {
                        hour = hourInt.ToString();
                    }
                }

                var columnDef = new System.Windows.Controls.ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) };
                var columnTimeDef = new System.Windows.Controls.ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) };
                playbackTick.ColumnDefinitions.Add(columnDef);
                if (showTime)
                {
                    var T = new TranslateTransform(-12, 2);
                    playbackTickTime.ColumnDefinitions.Add(columnTimeDef);
                    var textBlockTime = new TextBlock
                    {
                        Text = showTime ? $"{hour}:00" : "",
                        FontSize = 11,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Bottom,
                        Foreground = (Brush)converter.ConvertFromString("#fff"),
                        RenderTransform = T
                    };
                    Grid.SetColumn(textBlockTime, i / 4);
                    playbackTickTime.Children.Add(textBlockTime);
                }

                var textBlockNoTime = new TextBlock
                {
                    Text = "|",
                    FontSize = ((i % 2 == 1) || showTime) ? 8 : 12,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    Foreground = (Brush)converter.ConvertFromString("#fff"),
                    FontWeight = FontWeights.Light
                };
                Grid.SetColumn(textBlockNoTime, i);
                playbackTick.Children.Add(textBlockNoTime);
            }

        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            this.GClient.Disconnect();
            ResetAllSelectedTruckCamera();
            PlaybackBoxes.Clear();
            PlaybackContentPanel.Children.Clear();
            PlaybackContentPanel.RowDefinitions.Clear();
            PlaybackContentPanel.ColumnDefinitions.Clear();
            var playbackTickTime = (Grid)playBackProgressBar.Template.FindName("PlaybackTickTime", playBackProgressBar);
            var playbackTick = (Grid)playBackProgressBar.Template.FindName("PlaybackTick", playBackProgressBar);
            playbackTickTime.Children.Clear();
            playbackTickTime.ColumnDefinitions.Clear();
            playbackTick.Children.Clear();
            playbackTick.ColumnDefinitions.Clear();
            todayGuard_timer.Stop();
            todayGuard_timer.Close();
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.isSignOutFlag = true;
            ResetAllSelectedTruckCamera();
            MainWindow.Instance.Close();
            LoginWindow.Instance.logining = false;
            LoginWindow.Instance.AccountTextBox.Focus();
            if (!LoginWindow.Instance.SaveLoginInfoCheckbox.IsChecked.Value)
            {
                LoginWindow.Instance.PasswordTextBox.Password = "";
            }
            LoginWindow.Instance.Show();
        }

        public void HandleUpdateSubscriber(string key, bool isSub)
        {
            if (this.TruckCameraSubscribers.ContainsKey(key))
            {
                this.TruckCameraSubscribers[key] = isSub;
            }
            else
            {
                this.TruckCameraSubscribers.Add(key, isSub);
            }
        }

        #region Date Picker
        public string MyDatePickerMode = "dayMode";
        public DateTime SelectedDateTime = DateTime.Now;
        public DateTime CalendarViewDateTime = DateTime.Now;
        public Dictionary<DayOfWeek, int> DayOfWeekOffsetDict = new Dictionary<DayOfWeek, int>()
        {
            {DayOfWeek.Monday, 1},
            {DayOfWeek.Tuesday, 2},
            {DayOfWeek.Wednesday, 3},
            {DayOfWeek.Thursday, 4},
            {DayOfWeek.Friday, 5},
            {DayOfWeek.Saturday, 6},
            {DayOfWeek.Sunday, 0},
        };

        private void myDateTimePickerPopup_Opened(object sender, EventArgs e)
        {
            if (MyDatePickerMode == "dayMode")
            {
                RenderDayModeCalendar(SelectedDateTime);
            }
        }


        private void RenderDayModeCalendar(DateTime viewDate)
        {
            DayModeContent_Grid.Children.Clear();
            CalendarTitleButtonText.Text = $"Tháng {viewDate.Month} {viewDate.Year}";
            var startOfMonth = new DateTime(viewDate.Year, viewDate.Month, 1);
            var dayOfWeekOffset = DayOfWeekOffsetDict[startOfMonth.DayOfWeek];
            var row_index = 0;
            var column_index = 0;
            var index = 0;
            var from = startOfMonth;
            var to = Helpers.GetLastDayOfMonth(from);
            for (int i = 0; i < 42; i++)
            {
                var dateItem = startOfMonth.AddDays(i - dayOfWeekOffset);
                var buttom_item = new Button();
                buttom_item.FontSize = 11;
                buttom_item.Style = (Style)Application.Current.FindResource("FlatButton");
                buttom_item.FontWeight = FontWeights.Regular;
                buttom_item.Tag = dateItem;
                buttom_item.Padding = new Thickness(0);
                buttom_item.Click += CalendarItem_Selected;

                var text_item = new TextBlock();
                text_item.Text = dateItem.Day.ToString();
                Canvas.SetLeft(text_item, 7);
                Canvas.SetBottom(text_item, 5);

                var status_item = new Ellipse();
                status_item.Fill = Helpers.HexToSolidColor("#069255");
                status_item.Width = 5;
                status_item.Height = 5;
                status_item.Visibility = Visibility.Collapsed;
                Canvas.SetRight(status_item, 2);
                Canvas.SetTop(status_item, 2);

                var canvasItem = new Canvas();
                canvasItem.Height = 25;
                canvasItem.Width = 25;
                canvasItem.HorizontalAlignment = HorizontalAlignment.Center;
                canvasItem.VerticalAlignment = VerticalAlignment.Center;

                canvasItem.Children.Add(text_item);
                canvasItem.Children.Add(status_item);
                buttom_item.Content = canvasItem;

                DayModeContent_Grid.Children.Add(buttom_item);

                Grid.SetColumn(buttom_item, column_index);
                Grid.SetRow(buttom_item, row_index);
                if (dateItem.ToShortDateString() == SelectedDateTime.ToShortDateString())
                {
                    buttom_item.Foreground = Helpers.HexToSolidColor("#069255");
                    buttom_item.FontWeight = FontWeights.Bold;
                    buttom_item.FontSize = 12;
                }
                if (dateItem.Month != viewDate.Month)
                {
                    buttom_item.Opacity = 0.5;
                    status_item.Visibility = Visibility.Collapsed;
                }
                if (dateItem.ToShortDateString() == DateTime.Now.ToShortDateString())
                {
                    buttom_item.Background = Helpers.HexToSolidColor("#069255");
                    buttom_item.Foreground = Helpers.HexToSolidColor("#fff");
                }

                ++index;
                ++column_index;
                if (index % 7 == 0)
                {
                    column_index = 0;
                    ++row_index;
                }
            }

            if (currentSelectedPlaybackBox != null && currentSelectedPlaybackBox.TruckCameraModel != null && currentSelectedPlaybackBox.TruckCameraModel.Supplier == "STREAMAX")
            {
                HandleBrowseVideoStorageDvr(currentSelectedPlaybackBox.TruckCameraModel.LicensePlate,
                    currentSelectedPlaybackBox.TruckCameraModel.SetupPosition, startOfMonth);
            }
        }

        public async void HandleBrowseVideoStorageDvr(string licensePlate, int setupPosition, DateTime startTime)
        {
            try
            {
                var response = await MainWindow.Instance.CameraService.GetTruckVideoStorage(licensePlate, setupPosition, startTime.ToString("yyyy-MM-dd"));
                if (response != null && response.Data != null)
                {
                    var data = response.Data;
                    var listDayItem = DayModeContent_Grid.Children.Cast<Button>().ToList();
                    foreach (var item in data)
                    {
                        var itemName = item.Value<string>("date");
                        var itemValue = item.Value<string>("fileType");
                        var findedButtonItem = listDayItem.Find(x =>
                        {
                            if (x.Tag is DateTime dateItem)
                            {
                                if (dateItem.ToString("yyyy-MM-dd") == itemName)
                                {
                                    return true;
                                }
                            }
                            return false;
                        });
                        if (findedButtonItem != null)
                        {
                            var status_item = (findedButtonItem.Content as Canvas).Children[1];
                            if (status_item != null)
                            {
                                var isHasVideo = itemValue != null && itemValue.ToString() == "1" ? true : false;
                                status_item.Visibility = isHasVideo ? Visibility.Visible : Visibility.Collapsed;
                            }
                        }
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
            }

        }

        private void playBackProgressBar_DragStarted(object sender, DragStartedEventArgs e)
        {
            dragTasks.Clear();
            CurrentTimePicker.IsEnabled = false;
            if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.Sn))
            {
                // Chỉ play ô đang được chọn
                var tsk = Task.Factory.StartNew(() =>
                {
                    currentSelectedPlaybackBox.HandleStop();
                });
                dragTasks.Add(tsk);
            }
        }
        private void playBackProgressBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            var selectedDate = SelectedDateTime;
            var isToday = IsToday(selectedDate);
            if (isToday)
            {
                var now = DateTime.Now;
                var timeOffset = ((((now.Hour * 60) + now.Minute) * 60) + now.Second);
                if (e.NewValue >= timeOffset)
                {
                    playBackProgressBar.Value = timeOffset - 1;
                }
            }

            if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.Sn) && currentSelectedPlaybackBox.m_IsPause)
            {
                currentSelectedPlaybackBox.HandleStop();
            }
        }

        private void pause_button_Click(object sender, RoutedEventArgs e)
        {
            // Ẩn nút pause, hiện nút play
            CurrentTimePicker.IsEnabled = true;
            pause_button.Visibility = Visibility.Collapsed;
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = true;
            // Enable chọn thời gian và nút tìm kiếm
            TogglePopupButton.IsEnabled = true;
            //SearchPlaybackVideo.IsEnabled = true;
            if (currentSelectedPlaybackBox != null)
            {
                currentSelectedPlaybackBox.HandlePause();
            }

        }

        private void DownloadVideoPlayback_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedCameras.Count == 0)
            {
                MessageBox.Show("Vui lòng xem ít nhất 1 Camrea.");
                return;
            }
            var temList = new List<TruckCameraModel>();

            SelectedCameras.ForEach(camera =>
            {
                var temp = new TruckCameraModel()
                {
                    CameraName = camera.CameraName,
                    StationName = camera.StationName,
                    LicensePlate = camera.LicensePlate,
                    StationId = camera.StationId,
                    SetupPosition = camera.SetupPosition,
                    Sn = camera.Sn
                };
                temList.Add(temp);
            });
            var selectedCam = downloadVideoModal.SelectedCam;
            var currentStartTime = playBackProgressBar.Value;
            if (currentStartTime > 0)
            {
                downloadVideoModal.StartTime = Helpers.StartOfDay(SelectedDateTime).AddSeconds(currentStartTime);
            }
            downloadVideoModal.EndTime = Helpers.StartOfDay(SelectedDateTime).AddSeconds(currentStartTime + 3);

            downloadVideoModal.ListCam = temList;
            downloadVideoModal.SelectedDate = (DateTime)SelectedDateTime;
            downloadVideoModal.SelectedDateText = SelectedDateTime.ToString("dd-MM-yyyy");
            downloadVideoModal.Show();
            downloadVideoModal.Focus();
            Thread.Sleep(100);
            downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
        }

        private void DecreaseRepeatButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var trackBackground = (Border)playBackProgressBar.Template.FindName("TrackBackground", playBackProgressBar);
            if (trackBackground != null)
            {
                var point = e.GetPosition(trackBackground);
                var xOffset = point.X;
                var parentWidth = trackBackground.ActualWidth; // tương đương 86400 giây
                var offset = xOffset * (86400 / parentWidth);
                TimeSpan seekTimeSpan = TimeSpan.FromSeconds(offset);
                pause_button_Click(sender, new RoutedEventArgs());

                playBackProgressBar.Value = offset;
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month, SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                pause_button.Visibility = Visibility.Collapsed;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = false;
                Task.Delay(300).ContinueWith(t => {
                    Dispatcher.Invoke(() =>
                    {
                        play_button_Click(sender, new RoutedEventArgs());

                    });
                });
            }
        }

        private void IncreaseRepeatButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var trackBackground = (Border)playBackProgressBar.Template.FindName("TrackBackground", playBackProgressBar);
            if (trackBackground != null)
            {
                var point = e.GetPosition(trackBackground);
                var xOffset = point.X;
                var parentWidth = trackBackground.ActualWidth; // tương đương 86400 giây
                var offset = xOffset * (86400 / parentWidth);
                TimeSpan seekTimeSpan = TimeSpan.FromSeconds(offset);
                pause_button_Click(sender, new RoutedEventArgs());
                playBackProgressBar.Value = offset;
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month, SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                pause_button.Visibility = Visibility.Collapsed;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = false;
                Task.Delay(300).ContinueWith(t => {
                    Dispatcher.Invoke(() =>
                    {
                        play_button_Click(sender, new RoutedEventArgs());

                    });
                });
            }

        }

        private void stop_button_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() => {
                TrackCanvas.Children.Clear();
                TrackCanvas.Children.Add(TodayGuard);
            });
            playBackProgressBar.Value = 0;
            if (SelectedDateTime != null)
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year,
                    SelectedDateTime.Month, SelectedDateTime.Day, 0, 0, 0);
            // Ẩn nút pause, hiện nút play
            pause_button.Visibility = Visibility.Collapsed;
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = false;
            // Enable chọn thời gian và nút tìm kiếm
            TogglePopupButton.IsEnabled = true;
            //SearchPlaybackVideo.IsEnabled = true;
            if (currentSelectedPlaybackBox != null)
            {
                if (currentSelectedPlaybackBox.IsFull)
                {
                    currentSelectedPlaybackBox.HandleDoubleClickScreen();

                }
                currentSelectedPlaybackBox.HandleStop();
                currentSelectedPlaybackBox.ClearLiveBox();
                currentSelectedPlaybackBox.SetShowAction(false, "");
            }
        }

        private void RenderMonthModeCalendar(DateTime viewDate)
        {
            DayMode_Grid.Visibility = Visibility.Collapsed;
            MonthMode_Grid.Visibility = Visibility.Visible;
            MonthModeContent_Grid.Children.Clear();
            CalendarTitleButtonText.Text = $"Năm {viewDate.Year}";
            var row_index = 0;
            var column_index = 0;
            var index = 0;
            for (int i = 0; i < 12; i++)
            {
                var dateItem = new DateTime(viewDate.Year, (i + 1), 1);
                var buttom_item = new Button();
                buttom_item.FontSize = 11;
                buttom_item.Content = $"Tháng {dateItem.Month}";
                buttom_item.Style = (Style)Application.Current.FindResource("FlatButton");
                buttom_item.FontWeight = FontWeights.Regular;
                buttom_item.Tag = dateItem;
                buttom_item.Click += CalendarItemMonth_Selected;
                MonthModeContent_Grid.Children.Add(buttom_item);

                Grid.SetColumn(buttom_item, column_index);
                Grid.SetRow(buttom_item, row_index);
                if (dateItem.ToShortDateString() == SelectedDateTime.ToShortDateString())
                {
                    buttom_item.Foreground = Helpers.HexToSolidColor("#069255");
                    buttom_item.FontWeight = FontWeights.Bold;
                    buttom_item.FontSize = 12;
                }

                ++index;
                ++column_index;
                if (index % 3 == 0)
                {
                    column_index = 0;
                    ++row_index;
                }
            }
        }

        private void CalendarItemMonth_Selected(object sender, RoutedEventArgs e)
        {
            DayMode_Grid.Visibility = Visibility.Visible;
            MonthMode_Grid.Visibility = Visibility.Collapsed;
            MyDatePickerMode = "dayMode";
            if (sender is Button calItem && calItem.Tag is DateTime calItemValue)
            {
                RenderDayModeCalendar(calItemValue);
            }
        }

        private async void CalendarItem_Selected(object sender, RoutedEventArgs e)
        {
            if (sender is Button calItem && calItem.Tag is DateTime calItemValue)
            {
                SelectedDateTime = calItemValue;
                SelectedDateText.Text = calItemValue.ToString("dd/MM/yyyy");
                TogglePopupButton.IsChecked = false;
                if (FormLoaded)
                {
                    Dispatcher.Invoke(() => {
                        TrackCanvas.Children.Clear();
                        TrackCanvas.Children.Add(TodayGuard);
                    });
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    pause_button.Visibility = Visibility.Collapsed;
                    if (currentSelectedPlaybackBox != null)
                    {
                        if (!string.IsNullOrEmpty(currentSelectedPlaybackBox.Sn))
                        {
                            if (SelectedDateTime != currentSelectedPlaybackBox.searchDateTime)
                            {
                                await currentSelectedPlaybackBox.QueryRecordEx();
                            }
                            if (currentSelectedPlaybackBox.IsPlaying)
                            {
                                currentSelectedPlaybackBox.HandleStop();
                                currentSelectedPlaybackBox.searchDateTime = SelectedDateTime;
                                
                            }
                            else
                            {
                                currentSelectedPlaybackBox.searchDateTime = SelectedDateTime;
                            }
                        }

                    }

                    var selectedDate = (DateTime)SelectedDateTime;
                    var isToday = IsToday(selectedDate);
                    if (isToday)
                    {
                        todayGuard_timer.Start();
                        TodayGuard.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        todayGuard_timer.Stop();
                        TodayGuard.Visibility = Visibility.Collapsed;
                    }

                    if (currentSelectedPlaybackBox != null && currentSelectedPlaybackBox.TruckCameraModel != null)
                    {
                        await GetTimeLineSelectedBox(currentSelectedPlaybackBox);
                        HandleShowVideoTimeLine(currentSelectedPlaybackBox.videoTimeArray);
                    }

                    downloadVideoModal.SelectedDate = selectedDate;
                    downloadVideoModal.SelectedDateText = SelectedDateTime.ToString("dd-MM-yyyy");
                }
            }
        }

        private void CalendarTitleButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyDatePickerMode == "dayMode")
            {
                MyDatePickerMode = "monthMode";
                RenderMonthModeCalendar(SelectedDateTime);
            }
        }

        private void myDateTimePickerPopup_Closed(object sender, EventArgs e)
        {
            MyDatePickerMode = "dayMode";
            DayMode_Grid.Visibility = Visibility.Visible;
            MonthMode_Grid.Visibility = Visibility.Collapsed;
            CalendarViewDateTime = SelectedDateTime;
        }

        private void Calendar_PrevButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyDatePickerMode == "dayMode")
            {
                CalendarViewDateTime = CalendarViewDateTime.AddMonths(-1);
                RenderDayModeCalendar(CalendarViewDateTime);
            }
            else
            {
                CalendarViewDateTime = CalendarViewDateTime.AddYears(-1);
                RenderMonthModeCalendar(CalendarViewDateTime);
            }
        }

        private void Calendar_NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyDatePickerMode == "dayMode")
            {
                CalendarViewDateTime = CalendarViewDateTime.AddMonths(1);
                RenderDayModeCalendar(CalendarViewDateTime);
            }
            else
            {
                CalendarViewDateTime = CalendarViewDateTime.AddYears(1);
                RenderMonthModeCalendar(CalendarViewDateTime);
            }
        }

        #endregion

        private void SelectStation_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            DoSearch();
        }

        private async void LockFlagBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: TruckCameraModel truckCameraModel })
            {
                if (MainWindow.Instance.IsSuperAdmin == false && MainWindow.Instance.IsBod == false)
                {
                    // Hiện thông báo : bạn không có quyền mở khóa
                    MessageBox.Show("Bạn không có quyền khoá/mở khóa!");
                    return;
                }
                var setLock = !truckCameraModel.IsLock;
                var lockText = setLock ? "khóa cam xe tải" : "mở khóa cam xe tải";
                var confirmDialogResult = System.Windows.Forms.MessageBox.Show(
                    $"Bạn có chắc muốn thực hiện {lockText}?", "CẢNH BÁO", (MessageBoxButtons)MessageBoxButton.YesNo,
                    MessageBoxIcon.Question);
                if (confirmDialogResult == DialogResult.Yes)
                {
                    var response =
                        await MainWindow.Instance.CameraService.ChangeTruckLockStatus(truckCameraModel.Id, setLock);
                    if (response is { Success: true })
                    {
                        if (setLock == false)
                        {
                            truckCameraModel.IsLock = false;
                            truckCameraModel.IsLockKind = PackIconMaterialDesignKind.LockOpen;
                            MessageBox.Show("Mở khoá cam xe tải thành công !");
                        }
                        else
                        {
                            truckCameraModel.IsLock = true;
                            truckCameraModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                            MessageBox.Show("Khoá cam xe tải thành công !");
                        }
                    }
                }
            }
        }

    }
}
