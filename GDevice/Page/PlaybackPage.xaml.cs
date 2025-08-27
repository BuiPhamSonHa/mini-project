using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Core;
using MahApps.Metro.IconPacks;
using NetSDKCS;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
using ToastNotifications.Messages;
using static GDevice.Common.Utils.Constants;
using Application = System.Windows.Application;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MenuItem = System.Windows.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using RadioButton = System.Windows.Controls.RadioButton;
using Timer = System.Timers.Timer;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for PlaybackPage.xaml
    /// </summary>
    public partial class PlaybackPage : INotifyPropertyChanged
    {
        public static PlaybackPage Instance;

        public static List<ChannelModel> SelectedChannels = new List<ChannelModel>();
        public int currentSelectBoxIndex = 0;
        public bool openChannelByDoubleClick = false;


        public List<PlaybackBox> AllPlaybackBox = new List<PlaybackBox>();
        public List<PlaybackBox> ListActivePlaybackBox = new List<PlaybackBox>();
        public List<PlaybackBoxInfo> PlaybackBoxes = new List<PlaybackBoxInfo>();

        private Timer _killSessionCheckTimer;
        public bool is_fullscreen = false;

        private string _searchText;
        private DispatcherTimer _searchTimer;
        private System.Timers.Timer todayGuard_timer = new System.Timers.Timer();
        public PlaybackBox CurrentSelectedPlaybackBox;
        public bool isPause = false;

        public string layout_playback_setting = "2x2";

        public int numberOfPlaybackBox = 4;

        private float m_CurrentSpeed = 1;
        private PlayBackType m_type = PlayBackType.Normal;
        private int m_times = 0;

        private bool FormLoaded = false;
        public static UserLayout UserLayout { get; set; }
        public static List<BoxLayout> PendingBoxLayouts { get; set; }

        public List<Task> dragTasks = new List<Task>();

        public string tabKey = "all";
        readonly DownloadVideoModal _downloadVideoModal = new DownloadVideoModal();

        public Line TodayGuard;
        public Canvas TrackCanvas;

        public bool isSync = false;

        public ConcurrentDictionary<string, ChannelTreeModel> SelectedChannelTreeModels = new();

        private ObservableCollectionEx<ProvinceTreeModel> _allProvinceTreeModels = new();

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

        private readonly System.Windows.Media.Brush _selectedLiveBoxBorderBrush = Helpers.HexToSolidColor("#c00");

        private readonly System.Windows.Media.Brush
            _unSelectedLiveBoxBorderBrush = Helpers.HexToSolidColor("#FF707070");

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

        public PlaybackPage()
        {
            InitializeComponent();
            DataContext = this;
            Instance = this;
            todayGuard_timer.Interval = 3000;
            todayGuard_timer.Elapsed += new System.Timers.ElapsedEventHandler(todayGuard_timer_Elapsed);
            _searchTimer = new();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(200);
            _searchTimer.Tick += _searchTimer_Tick;

            _killSessionCheckTimer = new();
            _killSessionCheckTimer.Interval = 1000;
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
                var playedBoxes = AllPlaybackBox.Where(x =>
                    x.ChannelTreeModel != null && x.ChannelTreeModel.Tag != null &&
                    string.IsNullOrEmpty(x.ChannelTreeModel.Tag.DvrId) == false);
                var listDvr = playedBoxes
                    .Select(x => x.ChannelTreeModel.Tag.DvrId).Distinct().ToList();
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
                                var errorMessage = "Đầu thu này đang bị khóa.Vui lòng thử lại sau";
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
                                                errorMessage =
                                                    "Đầu thu này đang bị khóa theo khung giờ.Vui lòng thử lại sau";
                                                break;
                                            }
                                        }
                                    }

                                    if (isLock)
                                    {
                                        Dispatcher.Invoke(() =>
                                        {
                                            playedBox.SetPlaying(false);
                                            playedBox.HandleStop();
                                            playedBox.IsError = true;
                                            playedBox.SetErrorMessage(true, errorMessage);
                                            playedBox.ChannelTreeModel.Dvr.IsLock = true;
                                            playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                                        });
                                    }
                                    else
                                    {
                                        playedBox.LastLockDvrCheck = lockInfoDto.LockTimeConfigs;
                                        playedBox.ChannelTreeModel.Dvr.IsLock = false;
                                        playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.LockOpen;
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
                var playedBoxes = AllPlaybackBox.Where(x =>
                    x.ChannelTreeModel != null && x.ChannelTreeModel.Tag != null &&
                    string.IsNullOrEmpty(x.ChannelTreeModel.Tag.DvrId) == false).ToList();
                foreach (var playedBox in playedBoxes)
                {
                    if(playedBox.LastLockDvrCheck == null)
                        continue;
                    var isLock = playedBox.IsLockByTime(playedBox.LastLockDvrCheck, playedBox.tickDateTime);
                    if (isLock)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            playedBox.SetPlaying(false);
                            playedBox.HandleStop();
                            playedBox.IsError = true;
                            playedBox.SetErrorMessage(true, "Đầu thu này đang bị khóa theo khung giờ.Vui lòng thử lại sau");
                            playedBox.ChannelTreeModel.Dvr.IsLock = true;
                            playedBox.ChannelTreeModel.Dvr.IsLockKind = PackIconMaterialDesignKind.Lock;
                        });
                        
                    }
                }
            }
        }

        public async void HandleBrowseVideoStorageDvr(string channelId, DateTime from, DateTime to)
        {
            try
            {
                var fromTimeStamp = ((DateTimeOffset)from).ToUnixTimeSeconds();
                var toTimeStamp = ((DateTimeOffset)to).ToUnixTimeSeconds();
                var response =
                    await MainWindow.Instance.CameraService.GetChannelVideoStorage(channelId, fromTimeStamp,
                        toTimeStamp);
                if (response != null && response.Data != null)
                {
                    var data = response.Data;
                    var listDayItem = DayModeContent_Grid.Children.Cast<Button>().ToList();
                    foreach (var item in data)
                    {
                        var itemName = item.ToObject<JProperty>().Name;
                        var itemValue = item.ToObject<JProperty>().Value;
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
                                var isHasVideo = itemValue != null && itemValue.ToString() == "True" ? true : false;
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

        private void Search()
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

        private void todayGuard_timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var selectedDate = SelectedDateTime;
                if (IsToday(selectedDate))
                {
                    todayGuard_timer.Interval = 300000;
                    var now = DateTime.Now;
                    var actualWidth = playBackProgressBar.ActualWidth;
                    var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                    var offset = ((((now.Hour * 60) + now.Minute) * 60) + now.Second) / valuePerPixel;
                    TodayGuard.SetValue(Canvas.LeftProperty, offset);
                }
            }));
        }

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
        }

        private void DoCheckedChannel(ChannelTreeModel channelTreeModel)
        {
            if (isSync)
            {
                AllPlaybackBox.ForEach(playbackBox =>
                {
                    if (playbackBox.ChannelTreeModel != null & playbackBox.IsPlaying)
                    {
                        playbackBox.HandleStop();
                    }
                });
            }

            channelTreeModel.LiveStatus = LiveStatus.LIVE;
            SelectedChannelTreeModels.AddOrUpdate(channelTreeModel.ChannelId, channelTreeModel,
                (s, model) => channelTreeModel);

            var freePlaybackBox = AllPlaybackBox[currentSelectBoxIndex];
            if (freePlaybackBox.ChannelTreeModel != null)
            {
                freePlaybackBox.ClearLiveBox();
            }

            if (PendingBoxLayouts != null)
            {
                var pendingLayout = PendingBoxLayouts.FirstOrDefault(x => x.Channel == channelTreeModel.ChannelId);
                if (pendingLayout != null)
                {
                    freePlaybackBox.searchDateTime = pendingLayout.SelectedDateTime;
                    PendingBoxLayouts.Remove(pendingLayout);
                }
            }

            freePlaybackBox.ChannelTreeModel = channelTreeModel;
            var standByText =
                $"{freePlaybackBox.ChannelTreeModel.ChannelName} ({freePlaybackBox.ChannelTreeModel.Tag.Dvr.StationName} - {freePlaybackBox.ChannelTreeModel.Tag.Dvr.DvrName})";
            freePlaybackBox.SetPlaying(false);
            freePlaybackBox.SetStandBy(true);
            freePlaybackBox.SetShowAction(true, standByText);
            var currentIndex = AllPlaybackBox.FindIndex(x =>
                x.RowIndex == freePlaybackBox.RowIndex && x.ColumnIndex == freePlaybackBox.ColumnIndex);
            if (currentIndex < AllPlaybackBox.Count - 2)
            {
                currentIndex += 1;
            }
            else
            {
                currentIndex = AllPlaybackBox.Count - 1;
            }

            var nextPlaybackBox = AllPlaybackBox[currentIndex];
            HandleSelectPlaybackBox(nextPlaybackBox.RowIndex, nextPlaybackBox.ColumnIndex);
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = true;
            pause_button.Visibility = Visibility.Collapsed;
            var temList = new List<ChannelTreeModel>();
            foreach (var selectedChannelTreeModelItem in SelectedChannelTreeModels)
            {
                var temp = new ChannelTreeModel()
                {
                    ChannelId = selectedChannelTreeModelItem.Value.ChannelId,
                    ChannelNo = selectedChannelTreeModelItem.Value.ChannelNo,
                    ChannelName =
                        $"{selectedChannelTreeModelItem.Value.ChannelName} ({selectedChannelTreeModelItem.Value.Tag.Dvr.DvrName})",
                    Tag = selectedChannelTreeModelItem.Value.Tag
                };
                temList.Add(temp);
            }

            _downloadVideoModal.ListCam = temList;
            _downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
            MainWindow.Instance.SaveUserLayout(GetLayout());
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

        private async void ReloadTreeView()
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

        public void HandleSelectPlaybackBox(int rowIndex, int columnIndex)
        {
            currentSelectBoxIndex =
                AllPlaybackBox.FindIndex(x => x.RowIndex == rowIndex && x.ColumnIndex == columnIndex);
            if (currentSelectBoxIndex != -1)
            {
                if (CurrentSelectedPlaybackBox != null)
                {
                    CurrentSelectedPlaybackBox.IsSelect = _unSelectedLiveBoxBorderBrush;
                }

                CurrentSelectedPlaybackBox = AllPlaybackBox[currentSelectBoxIndex];
                CurrentSelectedPlaybackBox.IsSelect = _selectedLiveBoxBorderBrush;
                SelectedDateTime = CurrentSelectedPlaybackBox.searchDateTime;
                SelectedDateText.Text = SelectedDateTime.ToString("dd/MM/yyyy");
                HandleShowVideoTimeLine(CurrentSelectedPlaybackBox.videoTimeArray);
                this.PlaySpeedComboBox.SelectedIndex = Helpers.GetSpeedIndex(CurrentSelectedPlaybackBox.MySpeed);
                if (CurrentSelectedPlaybackBox.m_IsPause)
                {
                    pause_button.Visibility = Visibility.Collapsed;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    // Enable chọn thời gian và nút tìm kiếm
                    TogglePopupButton.IsEnabled = true;
                }
                else
                {
                    if (CurrentSelectedPlaybackBox.IsPlaying)
                    {
                        pause_button.Visibility = Visibility.Visible;
                        play_button.Visibility = Visibility.Collapsed;
                    }
                    else if (CurrentSelectedPlaybackBox.IsStandBy)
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
                        play_button.IsEnabled = true;
                        TogglePopupButton.IsEnabled = true;
                        stop_button.Visibility = Visibility.Visible;
                        stop_button.IsEnabled = false;
                    }
                }
            }
        }

        private void HandleChannelCheckBoxEx_Unchecked(object sender, RoutedEventArgs e)
        {
            if ((sender as CheckBox)?.DataContext is ChannelTreeModel selectedChannel)
            {
                selectedChannel.LiveStatus = LiveStatus.STAND_BY;
                SelectedChannelTreeModels.TryRemove(selectedChannel.ChannelId, out _);

                if (SelectedChannelTreeModels.Count == 0)
                {
                    play_button.IsEnabled = false;
                    stop_button.IsEnabled = false;
                    play_button.Visibility = Visibility.Visible;
                    pause_button.IsEnabled = false;
                    pause_button.Visibility = Visibility.Collapsed;
                    Dispatcher.Invoke(() =>
                    {
                        TrackCanvas.Children.Clear();
                        TrackCanvas.Children.Add(TodayGuard);
                    });
                }

                AllPlaybackBox
                    .FindAll(x =>
                        x.ChannelTreeModel != null && x.ChannelTreeModel.ChannelId == selectedChannel.ChannelId)
                    .ForEach(releaseLiveBox =>
                    {
                        if (releaseLiveBox != null)
                        {
                            releaseLiveBox.ClearLiveBox();
                        }
                    });

                var temList = new List<ChannelTreeModel>();
                foreach (var selectedChannelTreeModelItem in SelectedChannelTreeModels)
                {
                    var temp = new ChannelTreeModel()
                    {
                        ChannelId = selectedChannelTreeModelItem.Value.ChannelId,
                        ChannelNo = selectedChannelTreeModelItem.Value.ChannelNo,
                        ChannelName =
                            $"{selectedChannelTreeModelItem.Value.ChannelName} ({selectedChannelTreeModelItem.Value.Tag.Dvr.DvrName})",
                        Tag = selectedChannelTreeModelItem.Value.Tag
                    };
                    temList.Add(temp);
                }

                _downloadVideoModal.ListCam = temList;
                _downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
                MainWindow.Instance.SaveUserLayout(GetLayout());
            }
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

            return;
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


            if (isSync == false)
            {
                if (CurrentSelectedPlaybackBox != null && CurrentSelectedPlaybackBox.ChannelTreeModel != null &&
                    CurrentSelectedPlaybackBox.m_IsPause)
                {
                    CurrentSelectedPlaybackBox.HandleStop();
                }
            }
            else
            {
                if (isPause)
                {
                    var allPlaybackBoxes = AllPlaybackBox;
                    allPlaybackBoxes.ForEach(playbackBox =>
                    {
                        if (CurrentSelectedPlaybackBox.ChannelTreeModel != null)
                        {
                            playbackBox.HandleStop();
                        }
                    });
                    isPause = false;
                }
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
            if (isSync)
            {
                isPause = true;
                AllPlaybackBox.ForEach(playbackBox =>
                {
                    if (playbackBox.ChannelTreeModel != null && playbackBox.IsPlaying)
                    {
                        playbackBox.HandlePause();
                    }
                });
            }
            else if (CurrentSelectedPlaybackBox != null)
            {
                CurrentSelectedPlaybackBox.HandlePause();
            }
        }

        private void stop_button_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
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
            if (isSync)
            {
                AllPlaybackBox.ForEach(playbackBox =>
                {
                    if (playbackBox.ChannelTreeModel != null)
                    {
                        if (playbackBox.IsFull)
                        {
                            playbackBox.HandleDoubleClickScreen();
                        }

                        playbackBox.HandleStop();
                    }

                    playbackBox.ClearLiveBox();
                    playbackBox.SetShowAction(false, "");
                });
            }
            else if (CurrentSelectedPlaybackBox != null)
            {
                if (CurrentSelectedPlaybackBox.IsFull)
                {
                    CurrentSelectedPlaybackBox.HandleDoubleClickScreen();
                }

                CurrentSelectedPlaybackBox.HandleStop();
                CurrentSelectedPlaybackBox.ClearLiveBox();
                CurrentSelectedPlaybackBox.SetShowAction(false, "");
            }
        }

        private void playBackProgressBar_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            Thread.Sleep(500);
            dragTasks.Add(Task.Factory.StartNew(() => { }));
            Task.Factory.ContinueWhenAll(dragTasks.ToArray(), (tasks) =>
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    pause_button.Visibility = Visibility.Collapsed;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = false;
                    var seekTime = playBackProgressBar.Value;
                    TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
                    CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month,
                        SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                    play_button_Click(sender, new RoutedEventArgs());
                }));
            });
        }

        private void DownloadVideoPlayback_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedChannelTreeModels.Count == 0)
            {
                MainWindow.Notifier.ShowWarning("Vui lòng chọn ít nhất 1 Camrea.");
                return;
            }

            var temList = new List<ChannelTreeModel>();
            foreach (var selectedChannelTreeModelItem in SelectedChannelTreeModels)
            {
                var temp = new ChannelTreeModel()
                {
                    ChannelId = selectedChannelTreeModelItem.Value.ChannelId,
                    ChannelNo = selectedChannelTreeModelItem.Value.ChannelNo,
                    ChannelName =
                        $"{selectedChannelTreeModelItem.Value.ChannelName} ({selectedChannelTreeModelItem.Value.Tag.Dvr.DvrName})",
                    Tag = selectedChannelTreeModelItem.Value.Tag
                };
                temList.Add(temp);
            }

            _downloadVideoModal.ListCam = temList;
            var currentStartTime = playBackProgressBar.Value;
            if (currentStartTime > 0)
            {
                _downloadVideoModal.StartTime = new DateTime().AddSeconds(currentStartTime);
            }

            _downloadVideoModal.EndTime = new DateTime().AddSeconds(currentStartTime + 3);

            _downloadVideoModal.ListCam = temList;
            _downloadVideoModal.SelectedDate = (DateTime)SelectedDateTime;
            _downloadVideoModal.SelectedDateText = SelectedDateTime.ToString("dd-MM-yyyy");
            _downloadVideoModal.Show();
            _downloadVideoModal.Focus();
            Thread.Sleep(100);
            _downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
        }

        private void play_button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            return;
        }

        public void CloseAllPlaybackVideo_Click(PlaybackBox playbackBox)
        {
            MessageBoxResult messageBoxResult =
                MessageBox.Show("Xác nhận tắt tất cả các Video đang xem ?", "", MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                if (playbackBox != null && playbackBox.IsFull)
                {
                    playbackBox.HandleDoubleClickScreen();
                }

                currentSelectBoxIndex = 0;
                ResetAllSelectedChannel();
                HandleSelectPlaybackBox(0, 0);
            }
        }

        private void ResetAllSelectedChannel()
        {
            AllPlaybackBox.ForEach(playbackBox =>
            {
                if (playbackBox.ChannelTreeModel != null)
                {
                    SelectedChannelTreeModels.TryRemove(playbackBox.ChannelTreeModel.ChannelId, out _);
                    playbackBox.ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                    playbackBox.ChannelTreeModel.IsChecked = false;
                    playbackBox.ClearLiveBox();
                }
            });
        }

        private void play_button_Click(object sender, RoutedEventArgs e)
        {
            isPause = false;
            if (SelectedChannelTreeModels.Count == 0)
            {
                CurrentTimePicker.IsEnabled = true;
                MainWindow.Notifier.ShowWarning("Vui lòng chọn ít nhất 1 camera.");
                return;
            }

            var seekTime = playBackProgressBar.Value;
            var listPlaybackCanPlay = new List<PlaybackBox>();
            var selectedDate = (DateTime)SelectedDateTime;
            if (isSync == false)
            {
                selectedDate = CurrentSelectedPlaybackBox.searchDateTime;
                if (CurrentSelectedPlaybackBox is { ChannelTreeModel: { } })
                {
                    listPlaybackCanPlay.Add(CurrentSelectedPlaybackBox);
                }

                if (listPlaybackCanPlay.Count == 0)
                {
                    return;
                }
            }
            else
            {
                AllPlaybackBox.ForEach(playbackBox =>
                {
                    if (playbackBox.ChannelTreeModel != null)
                    {
                        listPlaybackCanPlay.Add(playbackBox);
                    }
                    else
                    {
                        playbackBox.SetShowAction(false, "");
                    }
                });
            }

            var listDvrCanPlay = listPlaybackCanPlay.Select(x => x.ChannelTreeModel.Tag.Dvr).Distinct().ToList();
            playBackProgressBar.IsEnabled = false;
            var loginTasks = listDvrCanPlay.Select(dvrDto => Task.Factory.StartNew(async () =>
            {
                await MainWindow.LoginWithHighLevelSecurityEx(dvrDto);
            })).ToList();
            if (loginTasks.Count > 0)
            {
                _ = Task.Factory.ContinueWhenAll(loginTasks.ToArray(), (allLoginTasks) =>
                {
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
                    // Login xong mới tìm video
                    List<Task> playTasks = new List<Task>();
                    listPlaybackCanPlay.ForEach((playbackBox) =>
                    {
                        playbackBox.searchDateTime = selectedDate;
                        var tsk = playbackBox.RunPlay(seekTime).ContinueWith(t =>
                            playbackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times));
                        playTasks.Add(tsk);
                    });
                    if (playTasks.Count > 0)
                    {
                        Task.Factory.ContinueWhenAll(playTasks.ToArray(), (allPlayTasks) =>
                        {
                            // Tìm video xong hết rồi play
                            var logs = new LogActionInfo()
                            {
                                Version = MainWindow.AppVersion,
                                Platform = "app_desktop", ChannelIds = new List<string>(),
                                DvrIds = new List<string>()
                            };
                            Task.Delay(500).ContinueWith(t =>
                            {
                                listPlaybackCanPlay.ForEach(playbackBox =>
                                {
                                    playbackBox.HandlePlay();
                                    logs.DvrIds.Add(playbackBox.ChannelTreeModel.Tag.Dvr.Id);
                                    logs.ChannelIds.Add(
                                        $"{playbackBox.ChannelTreeModel.Tag.Dvr.StationId}_{playbackBox.ChannelTreeModel.Tag.Dvr.DvrNo}_{playbackBox.ChannelTreeModel.ChannelNo}");
                                });
                                if (CurrentSelectedPlaybackBox != null)
                                {
                                    HandleShowVideoTimeLine(CurrentSelectedPlaybackBox.videoTimeArray);
                                }
                            });
                        });
                    }
                });
            }
        }

        private void CurrentTimePicker_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (FormLoaded)
            {
                if (CurrentTimePicker.IsEnabled)
                {
                    var changedValue = CurrentTimePicker.Value.Value;
                    double timeOffset = (((int)changedValue.Hour) * 60 + (int)changedValue.Minute) * 60 +
                                        (int)changedValue.Second;
                    playBackProgressBar.Value = timeOffset;
                }
            }
        }

        private void playBackProgressBar_DragStarted(object sender, DragStartedEventArgs e)
        {
            dragTasks.Clear();
            CurrentTimePicker.IsEnabled = false;
            if (isSync == false)
            {
                if (CurrentSelectedPlaybackBox is { ChannelTreeModel: { } })
                {
                    // Chỉ play ô đang được chọn
                    var tsk = Task.Factory.StartNew(() => { CurrentSelectedPlaybackBox.HandleStop(); });
                    dragTasks.Add(tsk);
                }
            }
            else
            {
                var allPlaybackBoxes = AllPlaybackBox;
                allPlaybackBoxes.ForEach(playbackBox =>
                {
                    if (playbackBox.ChannelTreeModel != null)
                    {
                        var tsk = Task.Factory.StartNew(() => { playbackBox.HandleStop(); });
                        dragTasks.Add(tsk);
                    }
                });
            }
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


        private void GoFullScreenButton_Click(object sender, RoutedEventArgs e)
        {
            if (is_fullscreen) return;
            is_fullscreen = true;
            LiveScreen_Search.Visibility = Visibility.Hidden;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(0);
            Taskbar.Hide();
            Helpers.SetTimeOut(new Action(() =>
            {
                GoFullScreenButton.Dispatcher.Invoke(new Action(() =>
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
            LiveScreen_Search.Visibility = Visibility.Visible;
            LiveScreen.ColumnDefinitions[0].Width = new GridLength(400);
        }


        private void LayoutPlaybackSetting_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            if (FormLoaded == false) return;
            var selectedLayout = (ComboBoxItem)LayoutPlaybackSetting.SelectedItem;
            if (selectedLayout != null)
            {
                if (selectedLayout.Content.ToString() == layout_playback_setting) return;
                layout_playback_setting = selectedLayout.Content.ToString();
                if (layout_playback_setting == "1x1")
                {
                    numberOfPlaybackBox = 1;
                }
                else if (layout_playback_setting == "2x2")
                {
                    numberOfPlaybackBox = 4;
                }
                else if (layout_playback_setting == "3x3")
                {
                    numberOfPlaybackBox = 9;
                }


                ListActivePlaybackBox = AllPlaybackBox.FindAll(x => x.ChannelTreeModel != null);
                PlaybackContentPanel.Children.Clear();
                PlaybackContentPanel.RowDefinitions.Clear();
                PlaybackContentPanel.ColumnDefinitions.Clear();
                ScreenPanel.Children.Remove(PlaybackContentPanel);
                currentSelectBoxIndex = 0;
                AddPlaybackBoxesToLayout();
                HandleSelectPlaybackBox(0, 0);
                MainWindow.Instance.SaveUserLayout(GetLayout());
            }
        }

        private void AddPlaybackBoxesToLayout()
        {
            PlaybackContentPanel.Children.Clear();
            AllPlaybackBox.Clear();
            int numberOfColumn = 0;
            if (UserLayout != null && string.IsNullOrEmpty(UserLayout.Layout) == false)
            {
                layout_playback_setting = UserLayout.Layout;
                if (layout_playback_setting == "3x3")
                {
                    numberOfPlaybackBox = 9;
                    LayoutPlaybackSetting.SelectedIndex = 2;
                }
                else if (layout_playback_setting == "2x2")
                {
                    LayoutPlaybackSetting.SelectedIndex = 1;
                    numberOfPlaybackBox = 4;
                }
                else if (layout_playback_setting == "1x1")
                {
                    LayoutPlaybackSetting.SelectedIndex = 0;
                    numberOfPlaybackBox = 1;
                }
            }

            if (numberOfPlaybackBox == 9)
            {
                numberOfColumn = 3;
            }
            else if (numberOfPlaybackBox == 4)
            {
                numberOfColumn = 2;
            }
            else if (numberOfPlaybackBox == 1)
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

            var activeLiveBoxIndex = 0;
            for (int rowIndex = 0; rowIndex < numberOfColumn; rowIndex++)
            {
                for (int colIndex = 0; colIndex < numberOfColumn; colIndex++)
                {
                    var liveBox = new PlaybackBox();

                    if (activeLiveBoxIndex < ListActivePlaybackBox.Count && ListActivePlaybackBox.Count > 0)
                    {
                        liveBox = ListActivePlaybackBox[activeLiveBoxIndex];
                        ++activeLiveBoxIndex;
                    }

                    liveBox.ColumnIndex = colIndex;
                    liveBox.RowIndex = rowIndex;
                    liveBox.BoxIndex = PlaybackContentPanel.Children.Add(liveBox);

                    Grid.SetRow(liveBox, rowIndex);
                    Grid.SetColumn(liveBox, colIndex);
                    AllPlaybackBox.Add(liveBox);
                }
            }
        }

        public void HandleRenderPlaybackTick()
        {
            var hour = "";
            var playbackTickTime = (Grid)playBackProgressBar.Template.FindName("PlaybackTickTime", playBackProgressBar);
            var playbackTick = (Grid)playBackProgressBar.Template.FindName("PlaybackTick", playBackProgressBar);
            playbackTick.Children.Clear();
            playbackTick.ColumnDefinitions.Clear();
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

                var columnDef = new System.Windows.Controls.ColumnDefinition
                    { Width = new GridLength(1, GridUnitType.Star) };
                var columnTimeDef = new System.Windows.Controls.ColumnDefinition
                    { Width = new GridLength(1, GridUnitType.Star) };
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

        public void HandleShowVideoTimeLine(List<VideoTime> videoTimes)
        {
            if (TrackCanvas != null)
            {
                todayGuard_timer.Stop();
                Dispatcher.Invoke(() =>
                {
                    TrackCanvas.Children.Clear();
                    TrackCanvas.Children.Add(TodayGuard);
                });
                var actualWidth = playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                videoTimes.ForEach(v =>
                {
                    var startOffset = ((((v.StartTime.Hour * 60) + v.StartTime.Minute) * 60) + v.StartTime.Second) /
                                      valuePerPixel;
                    var endOffset = ((((v.EndTime.Hour * 60) + v.EndTime.Minute) * 60) + v.EndTime.Second) /
                                    valuePerPixel;
                    Dispatcher.Invoke(() =>
                    {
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
                todayGuard_timer.Interval = 200;
                todayGuard_timer.Start();
            }
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var defaultDate = DateTime.Now;
            SelectedDateTime = new DateTime(defaultDate.Year, defaultDate.Month, defaultDate.Day, 0, 0, 0);
            TodayGuard = playBackProgressBar.Template.FindName("TodayGuard", playBackProgressBar) as Line;
            TrackCanvas = playBackProgressBar.Template.FindName("TrackCanvas", playBackProgressBar) as Canvas;
            TodayGuard.Visibility = Visibility.Visible;
            todayGuard_timer.Start();
            AddPlaybackBoxesToLayout();
            HandleSelectPlaybackBox(0, 0);
            playBackProgressBar.Value = 0;
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = false;
            pause_button.Visibility = Visibility.Collapsed;
            HandleRenderPlaybackTick();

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

            var now = DateTime.Now;
            CurrentTimePicker.Value = new DateTime((int)now.Year, (int)now.Month, (int)now.Day, 0, 0, 0);
            SelectedDateText.Text = now.ToString("dd/MM/yyyy");
            FormLoaded = true;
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

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            ResetPage();
        }

        private bool _isResetPage = false;
        public void ResetPage()
        {
            _isResetPage = true;
            // ResetAllSelectedChannel();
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
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month,
                    SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                pause_button.Visibility = Visibility.Collapsed;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = false;
                Task.Delay(300).ContinueWith(t =>
                {
                    Dispatcher.Invoke(() => { play_button_Click(sender, new RoutedEventArgs()); });
                });
            }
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
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month,
                    SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                pause_button.Visibility = Visibility.Collapsed;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = false;
                Task.Delay(300).ContinueWith(t =>
                {
                    Dispatcher.Invoke(() => { play_button_Click(sender, new RoutedEventArgs()); });
                });
            }
        }

        private void PlaySpeedComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FormLoaded)
            {
                var currentSelect = PlaySpeedComboBox.SelectedItem as ComboBoxItem;
                if (currentSelect != null && !string.IsNullOrEmpty(currentSelect.Content as string))
                {
                    switch (currentSelect.Content as string)
                    {
                        case "Bình thường":
                            m_type = PlayBackType.Normal;
                            m_times = 0;
                            m_CurrentSpeed = 1;
                            break;
                        case "2":
                            m_type = PlayBackType.Fast;
                            m_times = 1;
                            m_CurrentSpeed = 2;
                            break;
                        case "4":
                            m_type = PlayBackType.Fast;
                            m_times = 2;
                            m_CurrentSpeed = 4;
                            break;
                        case "8":
                            m_type = PlayBackType.Fast;
                            m_times = 3;
                            m_CurrentSpeed = 8;
                            break;
                        case "16":
                            m_type = PlayBackType.Fast;
                            m_times = 4;
                            m_CurrentSpeed = 16;
                            break;
                        case "32":
                            m_type = PlayBackType.Fast;
                            m_times = 5;
                            m_CurrentSpeed = 32;
                            break;
                        case "1/2":
                            m_type = PlayBackType.Slow;
                            m_times = 1;
                            m_CurrentSpeed = 0.5F;
                            break;
                        case "1/4":
                            m_type = PlayBackType.Slow;
                            m_times = 2;
                            m_CurrentSpeed = 0.25F;
                            break;
                        case "1/8":
                            m_type = PlayBackType.Slow;
                            m_times = 3;
                            m_CurrentSpeed = 0.125F;
                            break;
                        case "1/16":
                            m_type = PlayBackType.Slow;
                            m_times = 4;
                            m_CurrentSpeed = 0.0625F;
                            break;
                        case "1/32":
                            m_type = PlayBackType.Slow;
                            m_times = 5;
                            m_CurrentSpeed = 0.03125F;
                            break;
                        default:
                            m_type = PlayBackType.Normal;
                            m_times = 0;
                            m_CurrentSpeed = 1;
                            break;
                    }

                    if (isSync)
                    {
                        var tasks = new List<Task>();
                        AllPlaybackBox.ForEach(playbackBox =>
                        {
                            if (playbackBox.ChannelTreeModel != null)
                            {
                                var tsk = Task.Factory.StartNew(() =>
                                {
                                    playbackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                                    playbackBox.HandlePause();
                                });
                                tasks.Add(tsk);
                            }
                        });
                        if (tasks.Count > 0)
                        {
                            Task.Factory.ContinueWhenAll(tasks.ToArray(), (tsks) =>
                            {
                                if (isPause == false)
                                {
                                    AllPlaybackBox.ForEach(playbackBox =>
                                    {
                                        if (playbackBox.ChannelTreeModel != null)
                                        {
                                            playbackBox.HandlePlay();
                                        }
                                    });
                                }
                            });
                        }
                    }
                    else
                    {
                        if (CurrentSelectedPlaybackBox != null && CurrentSelectedPlaybackBox.ChannelTreeModel != null)
                        {
                            CurrentSelectedPlaybackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                            CurrentSelectedPlaybackBox.HandlePause();
                            if (isPause == false)
                            {
                                CurrentSelectedPlaybackBox.HandlePlay();
                            }
                        }
                    }
                }
            }
        }

        private void sync_button_Click(object sender, RoutedEventArgs e)
        {
            if (isSync)
            {
                isSync = false;
                SyncButtonText.Text = "K.Đồng bộ";
                SyncButtonIcon.Kind = MahApps.Metro.IconPacks.PackIconMaterialDesignKind.SyncDisabled;
            }
            else
            {
                isSync = true;
                SyncButtonText.Text = "Đ.Đồng bộ";
                SyncButtonIcon.Kind = MahApps.Metro.IconPacks.PackIconMaterialDesignKind.Sync;
                pause_button.Visibility = Visibility.Collapsed;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = false;
                var seekTime = playBackProgressBar.Value;
                TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
                CurrentTimePicker.Value = new DateTime(SelectedDateTime.Year, SelectedDateTime.Month,
                    SelectedDateTime.Day, seekTimeSpan.Hours, seekTimeSpan.Minutes, seekTimeSpan.Seconds);
                play_button_Click(sender, new RoutedEventArgs());
            }
        }

        public string MyDatePickerMode = "dayMode";
        public DateTime SelectedDateTime = DateTime.Now;
        public DateTime CalendarViewDateTime = DateTime.Now;

        public Dictionary<DayOfWeek, int> DayOfWeekOffsetDict = new Dictionary<DayOfWeek, int>()
        {
            { DayOfWeek.Monday, 1 },
            { DayOfWeek.Tuesday, 2 },
            { DayOfWeek.Wednesday, 3 },
            { DayOfWeek.Thursday, 4 },
            { DayOfWeek.Friday, 5 },
            { DayOfWeek.Saturday, 6 },
            { DayOfWeek.Sunday, 0 },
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

            if (CurrentSelectedPlaybackBox != null && CurrentSelectedPlaybackBox.ChannelTreeModel != null)
            {
                HandleBrowseVideoStorageDvr(CurrentSelectedPlaybackBox.ChannelTreeModel.ChannelId, from, to);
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

        private void CalendarItem_Selected(object sender, RoutedEventArgs e)
        {
            if (sender is Button calItem && calItem.Tag is DateTime calItemValue)
            {
                SelectedDateTime = calItemValue;
                SelectedDateText.Text = calItemValue.ToString("dd/MM/yyyy");
                TogglePopupButton.IsChecked = false;
                if (FormLoaded)
                {
                    Dispatcher.Invoke(() =>
                    {
                        TrackCanvas.Children.Clear();
                        TrackCanvas.Children.Add(TodayGuard);
                        play_button.Visibility = Visibility.Visible;
                        play_button.IsEnabled = true;
                        pause_button.Visibility = Visibility.Collapsed;
                        PlaySpeedComboBox.SelectedIndex = 3;
                    });

                    m_CurrentSpeed = 1;
                    if (isSync)
                    {
                        AllPlaybackBox.ForEach(playbackBox =>
                        {
                            if (CurrentSelectedPlaybackBox.ChannelTreeModel != null)
                            {
                                playbackBox.HandleStop();
                            }

                            playbackBox.searchDateTime = SelectedDateTime;
                        });
                    }
                    else
                    {
                        if (CurrentSelectedPlaybackBox != null)
                        {
                            if (CurrentSelectedPlaybackBox.ChannelTreeModel != null)
                            {
                                if (CurrentSelectedPlaybackBox.IsPlaying &&
                                    (SelectedDateTime != CurrentSelectedPlaybackBox.searchDateTime))
                                {
                                    CurrentSelectedPlaybackBox.HandleStop();
                                    CurrentSelectedPlaybackBox.searchDateTime = SelectedDateTime;
                                    play_button_Click("", new RoutedEventArgs());
                                }
                                else
                                {
                                    CurrentSelectedPlaybackBox.searchDateTime = SelectedDateTime;
                                }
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

                    _downloadVideoModal.SelectedDate = selectedDate;
                    _downloadVideoModal.SelectedDateText = SelectedDateTime.ToString("dd-MM-yyyy");
                    MainWindow.Instance.SaveUserLayout(GetLayout());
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

        private void SelectStation_OnPopupClosed(object sender, RoutedEventArgs e)
        {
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
                        using var delayed = provinceTreeModel.Stations.DelayNotifications();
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
                                    if (PendingBoxLayouts != null &&
                                        PendingBoxLayouts.Any(x => x.Channel == channelTreeModel.ChannelId))
                                    {
                                        listChannelLayout.Add(channelTreeModel);
                                    }

                                    findedDvrTreeModel.Channels.Add(channelTreeModel);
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
                                    DoCheckedChannel(channelTreeModel);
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

        private void DoSearchEx()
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
                            this.AllProvinceTreeModels.FirstOrDefault(x => x.ProvinceId == findedStation.province_id);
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

            MainWindow.Instance.SaveUserLayout(GetLayout());
        }

        private void TreeViewItemEx_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            var cc = (ContentControl)sender;
            if (cc is { DataContext: DvrTreeModel selectedDvr })
            {
                if (selectedDvr.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false) return;
                openChannelByDoubleClick = true;
                selectedDvr.IsExpanded = true;
                if (currentSelectBoxIndex == -1)
                    currentSelectBoxIndex = 0;
                var channelIndex = 0;

                // Xóa Cam hiện tại
                foreach (var selectedDvrChannel in selectedDvr.Channels)
                {
                    var currentPlay = AllPlaybackBox.FirstOrDefault(x =>
                        x.ChannelTreeModel != null && x.ChannelTreeModel.ChannelId == selectedDvrChannel.ChannelId);
                    if (currentPlay != null)
                    {
                        currentPlay.HandleStop();
                        SelectedChannelTreeModels.TryRemove(currentPlay.ChannelTreeModel.ChannelId, out _);
                        currentPlay.ClearLiveBox();
                    }
                }

                PlaybackBox lastPlaybackBox = new();
                for (int i = currentSelectBoxIndex; i < AllPlaybackBox.Count; i++)
                {
                    var playBackBox = AllPlaybackBox[i];
                    lastPlaybackBox = playBackBox;
                    if (channelIndex == selectedDvr.Channels.Count)
                        break;
                    if (playBackBox.ChannelTreeModel != null)
                    {
                        SelectedChannelTreeModels.TryRemove(playBackBox.ChannelTreeModel.ChannelId, out _);
                        playBackBox.ChannelTreeModel.LiveStatus = LiveStatus.STAND_BY;
                        playBackBox.ChannelTreeModel.IsChecked = false;
                        playBackBox.ClearLiveBox();
                    }

                    var channel = selectedDvr.Channels[channelIndex];

                    channel.LiveStatus = LiveStatus.LIVE;
                    channel.IsChecked = true;
                    playBackBox.ChannelTreeModel = channel;
                    SelectedChannelTreeModels.AddOrUpdate(channel.ChannelId, channel, (s, model) => channel);
                    var standByText =
                        $"{playBackBox.ChannelTreeModel.ChannelName} ({playBackBox.ChannelTreeModel.Tag.Dvr.StationName} - {playBackBox.ChannelTreeModel.Tag.Dvr.DvrName})";
                    playBackBox.IsStandBy = true;
                    playBackBox.IsPlaying = false;
                    playBackBox.SetShowAction(true, standByText);
                    ++channelIndex;
                }

                HandleSelectPlaybackBox(lastPlaybackBox.RowIndex, lastPlaybackBox.ColumnIndex);
                openChannelByDoubleClick = false;
                play_button.Visibility = Visibility.Visible;
                play_button.IsEnabled = true;
                pause_button.Visibility = Visibility.Collapsed;
                var temList = new List<ChannelTreeModel>();
                foreach (var selectedChannelTreeModelItem in SelectedChannelTreeModels)
                {
                    var temp = new ChannelTreeModel()
                    {
                        ChannelId = selectedChannelTreeModelItem.Value.ChannelId,
                        ChannelNo = selectedChannelTreeModelItem.Value.ChannelNo,
                        ChannelName =
                            $"{selectedChannelTreeModelItem.Value.ChannelName} ({selectedChannelTreeModelItem.Value.Tag.Dvr.DvrName})",
                        Tag = selectedChannelTreeModelItem.Value.Tag
                    };
                    temList.Add(temp);
                }

                _downloadVideoModal.ListCam = temList;
                _downloadVideoModal.SelectCam.ToolTip = "Chọn Cam";
                MainWindow.Instance.SaveUserLayout(GetLayout());
            }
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
                Screen = "PlaybackPage",
                Layout = layout_playback_setting,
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
            foreach (var liveBox in AllPlaybackBox)
            {
                if (liveBox.ChannelTreeModel == null) continue;
                layout.Boxes.Add(new BoxLayout()
                {
                    RowIndex = liveBox.RowIndex,
                    ColumnIndex = liveBox.ColumnIndex,
                    Station = liveBox.ChannelTreeModel.Tag.Dvr.StationId.ToString(),
                    Dvr = liveBox.ChannelTreeModel.Tag.DvrId,
                    Channel = liveBox.ChannelTreeModel.ChannelId,
                    SelectedDateTime = liveBox.searchDateTime
                });
            }

            return layout;
        }
    }
}