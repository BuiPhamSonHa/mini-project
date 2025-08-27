using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Core;
using GDevice.Websocket;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using static GDevice.Common.Utils.Constants;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using ContextMenu = System.Windows.Controls.ContextMenu;
using MessageBox = System.Windows.MessageBox;
using Timer = System.Timers.Timer;
using UserControl = System.Windows.Controls.UserControl;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for TruckLiveStreamPage.xaml
    /// </summary>
    public partial class TruckLiveStreamPage : UserControl
    {
        public static TruckLiveStreamPage instance;

        private string _searchText;

        private DispatcherTimer _searchTimer;

        public bool LiveStreamFetching = false;

        public List<TruckCameraModel> SelectedCameras = new List<TruckCameraModel>();

        public int currentSelectBoxIndex = 0;

        public bool openChannelByDoubleClick = false;

        // Paging
        public int limit = 64;

        public int offset = 1;

        // Danh sách ở TreeView
        public ObservableCollection<ProvinceModel> StationTrees = new();

        private static readonly HttpClient client = new();

        public Grid LivePanel = new Grid();

        public bool is_fullscreen = false;

        public string layout_setting = "3x3";

        public int numberOfLiveBox = 9;

        public string liveBoxSelectKey = "4,4,4,4";

        private bool FormLoaded = false;

        public List<LiveBoxInfo> LiveBoxes = new List<LiveBoxInfo>();

        public List<TruckCameraLive> AllLiveBox = new List<TruckCameraLive>();

        public List<TruckCameraLive> ListActiveLiveBox = new List<TruckCameraLive>();

        public List<TruckCameraModel> OrginalListTruckCamera = new List<TruckCameraModel>();

        private log4net.ILog Log = log4net.LogManager.GetLogger(typeof(TruckLiveStreamPage));

        //public List<CameraModel> ListCamera = new List<CameraModel>();

        public TruckCameraWebsocketClient GClient { get; set; } = new TruckCameraWebsocketClient();

        public Dictionary<string, bool> TruckCameraSubscribers { get; set; }
        public AddTagTruckIncident AddTagTruckIncident { get; set; }
        private Timer _killSessionCheckTimer;

        public TruckLiveStreamPage()
        {
            InitializeComponent();
            TruckCameraSubscribers = new Dictionary<string, bool>();
            instance = this;
            _searchTimer = new();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(200);
            _searchTimer.Tick += _searchTimer_Tick;
            GClient.TruckLiveStreamPage = this;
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
            var playedBoxes = AllLiveBox.Where(x => x.TruckCameraModel != null && x.TruckCameraModel.Id != null);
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

        public void HandleSelectLiveBox(int row_index, int column_index)
        {

            var index = 0;
            AllLiveBox.ForEach(livebox =>
            {
                if (livebox.RowIndex == row_index && livebox.ColIndex == column_index)
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#c00");
                    currentSelectBoxIndex = index;
                }
                else
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                }
                ++index;
            });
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
                    LiveStreamFetching = true;
                    selectedStation.IsExpanded = true;
                    if (currentSelectBoxIndex == -1)
                        currentSelectBoxIndex = 0;
                    var cameraIndex = 0;
                    // Xóa Cam hiện tại
                    selectedStation.ListCamera.ToList().ForEach((camera) =>
                    {
                        var currentPlay = AllLiveBox.FirstOrDefault(x => x.Sn == camera.Sn);
                        if (currentPlay != null)
                        {
                            currentPlay.TruckCameraModel.IsChecked = false;
                            SelectedCameras.Remove(currentPlay.TruckCameraModel);
                            currentPlay.ClearLiveBox();
                        }
                    });

                    TruckCameraLive lastLiveBox = null;
                    var listActiveCam = selectedStation.ListCamera.Where(x => x.IsAutoRegister && x.LiveStatus == 4).ToList();

                    var logs = new LogActionInfo() { Version = MainWindow.AppVersion, Platform = "app_desktop", ChannelIds = new List<string>(), DvrIds = new List<string>()};

                    for (int i = currentSelectBoxIndex; i < AllLiveBox.Count; i++)
                    {
                        var liveBox = AllLiveBox[i];
                        lastLiveBox = liveBox;
                        if (cameraIndex == listActiveCam.Count)
                            break;
                        if (!string.IsNullOrEmpty(liveBox.Sn))
                        {
                            liveBox.TruckCameraModel.IsChecked = false;
                            SelectedCameras.Remove(liveBox.TruckCameraModel);
                            liveBox.ClearLiveBox();
                        }
                        var camera = listActiveCam[cameraIndex];
                        if (camera.IsLock == false || MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        {
                            camera.IsChecked = true;
                            liveBox.Sn = camera.Sn;
                            liveBox.TruckCameraModel = camera;
                            logs.ChannelIds.Add($"{camera.StationId}_{camera.LicensePlate}_{camera.SetupPosition}");
                            SelectedCameras.Add(camera);
                            liveBox.ExecutePlay(liveBox.Sn);
                        }
                        else
                        {
                            camera.IsEnableCheckbox = false;
                        }
                        ++cameraIndex;
                        currentSelectBoxIndex++;
                    }
                    if (logs.ChannelIds.Count > 0)
                    {
                        MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
                        {
                            Action = LogActionType.LiveStream_Play,
                            Info = logs
                        });
                    }
                    if (lastLiveBox != null)
                    {
                        this.HandleSelectLiveBox(lastLiveBox.RowIndex, lastLiveBox.ColIndex);
                    }
                    this.LiveStreamFetching = false;
                    openChannelByDoubleClick = false;
                }

            }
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

        private void HandleCameraCheckBox_Checked(object sender, RoutedEventArgs e)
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
                    TruckCameraLive freeLiveBox = AllLiveBox[this.currentSelectBoxIndex];
                    if ((freeLiveBox.TruckCameraModel != null) && !string.IsNullOrEmpty(freeLiveBox.Sn))
                    {
                        freeLiveBox.ClearLiveBox();
                    }
                    freeLiveBox.Sn = selectedCamera.Sn;
                    freeLiveBox.TruckCameraModel = selectedCamera;
                    MainWindow.Instance.CameraService.LogTruckAction(new LogActionRequest()
                    {
                        Action = LogActionType.LiveStream_Play,
                        Info = new LogActionInfo()
                        {
                            ChannelIds = new List<string>() { $"{selectedCamera.StationId}_{selectedCamera.LicensePlate}_{selectedCamera.SetupPosition}", },
                            Platform = "app_desktop",
                            Version = MainWindow.AppVersion
                        },

                    });
                    freeLiveBox.ExecutePlay(freeLiveBox.Sn);
                    int num2 = AllLiveBox.FindIndex(x => (x.RowIndex == freeLiveBox.RowIndex) && (x.ColIndex == freeLiveBox.ColIndex));
                    num2 = (num2 >= (AllLiveBox.Count - 2)) ? (AllLiveBox.Count - 1) : (num2 + 1);
                    TruckCameraLive live = AllLiveBox[num2];
                    this.HandleSelectLiveBox(live.RowIndex, live.ColIndex);
                }
            }

        }

        private void HandleCameraCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var selectedTruckCamera = (sender as CheckBox)?.DataContext as TruckCameraModel;
            if (selectedTruckCamera != null)
            {
                if (selectedTruckCamera.Supplier == "STREAMAX")
                {
                    var removeIndex = SelectedCameras.FindIndex(x => x.Sn == selectedTruckCamera.Sn);
                    if (removeIndex > -1)
                    {
                        SelectedCameras.RemoveAt(removeIndex);
                        var liveboxesNeedRemove = AllLiveBox.FindAll(x =>x.TruckCameraModel != null &&  x.Sn == selectedTruckCamera.Sn && x.TruckCameraModel.SetupPosition == selectedTruckCamera.SetupPosition);
                        liveboxesNeedRemove.ForEach(releaseLiveBox =>
                        {
                            if (releaseLiveBox != null)
                            {
                                releaseLiveBox.ClearLiveBox();
                                releaseLiveBox.Sn = "";
                                releaseLiveBox.TruckCameraModel = null;
                            }
                        });
                    }
                }
                else
                {
                    var removeIndex = SelectedCameras.FindIndex(x => x.Sn == selectedTruckCamera.Sn);
                    if (removeIndex > -1)
                    {
                        SelectedCameras.RemoveAt(removeIndex);
                        var liveboxesNeedRemove = AllLiveBox.FindAll(x => x.Sn == selectedTruckCamera.Sn);
                        liveboxesNeedRemove.ForEach(releaseLiveBox =>
                        {
                            if (releaseLiveBox != null)
                            {
                                releaseLiveBox.ClearLiveBox();
                                releaseLiveBox.Sn = "";
                                releaseLiveBox.TruckCameraModel = null;
                            }
                        });
                    }
                }
            }
        }


        private void GoFullScreenButton_Click(object sender, RoutedEventArgs e)
        {
            if (is_fullscreen) return;
            is_fullscreen = true;
            LiveScreen_Search.Visibility = Visibility.Hidden;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(0);
            Taskbar.Hide();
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
            Taskbar.Show();
        }

        private void LayoutSetting_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            if (FormLoaded)
            {
                var selectedLayout = (ComboBoxItem)LayoutSetting.SelectedItem;
                if (selectedLayout != null)
                {
                    if (selectedLayout.Content.ToString() == layout_setting) return;
                    layout_setting = selectedLayout.Content.ToString();
                    if (layout_setting == "3x3")
                    {
                        numberOfLiveBox = 9;
                    }
                    else if (layout_setting == "4x4")
                    {

                        numberOfLiveBox = 16;
                    }
                    if (layout_setting == "6x6")
                    {

                        numberOfLiveBox = 36;
                    }
                    if (layout_setting == "8x8")
                    {

                        numberOfLiveBox = 64;
                    }

                    ListActiveLiveBox = LivePanel.Children.Cast<TruckCameraLive>().ToList().FindAll(x => !string.IsNullOrEmpty(x.Sn));
                    LivePanel.Children.Clear();
                    LivePanel.RowDefinitions.Clear();
                    LivePanel.ColumnDefinitions.Clear();
                    ScreenPanel.Children.Remove(LivePanel);
                    var currentNumberLiveBox = LiveBoxes.Count();
                    if (numberOfLiveBox > currentNumberLiveBox)
                    {
                        // Cần thêm box
                        for (int index = 0; index < numberOfLiveBox - currentNumberLiveBox; index++)
                        {
                            var tempLiveBox = new LiveBoxInfo
                            {
                                Id = $"live_box_{index + currentNumberLiveBox + 1}",
                            };
                            LiveBoxes.Add(tempLiveBox);
                        }
                    }
                    else
                    {
                        var count = ListActiveLiveBox.Count();
                        var takeNumber = count;
                        if (count > numberOfLiveBox)
                        {
                            takeNumber = numberOfLiveBox;
                            for (int i = takeNumber; i < count; i++)
                            {
                                ListActiveLiveBox[i].ClearLiveBox();
                            }
                        }
                        ListActiveLiveBox = ListActiveLiveBox.Take(takeNumber).ToList();
                        if (ListActiveLiveBox.Count == numberOfLiveBox)
                        {
                            LiveBoxes = LiveBoxes.FindAll(x => ListActiveLiveBox.FindIndex(y => y.Sn == x.Sn) > -1);
                        }
                        else if (ListActiveLiveBox.Count() < numberOfLiveBox)
                        {
                            LiveBoxes = LiveBoxes.FindAll(x => ListActiveLiveBox.FindIndex(y => y.Sn == x.Sn) > -1);
                            // Cần thêm box
                            currentNumberLiveBox = LiveBoxes.Count;
                            for (int index = 0; index < numberOfLiveBox - currentNumberLiveBox; index++)
                            {
                                var tempLiveBox = new LiveBoxInfo
                                {
                                    Id = $"live_box_{index + currentNumberLiveBox + 1}",
                                };
                                LiveBoxes.Add(tempLiveBox);
                            }
                        }
                    }
                    currentSelectBoxIndex = 0;
                    AddLiveBoxesToLayout();
                    HandleSelectLiveBox(0, 0);
                }
            }

        }

        public void Initialize_LiveBox()
        {
            var prevLiveBoxes = LivePanel.Children.Cast<TruckCameraLive>();
            if (prevLiveBoxes != null && prevLiveBoxes.Count() > 0)
            {
                prevLiveBoxes.ToList().ForEach(box =>
                {
                    box.Sn = "";
                    box.ClearLiveBox();
                });
            }
            if (LiveBoxes.Count == 0)
            {
                for (int index = 0; index < numberOfLiveBox; index++)
                {

                    var tempLiveBox = new LiveBoxInfo
                    {
                        Id = $"live_box_{index + 1}",
                        Status = LiveBoxStatus.FREE,
                    };
                    LiveBoxes.Add(tempLiveBox);
                }
            }

        }
        private void AddLiveBoxesToLayout()
        {
            ScreenPanel.Children.Remove(LivePanel);
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            LivePanel.Children.Clear();
            var index = 0;
            var row_index = 0;
            var column_index = 0;
            int numberOfColumn = 0;
            if (numberOfLiveBox == 9)
            {
                numberOfColumn = 3;
            }
            else if (numberOfLiveBox == 16)
            {
                numberOfColumn = 4;
            }
            else if (numberOfLiveBox == 36)
            {
                numberOfColumn = 6;
            }
            else if (numberOfLiveBox == 64)
            {
                numberOfColumn = 8;
            }
            for (int i = 0; i < numberOfColumn; i++)
            {
                var gridRow = new System.Windows.Controls.RowDefinition();
                var columnRow = new System.Windows.Controls.ColumnDefinition();
                LivePanel.RowDefinitions.Add(gridRow);
                LivePanel.ColumnDefinitions.Add(columnRow);
            }
            AllLiveBox.Clear();

            LiveBoxes.ForEach(box => {
                TruckCameraLive live = new TruckCameraLive();
                live.Sn = box.Sn;
                live.ColIndex = column_index;
                live.RowIndex = row_index;
                live.Info = box;
                if (!string.IsNullOrEmpty(box.Sn))
                {
                    TruckCameraLive activeLiveBox = this.ListActiveLiveBox.FirstOrDefault<TruckCameraLive>(x => x.Sn == box.Sn);
                    if (live != null)
                    {
                        live = activeLiveBox;
                    }
                }
                live.RowIndex = row_index;
                live.ColIndex = column_index;
                live.BoxIndex = this.LivePanel.Children.Add(live);
                Grid.SetRow(live, row_index);
                Grid.SetColumn(live, column_index);
                this.AllLiveBox.Add(live);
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
            ScreenPanel.Children.Add(LivePanel);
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


        public void CloseAllLiveStreamVideo(TruckCameraLive liveBox)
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
                HandleSelectLiveBox(0, 0);

            }
        }
        private void ResetAllSelectedTruckCamera()
        {
            this.AllLiveBox.ForEach(liveBox=> { 
                if(string.IsNullOrEmpty(liveBox.Sn) == false && liveBox.TruckCameraModel != null)
                {
                    //liveBox.TruckCameraModel.LiveStatus = Constants.LiveStatus.STAND_BY;
                    liveBox.ClearLiveBox();
                    SelectedCameras.Remove(liveBox.TruckCameraModel);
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
        async public void HandleBrowseListTruckCamera(List<DataSourceItemModel> stationModels, List<DataSourceItemModel> plateModels)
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
            if(plateModels.Count > 0)
            {
                plateQueryString = string.Join(",", plateModels.Select(x=>x.Value));
            }

            LoadingDvr.Visibility = Visibility.Visible;
            NoData.Visibility = Visibility.Collapsed;
            try
            {
                var result = await MainWindow.Instance.CameraService.GetTruckCameras(limit, offset, stationQueryString, plateQueryString);
                if (result is { Data: { } })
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
                    OrginalListTruckCamera = data.Select(truckCamera=> {
                        truckCamera.LatestOnlineStr = string.IsNullOrEmpty(truckCamera.LatestOnline) ? "" : Helpers.GetLastOnlineStr(Convert.ToDateTime(truckCamera.LatestOnline));
                        truckCamera.CameraStatusColor = Helpers.HexToSolidColor(truckCamera.Status == 0 ? "#b5b5c3" : "#01904a");
                        truckCamera.CameraStatusKind = truckCamera.Status == 0 ? "Videocamoff" : "Videocam";
                        var cam_id = truckCamera.Id;
                        var viTri = truckCamera.SetupPosition == 1 ? "Cabin" : "Thùng";
                        var isAutoRegister = truckCamera.IsAutoRegister ? "YES" : "NO";
                        var trangThai = truckCamera.Status == 0 ? "Offline" : "Online";
                        var trangThaiLive = Helpers.GetTruckCameraStatus(truckCamera.LiveStatus);
                        var isCurrentSelected = SelectedCameras.Any(s => s.Sn == truckCamera.Sn);
                        truckCamera.vitri = viTri;
                        truckCamera.trangthai = trangThai;
                        truckCamera.trangThaiLive = trangThaiLive;

                        // set up property of truck
                        truckCamera.CameraStatusName = trangThai;
                        if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        {
                            truckCamera.IsEnableCheckbox = true;
                            truckCamera.IsChecked = isCurrentSelected;
                        }
                        else
                        {
                            truckCamera.IsChecked = truckCamera.lock_flg != 1 && isCurrentSelected;
                            truckCamera.IsEnableCheckbox = truckCamera.lock_flg == 0 ? true : false;
                            truckCamera.ChannelNameForeGround = truckCamera.lock_flg == 1 ? Helpers.HexToSolidColor("#a9a9a9") : Helpers.HexToSolidColor("#000000");
                        }
                        truckCamera.IsLockKind = truckCamera.lock_flg == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                        truckCamera.IsLock = truckCamera.lock_flg == 1;

                        sb.Clear();
                        sb.Append($"Id cam: {cam_id}\n");
                        sb.Append($"Tên cam: {truckCamera.CameraName}\n");
                        sb.Append($"Kho: {truckCamera.StationName}\n");
                        sb.Append($"Biển số xe: {truckCamera.LicensePlate}\n");
                        sb.Append($"Vị trí: {viTri}\n");
                        sb.Append($"Trạng thái: {trangThai}\n");
                        sb.Append($"Trạng thái livestream: {trangThaiLive}\n");
                        sb.Append($"SN: {truckCamera.Sn}\n");
                        sb.Append($"AutoRegister: {isAutoRegister}");
                        truckCamera.CameraTooltip = sb.ToString();

                        //CameraModel cameraModel = new CameraModel();
                        //cameraModel.Id = truckCamera.Id;
                        //cameraModel.CameraName = truckCamera.CameraName;
                        //cameraModel.StationId = truckCamera.StationId;
                        //cameraModel.StationName = truckCamera.StationName;
                        //cameraModel.LicensePlate = truckCamera.LicensePlate;
                        //cameraModel.Sn = truckCamera.Sn;
                        //cameraModel.Truck_id = truckCamera.Truck.Id;
                        //cameraModel.Status = trangThai;
                        //ListCamera.Add(cameraModel);

/*                        truckCamera.IsEnableCheckbox = truckCamera.IsAutoRegister == true && truckCamera.Status == 1;
*/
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
            Initialize_LiveBox();
            AddLiveBoxesToLayout();
            HandleSelectLiveBox(0, 0);
            FormLoaded = true;
            SelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(MainWindow.ListTruckStation.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId }));
            SelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            SelectStation.SelectContentPlaceHolderTip = "kho";
            SelectLicesePlate.SelectContentPlaceHolder = "Chưa chọn biển số";
            SelectLicesePlate.SelectContentPlaceHolderTip = "biển số";
            SelectLicesePlate.ItemsSource = new ObservableCollection<DataSourceItemModel>(MainWindow.ListLicensePlate.Select(x=> 
                new DataSourceItemModel { Label = x, Value = x})
            );
            HandleBrowseListTruckCamera(new List<DataSourceItemModel>(), new List<DataSourceItemModel>());

            Task.Delay(1000).ContinueWith(t =>
            {
                this.Dispatcher.Invoke(() =>
                {
                    foreach (var dataSourceItemModel in SelectStation.ItemsSource)
                    {
                        if (dataSourceItemModel != null && dataSourceItemModel.IsSelected)
                        {
                            SelectStation.SelectedValues.Add(dataSourceItemModel);
                        }
                    }
                    SelectStation.SetSelectedContent();
                    foreach (var dataSourceItemModel in SelectLicesePlate.ItemsSource)
                    {
                        if (dataSourceItemModel != null && dataSourceItemModel.IsSelected)
                        {
                            SelectLicesePlate.SelectedValues.Add(dataSourceItemModel);
                        }
                    }
                    SelectLicesePlate.SetSelectedContent();
                });
                
            });
            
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

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            this.GClient.Disconnect();
            ResetAllSelectedTruckCamera();
            LiveBoxes.Clear();
            LivePanel.Children.Clear();
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            ScreenPanel.Children.Remove(LivePanel);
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

        private void SelectStation_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            DoSearch();
        }
        private void SelectPlate_OnPopupClosed(object sender, RoutedEventArgs e)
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
                    var response = await MainWindow.Instance.CameraService.ChangeTruckLockStatus(truckCameraModel.Id, setLock);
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
