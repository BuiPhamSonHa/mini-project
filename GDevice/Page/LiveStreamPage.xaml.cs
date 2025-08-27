using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using MahApps.Metro.IconPacks;
using ToastNotifications.Messages;
using static GDevice.Common.Utils.Constants;
using System.Windows.Forms;
using GDevice.Common.Dto;
using GDevice.ViewModel;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using MenuItem = System.Windows.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using RadioButton = System.Windows.Controls.RadioButton;
using Timer = System.Timers.Timer;
using GDevice.Services;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for LiveStreamPage.xaml
    /// </summary>
    public partial class LiveStreamPage : INotifyPropertyChanged
    {
        public static LiveStreamPage Instance;
        private string _searchText;
        private DispatcherTimer _searchTimer;
        private Timer _killSessionCheckTimer;
        public bool LiveStreamFetching = false;


        /// <summary>
        /// Dictionary để giữ những channel đang được mở
        /// </summary>
        public ConcurrentDictionary<string, ChannelTreeModel> SelectedChannelTreeModels = new();

        public int currentSelectBoxIndex = 0;
        public LiveBox currentSelectBox;
        public bool openChannelByDoubleClick = false;


        public Grid LivePanel = new Grid();


        public bool is_fullscreen = false;

        public string layout_setting = "3x3";


        public int numberOfLiveBox = 9;

        public string tabKey = "all";

        public string live_stream_type = "Thấp";
        private bool FormLoaded = false;

        public List<LiveBox> AllLiveBox = new List<LiveBox>();
        public List<LiveBox> ListActiveLiveBox = new List<LiveBox>();

        public static UserLayout UserLayout { get; set; }
        public static List<BoxLayout> PendingBoxLayouts { get; set; }

        public UserLayout BookMark { get; set; }

        private bool IsChangingStreamType { get; set; }

        private ObservableCollectionEx<ProvinceTreeModel> _allProvinceTreeModels = new();
        private ObservableCollectionEx<AreaStationTagViewModel> _areaStationTagDatasource = new();
        private bool _isShowAreaStationTag;
        private string _inputAreaStationTag;
        private string _selectedAreaStation;
        private string _selectedAreaStationId;

        private bool _isShowAreaStationTagChannel;
        private string _selectedAreaStationChannel;
        private ChannelTreeModel _selectedAreaStationChannelModel;

        /// <summary>
        /// Danh sách tất cả camera
        /// </summary>
        public ObservableCollectionEx<ProvinceTreeModel> AllProvinceTreeModels
        {
            get => _allProvinceTreeModels;
            set
            {
                if (value == _allProvinceTreeModels) return;
                _allProvinceTreeModels = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollectionEx<ProvinceTreeModel> _adminProvinceTreeModels = new();

        /// <summary>
        /// Danh sách camera hành chính
        /// </summary>
        public ObservableCollectionEx<ProvinceTreeModel> AdminProvinceTreeModels
        {
            get => _adminProvinceTreeModels;
            set
            {
                if (value == _adminProvinceTreeModels) return;
                _adminProvinceTreeModels = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollectionEx<ProvinceTreeModel> _inspectorProvinceTreeModels = new();

        /// <summary>
        /// Danh sách camera thanh tra
        /// </summary>
        public ObservableCollectionEx<ProvinceTreeModel> InspectorProvinceTreeModels
        {
            get => _inspectorProvinceTreeModels;
            set
            {
                if (value == _inspectorProvinceTreeModels) return;
                _inspectorProvinceTreeModels = value;
                OnPropertyChanged();
            }
        }


        public ObservableCollectionEx<AreaStationTagViewModel> AreaStationTagDatasource
        {
            get => _areaStationTagDatasource;
            set
            {
                if (value == _areaStationTagDatasource) return;
                _areaStationTagDatasource = value;
                OnPropertyChanged();
            }
        }

        public bool IsShowAreaStationTag
        {
            get => _isShowAreaStationTag;
            set
            {
                if (value == _isShowAreaStationTag) return;
                _isShowAreaStationTag = value;
                OnPropertyChanged();
            }
        }

        public string InputAreaStationTag
        {
            get => _inputAreaStationTag;
            set
            {
                if (value == _inputAreaStationTag) return;
                _inputAreaStationTag = value;
                OnPropertyChanged();
            }
        }

        public string SelectedAreaStation
        {
            get => _selectedAreaStation;
            set
            {
                if (value == _selectedAreaStation) return;
                _selectedAreaStation = value;
                OnPropertyChanged();
            }
        }


        public bool IsShowAreaStationTagChannel
        {
            get => _isShowAreaStationTagChannel;
            set
            {
                if (value == _isShowAreaStationTagChannel) return;
                _isShowAreaStationTagChannel = value;
                OnPropertyChanged();
            }
        }


        public string SelectedAreaStationChannel
        {
            get => _selectedAreaStationChannel;
            set
            {
                if (value == _selectedAreaStationChannel) return;
                _selectedAreaStationChannel = value;
                OnPropertyChanged();
            }
        }


        private readonly System.Windows.Media.Brush _selectedLiveBoxBorderBrush = Helpers.HexToSolidColor("#c00");

        private readonly System.Windows.Media.Brush
            _unSelectedLiveBoxBorderBrush = Helpers.HexToSolidColor("#FF707070");


        public LiveStreamPage()
        {
            InitializeComponent();
            Instance = this;
            _searchTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            _searchTimer.Tick += _searchTimer_Tick;

            _killSessionCheckTimer = new();
            _killSessionCheckTimer.Interval = App.KillSessionTimeStamp;
            _killSessionCheckTimer.Elapsed += KillSessionCheckTimerOnElapsed;
            _killSessionCheckTimer.Start();
            DataContext = this;
        }

        private long _callApiKillStamp;
        private long _realtimeKillStamp;

        private async void KillSessionCheckTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                return;
            if (_callApiKillStamp <= MainWindow.CTimer.ElapsedMilliseconds)
            {
                _callApiKillStamp = MainWindow.CTimer.ElapsedMilliseconds + App.KillSessionTimeStamp;
                var playedBoxes = AllLiveBox.Where(x => x.ChannelTreeModel != null && x.ChannelTreeModel.Dvr != null);
                var listDvr = playedBoxes
                    .Select(x => x.ChannelTreeModel.Dvr.DvrId).Distinct().ToList();
                if (listDvr.Any())
                {
                    var checkResult =
                        await MainWindow.Instance.CameraService.DvrLockingByTimeCheck(listDvr);
                    if (checkResult is { Success: true, Data: not null })
                    {
                        var checkTime = DateTime.Now;
                        foreach (var playedBox in playedBoxes)
                        {
                            var dvrId = playedBox.ChannelTreeModel.Dvr.DvrId;
                            if (checkResult.Data.LockStatus.ContainsKey(dvrId))
                            {
                                checkResult.Data.LockStatus.TryGetValue(dvrId, out var lockInfoDto);
                                if (lockInfoDto != null)
                                {
                                    var isLock = false;
                                    if (lockInfoDto.LockFlag == 1)
                                    {
                                        isLock = true;
                                    }
                                    else
                                    {
                                        foreach (var logLockTimeConfig in lockInfoDto.LockTimeConfigs)
                                        {
                                            if (logLockTimeConfig.Start <= checkTime &&
                                                checkTime <= logLockTimeConfig.End)
                                            {
                                                isLock = true;
                                                break;
                                            }
                                        }
                                    }

                                    if (isLock)
                                    {
                                        Dispatcher.Invoke(() =>
                                        {
                                            playedBox.ChannelTreeModel.Dvr.IsLock = true;
                                            playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                                            playedBox.ClearLiveBox();
                                        });
                                    }
                                    else
                                    {
                                        playedBox.ChannelTreeModel.Dvr.IsLock = false;
                                        playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.LockOpen;
                                        playedBox.LastLockDvrCheck = lockInfoDto.LockTimeConfigs;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (_realtimeKillStamp <= MainWindow.CTimer.ElapsedMilliseconds)
            {
                _realtimeKillStamp = MainWindow.CTimer.ElapsedMilliseconds + 1000;
                var playedBoxes = AllLiveBox.Where(x =>
                    x.ChannelTreeModel != null && x.ChannelTreeModel.Tag != null &&
                    string.IsNullOrEmpty(x.ChannelTreeModel.Tag.DvrId) == false).ToList();
                foreach (var playedBox in playedBoxes)
                {
                    if (playedBox.LastLockDvrCheck == null)
                        continue;
                    var isLock = playedBox.IsLockByTime(playedBox.LastLockDvrCheck);
                    if (isLock)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            playedBox.IsError = true;
                            playedBox.ErrorMessage = "Đầu thu này đang bị khóa theo khung giờ.Vui lòng thử lại sau";
                            playedBox.closeStream();
                            playedBox.ChannelTreeModel.Dvr.IsLock = true;
                            playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                        });
                    }
                }
            }
        }

        public async void ReloadTreeView()
        {
            if (tabKey == "all")
            {
                DoSearchEx();
            }
            else if (tabKey == "admin")
            {
                // Camera hành chính
                // Camera thanh tra
                // Lấy danh sách tỉnh
                var userProvinceRes = await MainWindow.Instance.CameraService.GetListUserProvince(1);
                if (userProvinceRes is { Success: true })
                {
                    var listProvince = userProvinceRes.Data;
                    using var delayed = this.AdminProvinceTreeModels.DelayNotifications();
                    // Xóa những tỉnh mà list hiện tại có mà list api trả về không có
                    var removeProvinces = AdminProvinceTreeModels.Where(inspectorProvinceTreeModel =>
                        listProvince.FirstOrDefault(x =>
                            x.ProvinceId.ToString() == inspectorProvinceTreeModel.ProvinceId) == null).ToList();
                    removeProvinces.ForEach(x => this.AdminProvinceTreeModels.Remove(x));
                    listProvince.ForEach(province =>
                    {
                        var provinceTreeModel =
                            this.AdminProvinceTreeModels.FirstOrDefault(x =>
                                x.ProvinceId == province.ProvinceId.ToString());
                        if (provinceTreeModel != null)
                        {
                            // Nếu trong tree có rồi
                            provinceTreeModel.ProvinceId = province.ProvinceId.ToString();
                            provinceTreeModel.NoOfStation = province.NoOfStation;
                            provinceTreeModel.IsExpanded = false;
                        }
                        else
                        {
                            // Nếu trong tree chưa có
                            provinceTreeModel = new ProvinceTreeModel()
                            {
                                ProvinceId = province.ProvinceId.ToString(),
                                ProvinceName = province.ProvinceName,
                                NoOfStation = province.NoOfStation,
                                IsExpanded = false,
                                Stations = new ObservableCollectionEx<StationTreeModel>()
                            };
                            AdminProvinceTreeModels.Add(provinceTreeModel);
                        }
                    });
                }
                else
                {
                    this.AdminProvinceTreeModels.Clear();
                    this.NoData.Visibility = Visibility.Visible;
                }
            }
            else
            {
                // Camera thanh tra
                // Lấy danh sách tỉnh
                var userProvinceRes = await MainWindow.Instance.CameraService.GetListUserProvince(2);
                if (userProvinceRes is { Success: true })
                {
                    var listProvince = userProvinceRes.Data;
                    using var delayed = this.InspectorProvinceTreeModels.DelayNotifications();
                    // Xóa những tỉnh mà list hiện tại có mà list api trả về không có
                    var removeProvinces = InspectorProvinceTreeModels.Where(inspectorProvinceTreeModel =>
                        listProvince.FirstOrDefault(x =>
                            x.ProvinceId.ToString() == inspectorProvinceTreeModel.ProvinceId) == null).ToList();
                    removeProvinces.ForEach(x => this.InspectorProvinceTreeModels.Remove(x));
                    listProvince.ForEach(province =>
                    {
                        var provinceTreeModel =
                            this.InspectorProvinceTreeModels.FirstOrDefault(x =>
                                x.ProvinceId == province.ProvinceId.ToString());
                        if (provinceTreeModel != null)
                        {
                            // Nếu trong tree có rồi
                            provinceTreeModel.ProvinceId = province.ProvinceId.ToString();
                            provinceTreeModel.NoOfStation = province.NoOfStation;
                            provinceTreeModel.IsExpanded = false;
                        }
                        else
                        {
                            // Nếu trong tree chưa có
                            provinceTreeModel = new ProvinceTreeModel()
                            {
                                ProvinceId = province.ProvinceId.ToString(),
                                ProvinceName = province.ProvinceName,
                                NoOfStation = province.NoOfStation,
                                IsExpanded = false,
                                Stations = new ObservableCollectionEx<StationTreeModel>()
                            };
                            InspectorProvinceTreeModels.Add(provinceTreeModel);
                        }
                    });
                }
                else
                {
                    this.InspectorProvinceTreeModels.Clear();
                    this.NoData.Visibility = Visibility.Visible;
                }
            }
        }


        public void HandleSelectLiveBox(int rowIndex, int columnIndex)
        {
            var index = 0;
            AllLiveBox.ForEach(liveBox =>
            {
                if (liveBox.RowIndex == rowIndex && liveBox.ColumnIndex == columnIndex)
                {
                    liveBox.IsSelect = _selectedLiveBoxBorderBrush;
                    currentSelectBox = liveBox;
                    currentSelectBoxIndex = index;
                }
                else
                {
                    liveBox.IsSelect = _unSelectedLiveBoxBorderBrush;
                }

                ++index;
            });
        }


        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in ListDvrTreeView.Items)
            {
                TreeViewItem treeViewItem =
                    ListDvrTreeView.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (treeViewItem != null)
                {
                    treeViewItem.IsExpanded = false;
                }
            }
        }

        private void ExpandButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in ListDvrTreeView.Items)
            {
                TreeViewItem treeViewItem =
                    ListDvrTreeView.ItemContainerGenerator.ContainerFromItem(item) as TreeViewItem;
                if (treeViewItem != null)
                {
                    treeViewItem.ExpandSubtree();
                }
            }
        }

        private async void TreeViewItemEx_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (IsChangingStreamType)
            {
                // Đang đổi chất lượng
                MainWindow.Notifier.ShowWarning("Đang đổi chất lượng video livestream. Vui lòng thử lại sau.");
                return;
            }

            if (LiveStreamFetching)
            {
                MainWindow.Notifier.ShowWarning("Đang lấy video livestream. Vui lòng thử lại sau.");
                return;
            }

            e.Handled = true;
            var cc = (ContentControl)sender;
            if (cc is { DataContext: DvrTreeModel selectedDvr })
            {
                if (selectedDvr.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false) return;
                openChannelByDoubleClick = true;
                LiveStreamFetching = true;
                selectedDvr.IsExpanded = true;
                if (currentSelectBoxIndex == -1)
                    currentSelectBoxIndex = 0;
                var channelIndex = 0;
                // Xóa Cam hiện tại
                foreach (var selectedDvrChannel in selectedDvr.Channels)
                {
                    var currentPlay = AllLiveBox.FirstOrDefault(x =>
                        x.ChannelTreeModel != null && x.ChannelTreeModel.ChannelId == selectedDvrChannel.ChannelId);
                    if (currentPlay != null)
                    {
                        SelectedChannelTreeModels.TryRemove(currentPlay.ChannelTreeModel.ChannelId, out _);
                        currentPlay.ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                        currentPlay.ChannelTreeModel.IsChecked = false;
                        currentPlay.ClearLiveBox();
                    }
                }

                LiveBox lastLiveBox = null;
                var logs = new LogActionInfo()
                {
                    Version = MainWindow.AppVersion, Platform = "app_desktop", ChannelIds = new List<string>(),
                    DvrIds = new List<string>()
                };
                await MainWindow.LoginWithHighLevelSecurityEx(selectedDvr.Tag);
                for (int i = currentSelectBoxIndex; i < AllLiveBox.Count; i++)
                {
                    var liveBox = AllLiveBox[i];
                    lastLiveBox = liveBox;
                    if (channelIndex == selectedDvr.Channels.Count)
                        break;
                    if (liveBox.ChannelTreeModel != null && liveBox.IsPlaying)
                    {
                        SelectedChannelTreeModels.TryRemove(liveBox.ChannelTreeModel.ChannelId, out _);
                        liveBox.ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                        liveBox.ChannelTreeModel.IsChecked = false;
                        liveBox.ClearLiveBox();
                    }

                    var channel = selectedDvr.Channels[channelIndex];
                    channel.LiveStatus = LiveStatus.LIVE;
                    channel.IsChecked = true;
                    channel.IsEnable = true;
                    liveBox.ChannelTreeModel = channel;
                    SelectedChannelTreeModels.AddOrUpdate(channel.ChannelId, channel, (s, model) => channel);
                    logs.DvrIds.Add(liveBox.ChannelTreeModel.Tag.Dvr.Id);
                    logs.ChannelIds.Add(
                        $"{liveBox.ChannelTreeModel.Tag.Dvr.StationId}_{liveBox.ChannelTreeModel.Tag.Dvr.DvrNo}_{liveBox.ChannelTreeModel.Tag.ChannelNo}");
                    liveBox.RunEx();
                    ++channelIndex;
                }

                if (lastLiveBox != null)
                {
                    HandleSelectLiveBox(lastLiveBox.RowIndex, lastLiveBox.ColumnIndex);
                }

                LiveStreamFetching = false;
                openChannelByDoubleClick = false;
                MainWindow.Instance.SaveUserLayout(GetLayout());

            }
        }


        private void CamNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = CamNameTextBox.Text.Trim();
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void _searchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            Search();
        }

        public void Search()
        {
            Task.Run(() =>
            {
                if (SelectStation.SelectedValues.Count == 0)
                {
                    MainWindow.Notifier.ShowWarning("Vui lòng chọn ít nhất 1 kho");
                    return;
                }

                var isEmptySearchText = string.IsNullOrEmpty(_searchText);
                var unSignSearchText = Helpers.ConvertToUnSign(_searchText.ToLower().Trim());
                var selectedStations = SelectStation.SelectedValues;
                if (selectedStations.Count > 0)
                {
                    using var delayed = this.AllProvinceTreeModels.DelayNotifications();
                    selectedStations.ForEach(selectStation =>
                    {
                        var findedStation = MainWindow.ListStation.FirstOrDefault(x => x.id == selectStation.Value);
                        if (findedStation != null)
                        {
                            var findedProvince =
                                this.AllProvinceTreeModels.FirstOrDefault(
                                    x => x.ProvinceId == findedStation.province_id);
                            if (findedProvince != null)
                            {
                                var findedStationTreeModel =
                                    findedProvince.Stations.FirstOrDefault(st => st.StationId == findedStation.id);
                                // Tìm tên cam trong kho này
                                if (findedStationTreeModel != null)
                                {
                                    foreach (var dvr in findedStationTreeModel.Dvrs)
                                    {
                                        var isHas = false;
                                        foreach (var channel in dvr.Channels)
                                        {
                                            if (Helpers.ConvertToUnSign(channel.ChannelName.ToLower().Trim())
                                                    .Contains(unSignSearchText) || isEmptySearchText)
                                            {
                                                isHas = true;
                                                channel.IsVisible = true;
                                            }
                                            else
                                            {
                                                channel.IsVisible = false;
                                            }
                                        }

                                        dvr.IsExpanded = isEmptySearchText == false && isHas;
                                    }
                                }
                            }
                        }
                    });
                }
                else if (isEmptySearchText && selectedStations.Count == 0)
                {
                    using var delayed = this.AllProvinceTreeModels.DelayNotifications();
                    foreach (var liveProvinceTreeModel in this.AllProvinceTreeModels)
                    {
                        foreach (var stationTreeModel in liveProvinceTreeModel.Stations)
                        {
                            stationTreeModel.IsExpanded = false;
                            foreach (var dvrTreeModel in stationTreeModel.Dvrs)
                            {
                                dvrTreeModel.IsExpanded = false;
                                foreach (var channelTreeModel in dvrTreeModel.Channels)
                                {
                                    channelTreeModel.IsVisible = true;
                                }
                            }
                        }
                    }
                }
            });
        }

        /// <summary>
        /// Xử lý sự kiện khi user check vào ô checkbox của channel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleChannelCheckBoxEx_Checked(object sender, RoutedEventArgs e)
        {
            if (openChannelByDoubleClick) return;
            if (sender is CheckBox { DataContext: ChannelTreeModel channelTreeModel })
            {
                if (channelTreeModel.Dvr.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false)
                {
                    channelTreeModel.IsChecked = false;
                    return;
                }

                DoCheckedChannel(channelTreeModel);
            }

            // Task.Delay(10000).ContinueWith(t => { ReloadTreeView(); });
        }

        private void DoCheckedChannel(ChannelTreeModel channelTreeModel, BoxLayout boxLayout = null)
        {
            Dispatcher.Invoke(() =>
            {
                channelTreeModel.IsEnable = false;
                var freeLiveBox = AllLiveBox[currentSelectBoxIndex];
                if (freeLiveBox.FetchingVideo && boxLayout == null)
                {
                    // Thằng này đang được lấy video, ai cho mày lấy tiếp, phải biết đợi cho nó chạy xong chứ
                    MessageBox.Show("Đang lấy video livestream. Vui lòng thử lại sau.");
                    return;
                }

                if (boxLayout != null)
                {
                    freeLiveBox = AllLiveBox.FirstOrDefault(x =>
                        x.ColumnIndex == boxLayout.ColumnIndex && x.RowIndex == boxLayout.RowIndex);
                    if (freeLiveBox == null)
                        freeLiveBox = AllLiveBox[currentSelectBoxIndex];
                }

                var log =
                    $"{channelTreeModel.Tag.Dvr.Station.StationId}_{channelTreeModel.Tag.Dvr.DvrNo}_{channelTreeModel.ChannelNo}";
                var logs = new LogActionInfo()
                {
                    Version = MainWindow.AppVersion, Platform = "app_desktop", ChannelIds = new List<string>() { log },
                    DvrIds = new List<string>() { channelTreeModel.Tag.Dvr.Id }
                };
                // Đổi màu sang xanh để biết là đang bật livestream
                channelTreeModel.LiveStatus = LiveStatus.LIVE;
                // Add hoặc update channelTreeModel vào `SelectedChannelTreeModels`
                SelectedChannelTreeModels.AddOrUpdate(channelTreeModel.ChannelId, channelTreeModel,
                    (s, model) => channelTreeModel);

                // Nếu box được chọn đang có video được bật thì phải tắt đi để mở video cho channel mới
                if (freeLiveBox.IsPlaying)
                {
                    freeLiveBox.ClearLiveBox();
                }

                if (PendingBoxLayouts != null)
                {
                    var pendingLayout = PendingBoxLayouts.FirstOrDefault(x => x.Channel == channelTreeModel.ChannelId);
                    if (pendingLayout != null)
                    {
                        PendingBoxLayouts.Remove(pendingLayout);
                    }
                }

                freeLiveBox.ChannelTreeModel = channelTreeModel;
                freeLiveBox.RunEx();
                if (freeLiveBox.IsFull == false)
                {
                    // Move current selected live box sang ô tiếp theo
                    var currentIndex = AllLiveBox.FindIndex(x =>
                        x.RowIndex == freeLiveBox.RowIndex && x.ColumnIndex == freeLiveBox.ColumnIndex);
                    if (currentIndex < AllLiveBox.Count - 2)
                    {
                        currentIndex += 1;
                    }
                    else
                    {
                        currentIndex = AllLiveBox.Count - 1;
                    }

                    var nextLiveBox = AllLiveBox[currentIndex];
                    HandleSelectLiveBox(nextLiveBox.RowIndex, nextLiveBox.ColumnIndex);
                    MainWindow.Instance.SaveUserLayout(GetLayout());
                }
            });
        }

        /// <summary>
        /// Xử lý sự kiện khi user un-check vào ô checkbox của channel
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleChannelCheckBoxEx_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox { DataContext: ChannelTreeModel channelTreeModel, IsKeyboardFocusWithin: true })
            {
                var liveBox = AllLiveBox.FirstOrDefault(x =>
                    x.ChannelTreeModel != null && x.ChannelTreeModel.ChannelId == channelTreeModel.ChannelId);
                if (liveBox != null)
                {
                    // Có ô đang process channel này
                    // Nếu ô này đang lấy video thì không được làm gì cả
                    if (liveBox.IsFetching)
                    {
                        MainWindow.Notifier.ShowWarning("Đang chờ lấy video. Vui lòng thử lại");
                        return;
                    }

                    if (liveBox.IsFull)
                    {
                        liveBox.HandleDoubleClickScreen();
                    }

                    channelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                    liveBox.ClearLiveBox();
                    SelectedChannelTreeModels.TryRemove(channelTreeModel.ChannelId, out _);
                    MainWindow.Instance.SaveUserLayout(GetLayout());
                }
            }
        }


        private void GoFullScreenButton_Click(object sender, RoutedEventArgs e)
        {
            if (is_fullscreen) return;
            is_fullscreen = true;
            LiveScreenSearch.Visibility = Visibility.Hidden;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(0);
            Taskbar.Hide();
            Helpers.SetTimeOut(new Action(() =>
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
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
            LiveScreenSearch.Visibility = Visibility.Visible;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(400);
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

                    ListActiveLiveBox = AllLiveBox.FindAll(x => x.ChannelTreeModel != null);
                    LivePanel.Children.Clear();
                    LivePanel.RowDefinitions.Clear();
                    LivePanel.ColumnDefinitions.Clear();
                    ScreenPanel.Children.Remove(LivePanel);

                    currentSelectBoxIndex = 0;
                    AddLiveBoxesToLayout();
                    HandleSelectLiveBox(0, 0);
                    if (numberOfLiveBox >= 36 && SelectStreamTypeCbBox.SelectedIndex != 1)
                    {
                        var result = MessageBox.Show($"Xác nhận chuyển về luồng livestream chất lượng thấp ?",
                            "Đổi chất lượng video", MessageBoxButton.YesNo);
                        if (result == MessageBoxResult.Yes)
                        {
                            SelectStreamTypeCbBox.SelectedIndex = 1;
                        }
                    }

                    MainWindow.Instance.SaveUserLayout(GetLayout());
                }
            }
        }


        private void AddLiveBoxesToLayout()
        {
            ScreenPanel.Children.Remove(LivePanel);
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            LivePanel.Children.Clear();
            int numberOfColumn = 0;
            if (UserLayout != null && string.IsNullOrEmpty(UserLayout.Layout) == false)
            {
                layout_setting = UserLayout.Layout;
                if (layout_setting == "3x3")
                {
                    numberOfLiveBox = 9;
                    LayoutSetting.SelectedIndex = 0;
                }
                else if (layout_setting == "4x4")
                {
                    LayoutSetting.SelectedIndex = 1;
                    numberOfLiveBox = 16;
                }

                if (layout_setting == "6x6")
                {
                    LayoutSetting.SelectedIndex = 2;
                    numberOfLiveBox = 36;
                }

                if (layout_setting == "8x8")
                {
                    LayoutSetting.SelectedIndex = 3;
                    numberOfLiveBox = 64;
                }
            }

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
            var activeLiveBoxIndex = 0;
            for (int rowIndex = 0; rowIndex < numberOfColumn; rowIndex++)
            {
                for (int colIndex = 0; colIndex < numberOfColumn; colIndex++)
                {
                    var liveBox = new LiveBox();

                    if (activeLiveBoxIndex < ListActiveLiveBox.Count && ListActiveLiveBox.Count > 0)
                    {
                        liveBox = ListActiveLiveBox[activeLiveBoxIndex];
                        ++activeLiveBoxIndex;
                    }

                    liveBox.ColumnIndex = colIndex;
                    liveBox.RowIndex = rowIndex;
                    liveBox.BoxIndex = LivePanel.Children.Add(liveBox);

                    Grid.SetRow(liveBox, rowIndex);
                    Grid.SetColumn(liveBox, colIndex);
                    AllLiveBox.Add(liveBox);
                }
            }

            // Close video của các video active còn lại
            for (int i = activeLiveBoxIndex; i < ListActiveLiveBox.Count; i++)
            {
                ListActiveLiveBox[i].ClearLiveBox();
            }

            ListActiveLiveBox.Clear();
            ScreenPanel.Children.Add(LivePanel);
        }

        private void SelectChannelBtn_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (sender is Button { DataContext: ChannelTreeModel dataSource } buttonEl)
            {
                var menuItems = new List<MenuItem>();

                if (dataSource.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW) &&
                    dataSource.Tag.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                {
                    // TH: Đã có đủ trạng thái
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Xóa khỏi camera hành chính",
                        Tag = MenuItemAction.REMOVE_OVERVIEW
                    });
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Xóa khỏi camera thanh tra",
                        Tag = MenuItemAction.REMOVE_ACCOUNTING
                    });
                }
                else if (dataSource.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW) &&
                         !dataSource.Tag.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                {
                    // TH: Chỉ có cam hành chính
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Xóa khỏi camera hành chính",
                        Tag = MenuItemAction.REMOVE_OVERVIEW
                    });
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Thêm vào camera thanh tra",
                        Tag = MenuItemAction.ADD_ACCOUNTING
                    });
                }
                else if (!dataSource.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW) &&
                         dataSource.Tag.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                {
                    // TH: Chỉ có cam hành chính
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Thêm vào camera hành chính",
                        Tag = MenuItemAction.ADD_OVERVIEW
                    });
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Xóa khỏi camera thanh tra",
                        Tag = MenuItemAction.REMOVE_ACCOUNTING
                    });
                }
                else if (!dataSource.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW) &&
                         !dataSource.Tag.ChannelTypes.Contains(ChannelType.ACCOUNTING))
                {
                    // TH: Chỉ có cam hành chính
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Thêm vào camera hành chính",
                        Tag = MenuItemAction.ADD_OVERVIEW
                    });
                    menuItems.Add(new MenuItem()
                    {
                        Header = "Thêm vào camera thanh tra",
                        Tag = MenuItemAction.ADD_ACCOUNTING
                    });
                }

                menuItems.Insert(0, new MenuItem()
                {
                    Header = "Đổi tên cam",
                    Tag = MenuItemAction.CHANGE_TITLE
                });
                menuItems.Insert(1, new MenuItem()
                {
                    Header = "Gán tag",
                    Tag = MenuItemAction.ATTACH_TAG
                });

                menuItems.ForEach(x =>
                {
                    x.DataContext = dataSource;
                    x.Click += HandleDispatchActionChannel;
                });

                var cm = buttonEl.ContextMenu;
                if (cm != null)
                {
                    cm.ItemsSource = menuItems;
                    cm.PlacementTarget = buttonEl;
                    cm.IsOpen = true;
                }
            }
        }


        private void HandleDispatchActionChannel(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem { Tag: string action, DataContext: ChannelTreeModel channelTreeModel } item)
            {
                if (action == MenuItemAction.CHANGE_TITLE)
                {
                    MainWindow.changeChannelTitleModal.Show();
                    MainWindow.changeChannelTitleModal.HandleUpdateUi(channelTreeModel.Tag);
                    return;
                }
                else if (action == MenuItemAction.ATTACH_TAG)
                {
                    this.IsShowAreaStationTagChannel = true;
                    this.SelectedAreaStationChannel = channelTreeModel.ChannelName;
                    this._selectedAreaStationChannelModel = channelTreeModel;
                    GetAreaStationTags(channelTreeModel.Dvr.Tag.StationId.ToString()).ContinueWith(t =>
                    {
                        foreach (var areaStationTagViewModel in this.AreaStationTagDatasource)
                        {
                            areaStationTagViewModel.IsSelected = channelTreeModel.StationAreaTagChannelDto is
                            {
                                AreaTagIds: not null
                            } && channelTreeModel.StationAreaTagChannelDto
                                .AreaTagIds.FirstOrDefault(x =>
                                    x.Id == areaStationTagViewModel.Id) != null;
                        }
                    });
                    
                    return;
                }

                var channelType =
                    (action == MenuItemAction.ADD_ACCOUNTING || action == MenuItemAction.REMOVE_ACCOUNTING) ? 2 : 1;
                HandleChangeChannelStatus(channelTreeModel, channelType);
            }
        }

        public async void HandleChangeChannelStatus(ChannelTreeModel channel, int channelType)
        {
            try
            {
                var result =
                    await MainWindow.Instance.CameraService.ChangeChannelStatus(channel.ChannelId, channelType);
                if (result is { Success: true, Data: { } })
                {
                    channel.Tag.ChannelTypes = result.Data.ChannelTypes;
                    channel.IsAdmin =
                        channel.Tag.ChannelTypes.Contains(ChannelType.OVERVIEW);
                    channel.IsInspector =
                        channel.Tag.ChannelTypes.Contains(ChannelType.ACCOUNTING);
                }
                else
                {
                    MessageBox.Show(result.Message, "Thông báo");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Có lỗi xảy ra. Vui lòng thử lại sau.");
            }
        }

        public void CloseAllLiveStreamVideo(LiveBox liveBox)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Xác nhận tắt tất cả các Video LiveStream đang xem ?",
                "", MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                var delay = 0;
                if (liveBox.IsFull)
                {
                    liveBox.HandleDoubleClickScreen();
                    delay = 200;
                }

                currentSelectBoxIndex = 0;
                Task.Delay(delay).ContinueWith(t => { ResetAllSelectedChannel(); });
                HandleSelectLiveBox(0, 0);
            }
        }

        public void CloseAllVideos()
        {
            var fullScreenLiveBox = AllLiveBox.FirstOrDefault(x => x.IsPlaying && x.IsFull);
            var delay = 0;
            if (fullScreenLiveBox != null)
            {
                fullScreenLiveBox.HandleDoubleClickScreen();
                delay = 200;
            }

            currentSelectBoxIndex = 0;
            Task.Delay(delay).ContinueWith(t => { ResetAllSelectedChannel(); });
            HandleSelectLiveBox(0, 0);
        }

        public void ResetAllSelectedChannel()
        {
            AllLiveBox.ForEach(liveBox =>
            {
                if (liveBox.ChannelTreeModel != null && liveBox.IsPlaying)
                {
                    liveBox.ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                    liveBox.ChannelTreeModel.IsChecked = false;
                    liveBox.ClearLiveBox();
                }
            });
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            AddLiveBoxesToLayout();
            HandleSelectLiveBox(0, 0);
            FormLoaded = true;


            SelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            SelectStation.SelectContentPlaceHolderTip = "kho";
            if (MainWindow.DefaultUserStation != null && MainWindow.DefaultUserStation.id != "4558")
            {
                SelectStation.SelectedValues = new List<DataSourceItemModel>
                {
                    new()
                    {
                        IsSelected = true, Label = MainWindow.DefaultUserStation.name,
                        Value = MainWindow.DefaultUserStation.id
                    }
                };
            }

            SelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(
                MainWindow.ListStation.Select(x => new DataSourceItemModel
                    { Label = x.name, Value = x.id, IsSelected = false }));
            Task.Delay(100).ContinueWith(t =>
            {
                Dispatcher.BeginInvoke((Action)(() => { SelectStation.SetSelectedContent(); }));
            });

            if (MainWindow.Instance.ListUserProvince != null)
            {
                using var delayed = this.AllProvinceTreeModels.DelayNotifications();
                MainWindow.Instance.ListUserProvince.ForEach(province =>
                {
                    var provinceTreeModel = new ProvinceTreeModel()
                    {
                        ProvinceId = province.ProvinceId.ToString(),
                        ProvinceName = province.ProvinceName,
                        NoOfStation = province.NoOfStation,
                        IsExpanded = false,
                        Stations = new ObservableCollectionEx<StationTreeModel>()
                    };
                    this.AllProvinceTreeModels.Add(provinceTreeModel);
                });
            }

            if (UserLayout == null)
            {
                MainWindow.Instance.SaveUserLayout(GetLayout());
            }
            else
            {
                Task.Delay(500).ContinueWith(t =>
                {
                    Dispatcher.BeginInvoke((Action)(() =>
                    {
                        if (UserLayout.FilterStations == null)
                            UserLayout.FilterStations = new List<string>();
                        if (UserLayout.Boxes != null)
                        {
                            var boxStations = UserLayout.Boxes.Select(x => x.Station);
                            foreach (var boxStation in boxStations)
                            {
                                if (UserLayout.FilterStations.Contains(boxStation) == false)
                                {
                                    UserLayout.FilterStations.Add(boxStation);
                                }
                            }
                        }

                        SelectStation.SetDefaultSelect(UserLayout.FilterStations);
                        PendingBoxLayouts = UserLayout.Boxes;
                        UserLayout = null;
                    }));
                });
            }
        }

        public void LoadBookMark()
        {
            Dispatcher.Invoke((Action)(() =>
            {
                layout_setting = BookMark.Layout;
                if (layout_setting == "3x3")
                {
                    LayoutSetting.SelectedIndex = 0;
                    numberOfLiveBox = 9;
                }
                else if (layout_setting == "4x4")
                {
                    LayoutSetting.SelectedIndex = 1;
                    numberOfLiveBox = 16;
                }

                if (layout_setting == "6x6")
                {
                    LayoutSetting.SelectedIndex = 2;
                    numberOfLiveBox = 36;
                }

                if (layout_setting == "8x8")
                {
                    LayoutSetting.SelectedIndex = 3;
                    numberOfLiveBox = 64;
                }

                ListActiveLiveBox = AllLiveBox.FindAll(x => x.ChannelTreeModel != null);
                LivePanel.Children.Clear();
                LivePanel.RowDefinitions.Clear();
                LivePanel.ColumnDefinitions.Clear();
                ScreenPanel.Children.Remove(LivePanel);

                currentSelectBoxIndex = 0;
                AddLiveBoxesToLayout();
                HandleSelectLiveBox(0, 0);
                if (BookMark.FilterStations == null)
                    BookMark.FilterStations = new List<string>();
                SelectStation.ExecuteClearAll();
                SelectStation.SetDefaultSelect(BookMark.FilterStations);
                PendingBoxLayouts = BookMark.Boxes.Select(x => x).ToList();
                ReloadTreeView();
            }));
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            ResetPage();
        }

        public void ResetPage()
        {
            // ResetAllSelectedChannel();
            LivePanel.Children.Clear();
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            ScreenPanel.Children.Remove(LivePanel);
            MainWindow.Instance.CheckTabExitWheUnloaded(Constants.LIVESTREAM_TAB_PAGE);
        }

        private void SelectStreamTypeCbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FormLoaded)
            {
                var selectedStreamType = (ComboBoxItem)SelectStreamTypeCbBox.SelectedItem;
                if (live_stream_type == selectedStreamType.Content.ToString()) return;
                if (LiveStreamFetching)
                {
                    if (selectedStreamType.Content.ToString() == "Cao")
                    {
                        SelectStreamTypeCbBox.SelectedIndex = 1;
                    }
                    else
                    {
                        SelectStreamTypeCbBox.SelectedIndex = 2;
                    }

                    MainWindow.Notifier.ShowWarning("Đang lấy video livestream. Vui lòng thử lại sau.");
                    return;
                }


                if (selectedStreamType != null)
                {
                    if (selectedStreamType.Content.ToString() == live_stream_type) return;
                    live_stream_type = selectedStreamType.Content.ToString();
                    var type = NetSDKCS.EM_RealPlayType.Realplay_0;
                    if (live_stream_type == "Cao")
                    {
                        type = NetSDKCS.EM_RealPlayType.Realplay_0;
                    }
                    else
                    {
                        type = NetSDKCS.EM_RealPlayType.Realplay_1;
                    }

                    SelectStreamTypeCbBox.IsEnabled = false;
                    SelectStreamTypeCbBox.ToolTip = "Đang lấy video live stream. Vui lòng đợi.";
                    HandleSelectLiveBox(0, 0);
                    IsChangingStreamType = true;
                    var listTask = new List<Task>();
                    AllLiveBox.ForEach(liveBox =>
                    {
                        liveBox.Type = type;
                        if (liveBox.ChannelTreeModel != null)
                        {
                            liveBox.RunEx();
                        }
                    });
                    IsChangingStreamType = false;
                    Dispatcher.Invoke(() =>
                    {
                        SelectStreamTypeCbBox.IsEnabled = true;
                        SelectStreamTypeCbBox.ToolTip = "Chọn chất lượng thấp cho thiết bị cấu hình thấp";
                    });
                }
            }
        }

        private void SelectStation_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            // DoSearch();
        }

        private void TabRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (FormLoaded == false) return;
            if (sender is RadioButton radioButton)
            {
                var content = radioButton.Content.ToString();
                if (content == "Tất cả Camera")
                {
                    tabKey = "all";
                    SelectStation.IsEnabled = true;
                    CollapseButton.IsEnabled = true;
                    ExpandButton.IsEnabled = true;
                    ListDvrTreeView.Visibility = Visibility.Visible;
                    ListAdminDvrTreeView.Visibility = Visibility.Collapsed;
                    ListInspectorDvrTreeView.Visibility = Visibility.Collapsed;
                }
                else if (content == "Hành chính")
                {
                    tabKey = "admin";
                    SelectStation.IsEnabled = false;
                    CollapseButton.IsEnabled = false;
                    ExpandButton.IsEnabled = false;
                    CamNameTextBox.IsEnabled = true;
                    ListDvrTreeView.Visibility = Visibility.Collapsed;
                    ListAdminDvrTreeView.Visibility = Visibility.Visible;
                    ListInspectorDvrTreeView.Visibility = Visibility.Collapsed;
                }
                else if (content == "Thanh tra")
                {
                    tabKey = "inspector";
                    SelectStation.IsEnabled = false;
                    CollapseButton.IsEnabled = false;
                    ExpandButton.IsEnabled = false;
                    CamNameTextBox.IsEnabled = true;
                    ListDvrTreeView.Visibility = Visibility.Collapsed;
                    ListAdminDvrTreeView.Visibility = Visibility.Collapsed;
                    ListInspectorDvrTreeView.Visibility = Visibility.Visible;
                }

                if (FormLoaded)
                {
                    ReloadTreeView();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private long _expandedStamp = 0;

        /// <summary>
        /// Sự kiên TreeViewItem Expanded
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void LiveTreeViewItem_OnExpanded(object sender, RoutedEventArgs e)
        {
            // if (_expandedStamp > MainWindow.CTimer.ElapsedMilliseconds) return;
            // _expandedStamp = MainWindow.CTimer.ElapsedMilliseconds + 300;
            if (sender is TreeViewItem { DataContext: ProvinceTreeModel provinceTreeModel })
            {
                // Nếu expand tỉnh thì call api lấy danh sách kho trong tỉnh
                int channelType = 0;
                if (tabKey == "inspector")
                {
                    channelType = 2;
                }
                else if (tabKey == "admin")
                {
                    channelType = 1;
                }

                var res = await MainWindow.Instance.CameraService.GetListStationInProvince(provinceTreeModel.ProvinceId,
                    channelType);
                if (res is { Success: true })
                {
                    var listStationInProvince = res.Data;
                    if (listStationInProvince != null)
                    {
                        var delayed = provinceTreeModel.Stations.DelayNotifications();
                        listStationInProvince.ForEach(station =>
                        {
                            var findedStationTreeModel =
                                provinceTreeModel.Stations.FirstOrDefault(x =>
                                    x.StationId == station.StationId.ToString());
                            // Nếu đang có chọn search kho thì expand những kho đang chọn
                            var selectedStations = SelectStation.SelectedValues;
                            var isVisible = selectedStations.FindIndex(x => x.Value == station.StationId.ToString()) >
                                            -1;

                            var isSearchAll = selectedStations.Count == 0;

                            if (findedStationTreeModel != null)
                            {
                                findedStationTreeModel.StationName = station.StationName;
                                findedStationTreeModel.StationId = station.StationId.ToString();
                                findedStationTreeModel.NoOfDvr = station.NoOfDvr;
                                findedStationTreeModel.IsExpanded = findedStationTreeModel.IsExpanded == false
                                    ? isVisible
                                    : findedStationTreeModel.IsExpanded;
                                if (isSearchAll)
                                {
                                    findedStationTreeModel.IsVisible = true;
                                }
                                else
                                {
                                    if (isVisible)
                                    {
                                        findedStationTreeModel.IsVisible = true;
                                        findedStationTreeModel.IsExpanded = true;
                                    }
                                    else
                                    {
                                        findedStationTreeModel.IsVisible = false;
                                        findedStationTreeModel.IsExpanded = false;
                                    }
                                }
                            }
                            else
                            {
                                var stationTreeModel = new StationTreeModel()
                                {
                                    StationName = station.StationName,
                                    StationId = station.StationId.ToString(),
                                    IsVisible = isVisible,
                                    IsExpanded = false,
                                    NoOfDvr = station.NoOfDvr,
                                    Tag = station,
                                    Dvrs = new ObservableCollectionEx<DvrTreeModel>()
                                };
                                if (isSearchAll)
                                {
                                    stationTreeModel.IsVisible = true;
                                }
                                else
                                {
                                    if (isVisible)
                                    {
                                        stationTreeModel.IsExpanded = true;
                                    }
                                    else
                                    {
                                        stationTreeModel.IsVisible = false;
                                        stationTreeModel.IsExpanded = false;
                                    }
                                }

                                provinceTreeModel.Stations.Add(stationTreeModel);
                            }
                        });
                        delayed.Dispose();
                    }
                }
            }
            else if (sender is TreeViewItem { DataContext: StationTreeModel stationTreeModel })
            {
                // Nếu expand kho thì call api lấy danh sách dvr trong kho
                int channelType = 0;
                if (tabKey == "inspector")
                {
                    channelType = 2;
                }
                else if (tabKey == "admin")
                {
                    channelType = 1;
                }

                var stationAreaTagsInStationResult = await MainWindow.Instance.CameraService.GetStationAreaTagsInStation(stationTreeModel.StationId);
                var areaTags = new List<StationAreaTagChannelDto>();
                if (stationAreaTagsInStationResult is { Success: true })
                {
                    areaTags = stationAreaTagsInStationResult.Data;
                }

                var res = await MainWindow.Instance.CameraService.GetListDvrInStation(stationTreeModel.StationId,
                    channelType);
                if (res is { Success: true })
                {
                    var listDvrInStation = res.Data;
                    if (listDvrInStation != null)
                    {
                        var listChannelLayout = new List<ChannelTreeModel>();
                        using var delayed = stationTreeModel.Dvrs.DelayNotifications();
                        // Remove những trong list cũ có nhưng list api trả về không có
                        // Lấy những thằng cần remove
                        var removeDvrs = stationTreeModel.Dvrs.Where(dvrTreeModel =>
                                listDvrInStation.FirstOrDefault(x => x.Id.ToString() == dvrTreeModel.DvrId) == null)
                            .ToList();
                        removeDvrs.ForEach(rv => stationTreeModel.Dvrs.Remove(rv));
                        listDvrInStation.ForEach(dvr =>
                        {
                            dvr.Station = stationTreeModel.Tag;
                            var statusMessage = Helpers.GetDvrStatus(dvr.Status);
                            var lastOnlineTime = "";
                            if (dvr.LatestOnline != null)
                            {
                                lastOnlineTime = Helpers.GetLastOnlineStr(dvr.LatestOnline.Value);
                            }

                            var dvrDisplayName = $"{dvr.DvrName} [{dvr.Channels.Count}] / {statusMessage}";
                            if (string.IsNullOrEmpty(lastOnlineTime) == false)
                            {
                                dvrDisplayName += lastOnlineTime;
                            }

                            var findedDvrTreeModel =
                                stationTreeModel.Dvrs.FirstOrDefault(x => x.DvrId == dvr.Id.ToString());
                            if (findedDvrTreeModel != null)
                            {
                                findedDvrTreeModel.DvrName = dvrDisplayName;
                                findedDvrTreeModel.DvrId = dvr.Id;
                                findedDvrTreeModel.NoOfChannel = dvr.NoOfChannel;
                                findedDvrTreeModel.Tag = dvr;
                                // Remove những channel trong list cũ có nhưng list api trả về không có
                                // Lấy những thằng cần remove
                                var removeChannels = findedDvrTreeModel.Channels.Where(channelTreeModel =>
                                    dvr.Channels.FirstOrDefault(x => x.Id.ToString() == channelTreeModel.ChannelId) ==
                                    null).ToList();
                                removeChannels.ForEach(rv => findedDvrTreeModel.Channels.Remove(rv));
                                foreach (var channel in dvr.Channels)
                                {
                                    var findedChannelTreeModel =
                                        findedDvrTreeModel.Channels.FirstOrDefault(x =>
                                            x.ChannelId == channel.Id.ToString());
                                    if (findedChannelTreeModel != null)
                                    {
                                        channel.Dvr = dvr;
                                        findedChannelTreeModel.Dvr = findedDvrTreeModel;
                                        findedChannelTreeModel.ChannelName = channel.ChannelName;
                                        findedChannelTreeModel.Status = channel.Status;
                                        findedChannelTreeModel.CameraStatus =
                                            channel.Status == 1 ? "VideoSolid" : "BanSolid";
                                        findedChannelTreeModel.IsAdmin =
                                            channel.ChannelTypes.Contains(ChannelType.OVERVIEW);
                                        findedChannelTreeModel.IsInspector =
                                            channel.ChannelTypes.Contains(ChannelType.ACCOUNTING);
                                        findedChannelTreeModel.Description =
                                            channel.Status == 1 ? "Đang online" : "Đang offline";
                                        findedChannelTreeModel.Tag = channel;
                                        // lock = 0 -> enable
                                        if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                                        {
                                            findedChannelTreeModel.IsEnable = true;
                                        }
                                        else
                                        {
                                            findedChannelTreeModel.IsEnable = dvr.LockFlg == 0 ? true : false;
                                            if (dvr.LockFlg == 1)
                                            {
                                                findedChannelTreeModel.ChannelNameForeGround =
                                                    Helpers.HexToSolidColor("#a9a9a9");
                                                findedDvrTreeModel.ChannelNameForeGround =
                                                    Helpers.HexToSolidColor("#a9a9a9");
                                            }
                                            else
                                            {
                                                findedChannelTreeModel.ChannelNameForeGround =
                                                    Helpers.HexToSolidColor("#000000");
                                                findedDvrTreeModel.ChannelNameForeGround =
                                                    Helpers.HexToSolidColor("#000000");
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                findedDvrTreeModel = new DvrTreeModel()
                                {
                                    DvrName = dvrDisplayName,
                                    DvrId = dvr.Id.ToString(),
                                    IsExpanded = false,
                                    NoOfChannel = dvr.NoOfChannel,
                                    Status = dvr.Status.ToString(),
                                    Tag = dvr,
                                    Channels = new ObservableCollectionEx<ChannelTreeModel>()
                                };
                                using var channelDelayed = findedDvrTreeModel.Channels.DelayNotifications();
                                foreach (var channel in dvr.Channels)
                                {
                                    channel.Dvr = dvr;
                                    var channelTreeModel = new ChannelTreeModel()
                                    {
                                        IsChecked = false,
                                        ChannelId = channel.Id,
                                        ChannelName = channel.ChannelName,
                                        Status = channel.Status,
                                        CameraStatus = channel.Status == 1 ? "VideoSolid" : "BanSolid",
                                        IsAdmin = channel.ChannelTypes.Contains(ChannelType.OVERVIEW),
                                        IsInspector = channel.ChannelTypes.Contains(ChannelType.ACCOUNTING),
                                        Description = channel.Status == 1 ? "Đang online" : "Đang offline",
                                        IsTabStop = true,
                                        ChannelNo = channel.ChannelNo,
                                        IsEnable = dvr.LockFlg == 0,
                                        Tag = channel,
                                        Dvr = findedDvrTreeModel
                                    };
                                    channelTreeModel.StationAreaTagChannelDto =
                                        areaTags.FirstOrDefault(x => x.ChannelId == channelTreeModel.ChannelId);
                                    findedDvrTreeModel.Channels.Add(channelTreeModel);
                                    if (PendingBoxLayouts != null &&
                                        PendingBoxLayouts.Any(x => x.Channel == channelTreeModel.ChannelId))
                                    {
                                        listChannelLayout.Add(channelTreeModel);
                                    }
                                }

                                stationTreeModel.Dvrs.Add(findedDvrTreeModel);
                            }

                            // Nếu dvr đang bị khóa
                            findedDvrTreeModel.IsLockKind = dvr.LockFlg == 1
                                ? PackIconMaterialDesignKind.Lock
                                : PackIconMaterialDesignKind.LockOpen;
                            findedDvrTreeModel.IsLock = dvr.LockFlg == 1;
                            if (MainWindow.Instance.IsSuperAdmin == false && MainWindow.Instance.IsBod == false)
                            {
                                findedDvrTreeModel.ChannelNameForeGround = dvr.LockFlg == 1
                                    ? Helpers.HexToSolidColor("#a9a9a9")
                                    : Helpers.HexToSolidColor("#000000");
                            }

                            // Nếu dvr đang bị khóa
                            findedDvrTreeModel.IsLockKind = dvr.LockFlg == 1
                                ? PackIconMaterialDesignKind.Lock
                                : PackIconMaterialDesignKind.LockOpen;
                            findedDvrTreeModel.IsLock = dvr.LockFlg == 1;
                        });
                        if (PendingBoxLayouts is { Count: > 0 })
                        {
                            var list = PendingBoxLayouts.Select(x => new BoxLayout()
                            {
                                Dvr = x.Dvr,
                                Channel = x.Channel,
                                ColumnIndex = x.ColumnIndex,
                                RowIndex = x.RowIndex,
                                SelectedDateTime = x.SelectedDateTime,
                                Station = x.Station
                            }).ToList();
                            foreach (var pendingBoxLayout in list)
                            {
                                var channelTreeModel =
                                    listChannelLayout.FirstOrDefault(x => x.ChannelId == pendingBoxLayout.Channel);
                                if (channelTreeModel != null)
                                {
                                    channelTreeModel.IsChecked = true;
                                    DoCheckedChannel(channelTreeModel, pendingBoxLayout);
                                }
                            }
                        }
                    }
                }

                
            }
        }


        private void SelectStation_OnOnCheckedChange(object sender, RoutedEventArgs e)
        {
            DoSearchEx();
        }

        public void DoSearchEx()
        {
            Dispatcher.Invoke(() =>
            {
                // Chỉ lấy những tỉnh cho những kho đã chọn
                // Nếu không chọn kho nào thì lấy tất cả các tỉnh
                var selectedStations = SelectStation.SelectedValues;
                if (selectedStations.Count > 0)
                {
                    var listSelectedProvince = new List<string>();
                    selectedStations.ForEach(selectStation =>
                    {
                        var findedStation = MainWindow.ListStation.FirstOrDefault(x => x.id == selectStation.Value);
                        if (findedStation != null)
                        {
                            var findedProvince =
                                this.AllProvinceTreeModels.FirstOrDefault(
                                    x => x.ProvinceId == findedStation.province_id);
                            if (findedProvince != null)
                            {
                                listSelectedProvince.Add(findedProvince.ProvinceId);
                            }
                        }
                    });
                    if (listSelectedProvince.Count > 0)
                    {
                        using var delayed = AllProvinceTreeModels.DelayNotifications();
                        foreach (var provinceTreeModel in this.AllProvinceTreeModels)
                        {
                            if (listSelectedProvince.Contains(provinceTreeModel.ProvinceId))
                            {
                                provinceTreeModel.IsVisible = true;
                                provinceTreeModel.IsExpanded = false;
                                provinceTreeModel.IsExpanded = true;
                            }
                            else
                            {
                                provinceTreeModel.IsVisible = false;
                            }
                        }
                    }
                }
                else
                {
                    using var delayed = AllProvinceTreeModels.DelayNotifications();
                    foreach (var provinceTreeModel in this.AllProvinceTreeModels)
                    {
                        provinceTreeModel.IsVisible = true;
                        foreach (var stationTreeModel in provinceTreeModel.Stations)
                        {
                            stationTreeModel.IsVisible = true;
                        }
                    }
                }
            });


            MainWindow.Instance.SaveUserLayout(GetLayout());
        }


        private async void LockFlagBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: DvrTreeModel dvrTreeModel })
            {
                if (MainWindow.Instance.IsSuperAdmin == false && MainWindow.Instance.IsBod == false)
                {
                    // Hiện thông báo : bạn không có quyền mở khóa
                    MessageBox.Show("Bạn không có quyền khoá/mở khóa!");
                    return;
                }

                var setLock = !dvrTreeModel.IsLock;
                var lockText = setLock ? "khóa đầu thu" : "mở khóa";
                var confirmDialogResult = System.Windows.Forms.MessageBox.Show(
                    $"Bạn có chắc muốn thực hiện {lockText}?", "CẢNH BÁO", (MessageBoxButtons)MessageBoxButton.YesNo,
                    MessageBoxIcon.Question);
                if (confirmDialogResult == DialogResult.Yes)
                {
                    var response =
                        await MainWindow.Instance.CameraService.ChangeDvrLockStatus(dvrTreeModel.DvrId, setLock);
                    if (response is { Success: true })
                    {
                        if (setLock == false)
                        {
                            dvrTreeModel.IsLock = false;
                            dvrTreeModel.IsLockKind = PackIconMaterialDesignKind.LockOpen;
                            MessageBox.Show("Mở khoá đầu thu thành công !");
                        }
                        else
                        {
                            dvrTreeModel.IsLock = true;
                            dvrTreeModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                            MessageBox.Show("Khoá đầu thu thành công !");
                        }
                    }
                }
            }
        }

        public UserLayout GetLayout()
        {
            var layout = new UserLayout
            {
                Screen = "LiveStreamPage",
                Layout = layout_setting,
                Tab = "all"
            };
            var selectedStations = SelectStation.SelectedValues;
            if (selectedStations.Count == 0)
                layout.FilterStations = new List<string>();
            else
            {
                layout.FilterStations = selectedStations.Select(x => x.Value).ToList();
            }

            layout.Boxes = new List<BoxLayout>();
            foreach (var liveBox in AllLiveBox)
            {
                if (liveBox.ChannelTreeModel == null) continue;
                layout.Boxes.Add(new BoxLayout()
                {
                    RowIndex = liveBox.RowIndex,
                    ColumnIndex = liveBox.ColumnIndex,
                    Station = liveBox.ChannelTreeModel.Tag.Dvr.StationId.ToString(),
                    Dvr = liveBox.ChannelTreeModel.Tag.DvrId,
                    Channel = liveBox.ChannelTreeModel.ChannelId
                });
                if (layout.FilterStations.Contains(liveBox.ChannelTreeModel.Tag.Dvr.StationId.ToString()) == false)
                {
                    layout.FilterStations.Add(liveBox.ChannelTreeModel.Tag.Dvr.StationId.ToString());
                }
            }

            return layout;
        }

        private async void ShowTagModal_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: StationTreeModel item })
            {
                IsShowAreaStationTag = true;
                _selectedAreaStationId = item.StationId;
                SelectedAreaStation = item.StationName;
                GetAreaStationTags(_selectedAreaStationId);
            }
        }

        private void AreaStationTagModalBackDrop_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            IsShowAreaStationTag = false;
        } 
        private void AreaStationTagChannelModalBackDrop_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            IsShowAreaStationTagChannel = false;
        }

        private async void AddAreaStationTag_OnClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(InputAreaStationTag))
            {
                MainWindow.Notifier.ShowWarning("Tên thẻ không được để trống");
                return;
            }

            var result =
                await MainWindow.Instance.CameraService.AddStationAreaTag(_selectedAreaStationId, InputAreaStationTag);
            if (result is { Success: true })
            {
                InputAreaStationTag = string.Empty;
                GetAreaStationTags(_selectedAreaStationId);
            }
            else
            {
                MainWindow.Notifier.ShowError($"Có lỗi khi thêm tag.{result.Message}");
            }
        }

        private async Task GetAreaStationTags(string stationId)
        {
            this.AreaStationTagDatasource.Clear();
            var result = await MainWindow.Instance.CameraService.GetStationAreaTags(stationId);
            if (result is { Success: true, Data: { } })
            {
                this.AreaStationTagDatasource = new ObservableCollectionEx<AreaStationTagViewModel>(result.Data.Select(
                    x => new AreaStationTagViewModel()
                    {
                        Id = x.Id,
                        Name = x.Name,
                    }));
            }
        }

        private async void RemoveAreaStationTagButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: AreaStationTagViewModel item })
            {
                var result = await MainWindow.Instance.CameraService.RemoveStationAreaTag(item.Id);
                if (result is { Success: true })
                {
                    GetAreaStationTags(_selectedAreaStationId);
                }
                else
                {
                    MainWindow.Notifier.ShowError($"Có lỗi khi xóa tag.{result.Message}");
                }
            }
        }

        private async void EditAreaStationTagButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: AreaStationTagViewModel item })
            {
                var result = await MainWindow.Instance.CameraService.UpdateStationAreaTags(item.Id, item.Name);
                if (result is { Success: true })
                {
                    GetAreaStationTags(_selectedAreaStationId);
                }
                else
                {
                    MainWindow.Notifier.ShowError($"Có lỗi khi sửa tag.{result.Message}");
                }
            }
        }

        private void CloseAreaStationTagModal_OnClick(object sender, RoutedEventArgs e)
        {
            _selectedAreaStationId = string.Empty;
            _selectedAreaStation = string.Empty;
            InputAreaStationTag = string.Empty;
            IsShowAreaStationTag = false;
        }
        private void CloseAreaStationTagChannelModal_OnClick(object sender, RoutedEventArgs e)
        {
            IsShowAreaStationTagChannel = false;
        }

        private async void AttachChannelAreaTag_OnClick(object sender, RoutedEventArgs e)
        {
            var selectedTag = this.AreaStationTagDatasource.Where(x => x.IsSelected).ToList();
            var result = await MainWindow.Instance.CameraService.AddStationAreaTagToChannel(_selectedAreaStationChannelModel.ChannelId, selectedTag.Select(x => x.Id).ToList());
            if (result is { Success: true })
            {
                _selectedAreaStationChannelModel.StationAreaTagChannelDto = new StationAreaTagChannelDto()
                {
                    ChannelId = _selectedAreaStationChannelModel.ChannelId,
                    AreaTagIds = selectedTag.Select(x => new StationAreaTagChannelAreaTag()
                    {
                        Name = x.Name,
                        Id = x.Id
                    }).ToList()
                };
                MainWindow.Notifier.ShowSuccess($"Thêm tag vào channel thành công");
                IsShowAreaStationTagChannel = false;
            }
            else
            {
                MainWindow.Notifier.ShowError($"Có lỗi khi thêm tag vào channel.{result.Message}");
            }
        }

        private void ChannelEditTag_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border { DataContext: ChannelTreeModel channelTreeModel })
            {
                this.IsShowAreaStationTagChannel = true;
                this.SelectedAreaStationChannel = channelTreeModel.ChannelName;
                this._selectedAreaStationChannelModel = channelTreeModel;
                GetAreaStationTags(channelTreeModel.Dvr.Tag.StationId.ToString()).ContinueWith(t =>
                {
                    foreach (var areaStationTagViewModel in this.AreaStationTagDatasource)
                    {
                        areaStationTagViewModel.IsSelected = channelTreeModel.StationAreaTagChannelDto is
                        {
                            AreaTagIds: not null
                        } && channelTreeModel.StationAreaTagChannelDto
                            .AreaTagIds.FirstOrDefault(x =>
                                x.Id == areaStationTagViewModel.Id) != null;
                    }
                });
            }
        }
    }
}