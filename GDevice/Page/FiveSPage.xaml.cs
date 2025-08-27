using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Component.VideoBox;
using GDevice.Websocket;
using MahApps.Metro.IconPacks;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using GDevice.Common.Dto;
using static GDevice.Common.Utils.Constants;
using Application = System.Windows.Application;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using MessageBox = System.Windows.MessageBox;
using System.Timers;
using Timer = System.Timers.Timer;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for FiveSPage.xaml
    /// </summary>
    public partial class FiveSPage
    {

        public string TabKey = "LIVE";
        public bool FormLoaded = false;
        public static FiveSPage instance;
        public int Offset = 1;

        #region Truck Live
        public Grid TruckLivePanel = new Grid();

        public int TruckLiveNumberOfLiveBox = 16;

        public List<LiveBoxInfo> TruckLiveBoxes = new List<LiveBoxInfo>();

        public List<FiveTruckLiveBox> AllTruckLiveBox = new List<FiveTruckLiveBox>();
        public List<FiveTruckLiveBox> ListActiveTruckLiveBox = new List<FiveTruckLiveBox>();

        public int currentSelectTruckLiveBoxIndex = 0;
        public FiveTruckLiveBox currentSelectTruckLiveBox;
        public List<TruckCameraModel> TruckLiveOrginalListDvr = new List<TruckCameraModel>();
        public ObservableCollection<ProvinceModel> TruckLiveStationTrees = new();
        public bool openTruckLiveChannelByDoubleClick = false;
        public List<TruckCameraModel> SelectedTruckLiveChannels = new List<TruckCameraModel>();
        public bool TruckLiveStreamFetching = false;
        public List<TruckCameraModel> OrginalListTruckCamera = new List<TruckCameraModel>();
        private bool _isFirstLoadTruckLivePage;
        #endregion


        #region Live
        public Grid LivePanel = new Grid();

        public bool IsLiveFullScreen = false;

        public string LiveLayoutSetting = "4x4";

        public int LiveNumberOfLiveBox = 16;

        public List<LiveBoxInfo> LiveBoxes = new List<LiveBoxInfo>();

        public List<FiveLiveBox> AllLiveBox = new List<FiveLiveBox>();
        public List<FiveLiveBox> ListActiveLiveBox = new List<FiveLiveBox>();

        public int currentSelectLiveBoxIndex = 0;
        public FiveLiveBox currentSelectLiveBox;
        public ObservableCollection<ProvinceModel> LiveStationTrees = new();
        public bool openLiveChannelByDoubleClick = false;
        public List<ChannelModel> SelectedLiveChannels = new List<ChannelModel>();
        public bool LiveStreamFetching = false;
        #endregion

        #region Playback
        public bool tickRendered = false;
        public List<Task> dragTasks = new List<Task>();
        private System.Timers.Timer todayGuard_timer = new System.Timers.Timer();
        public Line TodayGuard;
        public Canvas TrackCanvas;
        private float m_CurrentSpeed = 1;
        private PlayBackType m_type = PlayBackType.Normal;
        private int m_times = 0;
        public bool isPause = false;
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


        public bool IsPlaybackFullScreen = false;

        public string PlaybackLayoutSetting = "3x3";

        public int PlaybackNumberOfLiveBox = 9;

        public List<PlaybackBoxInfo> PlaybackBoxes = new List<PlaybackBoxInfo>();

        public List<FivePlaybackBox> AllPlaybackBox = new List<FivePlaybackBox>();
        public List<FivePlaybackBox> ListActivePlayback = new List<FivePlaybackBox>();

        public int currentSelectPlaybackBoxIndex = 0;
        public FivePlaybackBox currentSelectedPlaybackBox;
        public ObservableCollection<ProvinceModel> PlaybackStationTrees = new();
        public bool openPlaybackChannelByDoubleClick = false;
        public List<ChannelModel> SelectedPlaybackChannels = new List<ChannelModel>();
        public bool PlaybackStreamFetching = false;
        #endregion

        public TruckCameraWebsocketClient GClient { get; set; } = new TruckCameraWebsocketClient();
        public Dictionary<string, bool> TruckCameraSubscribers { get; set; }

        public AddTagModal AddTagModal = new AddTagModal();

        private Timer _killSessionCheckTimer;

        public FiveSPage()
        {
            InitializeComponent();

            todayGuard_timer.Interval = 3000;
            todayGuard_timer.Elapsed += new System.Timers.ElapsedEventHandler(todayGuard_timer_Elapsed);
            GClient.FiveSPage = this;

            _killSessionCheckTimer = new();
            _killSessionCheckTimer.Interval = App.KillSessionTimeStamp;
            _killSessionCheckTimer.Elapsed += KillSessionCheckTimerOnElapsed;
            _killSessionCheckTimer.Start();
        }

        private async void KillSessionCheckTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                return;
            var playedBoxes = AllPlaybackBox.Where(x => x.info != null && x.info.ChannelModel != null && x.info.ChannelModel.Dvr_Id != null);
            var listDvr = playedBoxes
                .Select(x => x.info.ChannelModel.Dvr_Id).Distinct().ToList();
            if (listDvr.Any())
            {
                var checkResult =
                    await MainWindow.Instance.CameraService.MobileDvrLockingCheck(listDvr);
                if (checkResult is { Success: true, Data: not null })
                {
                    foreach (var playedBox in playedBoxes)
                    {
                        var dvrId = playedBox.info.ChannelModel.Dvr_Id;
                        if (checkResult.Data.LockStatus.ContainsKey(dvrId) && checkResult.Data.LockStatus[dvrId] == 1)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                playedBox.info.ChannelModel.IsLock = true;
                                playedBox.info.ChannelModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                                playedBox.ClearLiveBox();
                            });
                        }
                    }
                }
            }
            var playedLiveBoxes = AllLiveBox.Where(x => x.info != null && x.info.ChannelModel != null && x.info.ChannelModel.Dvr_Id != null);
            listDvr = playedLiveBoxes
                .Select(x => x.info.ChannelModel.Dvr_Id).Distinct().ToList();
            if (listDvr.Any())
            {
                var checkResult =
                    await MainWindow.Instance.CameraService.MobileDvrLockingCheck(listDvr);
                if (checkResult is { Success: true, Data: not null })
                {
                    foreach (var playedBox in playedLiveBoxes)
                    {
                        var dvrId = playedBox.info.ChannelModel.Dvr_Id;
                        if (checkResult.Data.LockStatus.ContainsKey(dvrId) && checkResult.Data.LockStatus[dvrId] == 1)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                playedBox.info.ChannelModel.IsLock = true;
                                playedBox.info.ChannelModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                                playedBox.ClearLiveBox();
                            });
                        }
                    }
                }
            }
            var playedTruckLiveBoxes = AllTruckLiveBox.Where(x => x.TruckCameraModel != null && x.TruckCameraModel.Id != null);
            listDvr = playedTruckLiveBoxes
                .Select(x => x.TruckCameraModel.Id).Distinct().ToList();
            if (listDvr.Any())
            {
                var checkResult =
                    await MainWindow.Instance.CameraService.MobileTruckLockingCheck(listDvr);
                if (checkResult is { Success: true, Data: not null })
                {
                    foreach (var playedBox in playedTruckLiveBoxes)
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

        private bool IsToday(DateTime currentDate)
        {
            DateTime now = DateTime.Now;
            if (now.Year == currentDate.Year && now.Month == currentDate.Month && now.Day == currentDate.Day)
            {
                return true;
            }
            return false;
        }

        private void LiveSelect_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            DoSearchLive();
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            instance = this;
            LiveTabButton.Background = Helpers.HexToSolidColor("#069255");
            LiveTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");

            LiveSelectRegion.SelectContentPlaceHolder = "Chưa chọn miền";
            LiveSelectRegion.SelectContentPlaceHolderTip = "miền";
            LiveSelectProvince.SelectContentPlaceHolder = "Chưa chọn tỉnh";
            LiveSelectProvince.SelectContentPlaceHolderTip = "tỉnh";
            LiveSelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            LiveSelectStation.SelectContentPlaceHolderTip = "kho";

            PlaybackSelectRegion.SelectContentPlaceHolder = "Chưa chọn miền";
            PlaybackSelectRegion.SelectContentPlaceHolderTip = "miền";
            PlaybackSelectProvince.SelectContentPlaceHolder = "Chưa chọn tỉnh";
            PlaybackSelectProvince.SelectContentPlaceHolderTip = "tỉnh";
            PlaybackSelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            PlaybackSelectStation.SelectContentPlaceHolderTip = "kho";

            TruckLiveSelectRegion.SelectContentPlaceHolder = "Chưa chọn miền";
            TruckLiveSelectRegion.SelectContentPlaceHolderTip = "miền";
            TruckLiveSelectProvince.SelectContentPlaceHolder = "Chưa chọn tỉnh";
            TruckLiveSelectProvince.SelectContentPlaceHolderTip = "tỉnh";
            TruckLiveSelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            TruckLiveSelectStation.SelectContentPlaceHolderTip = "kho";
            TruckLiveSelectPlate.SelectContentPlaceHolder = "Chưa chọn xe";
            TruckLiveSelectPlate.SelectContentPlaceHolderTip = "xe";
            TruckLiveSelectStatus.SelectContentPlaceHolder = "Chưa chọn trạng thái";
            TruckLiveSelectStatus.SelectContentPlaceHolderTip = "trạng thái";

            Initialize_LiveBox();
            AddLiveBoxesToLayout();
            // Playback
            Initialize_PlaybackBox();
            AddPlaybackBoxesToLayout();
            // Truck Live
            Initialize_TruckLiveBox();
            AddTruckLiveBoxesToLayout();

            HandleSelectLiveBox(0, 0);
            HandleSelectPlaybackBox(0, 0);
            HandleSelectTruckLiveBox(0, 0);
            FormLoaded = true;
            SelectedDateText.Text = DateTime.Now.ToString("dd/MM/yyyy");

            var selectedRegions = LiveSelectRegion.SelectedValues;
            var selectedProvinces = LiveSelectProvince.SelectedValues;
            var selectedStations = LiveSelectStation.SelectedValues;
            HandleBrowseStaticData();
            HandleBrowseListDvrLive(selectedRegions, selectedProvinces, selectedStations);
            GClient.InitialWebSocketClient();
        }

        public void HandleSelectPlaybackBox(int row_index, int column_index)
        {

            currentSelectPlaybackBoxIndex = AllPlaybackBox.FindIndex(x => x.row_index == row_index && x.column_index == column_index);
            if (currentSelectPlaybackBoxIndex != -1)
            {
                if (currentSelectedPlaybackBox != null)
                {
                    currentSelectedPlaybackBox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                }
                currentSelectedPlaybackBox = AllPlaybackBox[currentSelectPlaybackBoxIndex];
                currentSelectedPlaybackBox.IsSelect = Helpers.HexToSolidColor("#c00");
                SelectedDateTime = currentSelectedPlaybackBox.searchDateTime;
                SelectedDateText.Text = SelectedDateTime.ToString("dd/MM/yyyy");
                HandleShowVideoTimeLine(currentSelectedPlaybackBox.videoTimeArray);
                this.PlaySpeedComboBox.SelectedIndex = Helpers.GetSpeedIndex(currentSelectedPlaybackBox.MySpeed);
                if (currentSelectedPlaybackBox.m_IsPause)
                {
                    pause_button.Visibility = Visibility.Collapsed;
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    // Enable chọn thời gian và nút tìm kiếm
                    TogglePopupButton.IsEnabled = true;
                }
                else
                {
                    if (currentSelectedPlaybackBox.IsPlaying)
                    {
                        pause_button.IsEnabled = true;
                        stop_button.IsEnabled = true;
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
                        CurrentTimePicker.IsEnabled = true;
                    }
                }
            }
        }

        public void HandleSelectLiveBox(int row_index, int column_index)
        {

            var index = 0;
            AllLiveBox.ForEach(livebox =>
            {
                if (livebox.row_index == row_index && livebox.column_index == column_index)
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#c00");
                    currentSelectLiveBox = livebox;
                    currentSelectLiveBoxIndex = index;
                }
                else
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                    //livebox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                }
                ++index;
            });
        }

        public void Initialize_TruckLiveBox()
        {
            var prevLiveBoxes = TruckLivePanel.Children.Cast<FiveTruckLiveBox>();
            if (prevLiveBoxes != null && prevLiveBoxes.Count() > 0)
            {
                prevLiveBoxes.ToList().ForEach(box =>
                {
                    box.Sn = "";
                    box.ClearLiveBox();
                });
            }
            if (TruckLiveBoxes.Count == 0)
            {
                for (int index = 0; index < TruckLiveNumberOfLiveBox; index++)
                {

                    var tempLiveBox = new LiveBoxInfo
                    {
                        Id = $"live_box_{index + 1}",
                        Status = LiveBoxStatus.FREE,
                    };
                    TruckLiveBoxes.Add(tempLiveBox);
                }
            }

        }
        private void AddTruckLiveBoxesToLayout()
        {
            TruckLiveScreenPanel.Children.Remove(TruckLivePanel);
            TruckLivePanel.RowDefinitions.Clear();
            TruckLivePanel.ColumnDefinitions.Clear();
            TruckLivePanel.Children.Clear();
            var index = 0;
            var row_index = 0;
            var column_index = 0;
            int numberOfColumn = 4;
            
            for (int i = 0; i < numberOfColumn; i++)
            {
                var gridRow = new System.Windows.Controls.RowDefinition();
                var columnRow = new System.Windows.Controls.ColumnDefinition();
                TruckLivePanel.RowDefinitions.Add(gridRow);
                TruckLivePanel.ColumnDefinitions.Add(columnRow);
            }
            AllTruckLiveBox.Clear();

            TruckLiveBoxes.ForEach(box => {
                FiveTruckLiveBox live = new FiveTruckLiveBox();
                live.Sn = box.Sn;
                live.ColIndex = column_index;
                live.RowIndex = row_index;
                live.Info = box;
                if (!string.IsNullOrEmpty(box.Sn))
                {
                    FiveTruckLiveBox activeLiveBox = this.ListActiveTruckLiveBox.FirstOrDefault<FiveTruckLiveBox>(x => x.Sn == box.Sn);
                    if (live != null)
                    {
                        live = activeLiveBox;
                    }
                }
                live.RowIndex = row_index;
                live.ColIndex = column_index;
                live.BoxIndex = this.TruckLivePanel.Children.Add(live);
                Grid.SetRow(live, row_index);
                Grid.SetColumn(live, column_index);
                this.AllTruckLiveBox.Add(live);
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
            TruckLiveScreenPanel.Children.Add(TruckLivePanel);
        }

        public void Initialize_LiveBox()
        {
            var prevLiveBoxes = LivePanel.Children.Cast<FiveLiveBox>();
            if (prevLiveBoxes != null && prevLiveBoxes.Count() > 0)
            {
                prevLiveBoxes.ToList().ForEach(box =>
                {
                    box.info.ProcessId = "";
                    box.info.Status = LiveBoxStatus.FREE;
                    box.ClearLiveBox();
                });
            }
            if (LiveBoxes.Count == 0)
            {
                for (int index = 0; index < LiveNumberOfLiveBox; index++)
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

        public void Initialize_PlaybackBox()
        {
            var prevPlaybackBoxes = PlaybackContentPanel.Children.Cast<FivePlaybackBox>();
            if (prevPlaybackBoxes != null && prevPlaybackBoxes.Count() > 0)
            {
                prevPlaybackBoxes.ToList().ForEach(box =>
                {
                    box.info.ProcessId = "";
                    box.ClearLiveBox();
                });
            }
            if (PlaybackBoxes.Count == 0)
            {
                for (int index = 0; index < PlaybackNumberOfLiveBox; index++)
                {

                    var tempLiveBox = new PlaybackBoxInfo
                    {
                        Id = $"playback_box_{index + 1}",
                    };
                    PlaybackBoxes.Add(tempLiveBox);
                }
            }

        }

        private void AddPlaybackBoxesToLayout()
        {
            PlaybackContentPanel.Children.Clear();
            PlaybackContentPanel.RowDefinitions.Clear();
            PlaybackContentPanel.ColumnDefinitions.Clear();
            var index = 0;
            var row_index = 0;
            var column_index = 0;
            int numberOfColumn = 3;
            for (int i = 0; i < numberOfColumn; i++)
            {
                var gridRow = new System.Windows.Controls.RowDefinition();
                var columnRow = new System.Windows.Controls.ColumnDefinition();
                PlaybackContentPanel.RowDefinitions.Add(gridRow);
                PlaybackContentPanel.ColumnDefinitions.Add(columnRow);
            }
            AllPlaybackBox.Clear();

            PlaybackBoxes.ForEach(box => {
                var liveBox = new FivePlaybackBox
                {
                    info = box,
                    column_index = column_index,
                    row_index = row_index
                };
                if (!string.IsNullOrEmpty(box.ProcessId))
                {
                    var hasActiveBox = ListActivePlayback.FirstOrDefault(x => x.info.ProcessId == box.ProcessId);
                    if (hasActiveBox != null)
                    {
                        liveBox = hasActiveBox;
                    }
                }
                liveBox.row_index = row_index;
                liveBox.column_index = column_index;
                liveBox.boxIndex = PlaybackContentPanel.Children.Add(liveBox);

                Grid.SetRow(liveBox, row_index);
                Grid.SetColumn(liveBox, column_index);
                AllPlaybackBox.Add(liveBox);
                ++index;
                ++column_index;
                if (index % numberOfColumn == 0)
                {
                    column_index = 0;
                    ++row_index;
                }
            });
        }

        private void AddLiveBoxesToLayout()
        {
            LiveScreenPanel.Children.Remove(LivePanel);
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            LivePanel.Children.Clear();
            var index = 0;
            var row_index = 0;
            var column_index = 0;
            int numberOfColumn = 0;
            if (LiveNumberOfLiveBox == 9)
            {
                numberOfColumn = 3;
            }
            else if (LiveNumberOfLiveBox == 16)
            {
                numberOfColumn = 4;
            }
            else if (LiveNumberOfLiveBox == 36)
            {
                numberOfColumn = 6;
            }
            else if (LiveNumberOfLiveBox == 64)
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
                var liveBox = new FiveLiveBox
                {
                    info = box,
                    column_index = column_index,
                    row_index = row_index
                };
                if (!string.IsNullOrEmpty(box.ProcessId))
                {
                    var hasActiveBox = ListActiveLiveBox.FirstOrDefault(x => x.info.ProcessId == box.ProcessId);
                    if (hasActiveBox != null)
                    {
                        liveBox = hasActiveBox;
                    }


                }
                liveBox.row_index = row_index;
                liveBox.column_index = column_index;
                liveBox.boxIndex = LivePanel.Children.Add(liveBox);

                Grid.SetRow(liveBox, row_index);
                Grid.SetColumn(liveBox, column_index);
                AllLiveBox.Add(liveBox);
                ++index;
                ++column_index;
                if (index % numberOfColumn == 0)
                {
                    column_index = 0;
                    ++row_index;
                }
            });
            LiveScreenPanel.Children.Add(LivePanel);
        }


        public void HandleRenderPlaybackTick()
        {
            if (this.tickRendered) return;

            PlaybackSelectRegion.SetSelectedContent();
            PlaybackSelectProvince.SetSelectedContent();
            PlaybackSelectStation.SetSelectedContent();

            TodayGuard = playBackProgressBar.Template.FindName("TodayGuard", playBackProgressBar) as Line;
            TrackCanvas = playBackProgressBar.Template.FindName("TrackCanvas", playBackProgressBar) as Canvas;
            TodayGuard.Visibility = Visibility.Visible;
            todayGuard_timer.Start();
            playBackProgressBar.Value = 0;
            play_button.Visibility = Visibility.Visible;
            play_button.IsEnabled = false;
            pause_button.Visibility = Visibility.Collapsed;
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
            this.tickRendered = true;
            var now = DateTime.Now;
            CurrentTimePicker.Value = new DateTime((int)now.Year, (int)now.Month, (int)now.Day, 0, 0, 0);
            SelectedDateText.Text = now.ToString("dd/MM/yyyy");
            DoSearchPlayback();
        }

        /// <summary>
        /// Sự kiện khi click vào tab
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// 
        private void TabButton_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button tabButton)
            {
                var tabKey = tabButton.Tag.ToString();
                if (tabKey == TabKey) return;
                switch (tabKey)
                {
                    case "LIVE":
                        // Active
                        LiveTabButton.Background = Helpers.HexToSolidColor("#069255");
                        LiveTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");
                        // InActive
                        PlaybackTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        PlaybackTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        TruckLiveTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        TruckLiveTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        LiveSearch.Visibility = Visibility.Visible;
                        PlaybackSearch.Visibility = Visibility.Collapsed;
                        TruckLiveSearch.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Visible;
                        PlaybackPage.Visibility = Visibility.Collapsed;
                        TruckLivePage.Visibility = Visibility.Collapsed;
                        break;
                    case "PLAY_BACK":
                        // Active
                        PlaybackTabButton.Background = Helpers.HexToSolidColor("#069255");
                        PlaybackTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");
                        // InActive
                        LiveTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        LiveTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        TruckLiveTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        TruckLiveTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        PlaybackSearch.Visibility = Visibility.Visible;
                        LiveSearch.Visibility = Visibility.Collapsed;
                        TruckLiveSearch.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Collapsed;
                        PlaybackPage.Visibility = Visibility.Collapsed;
                        TruckLivePage.Visibility = Visibility.Visible;

                        LiveStreamPage.Visibility = Visibility.Collapsed;
                        PlaybackPage.Visibility = Visibility.Visible;
                        TruckLivePage.Visibility = Visibility.Collapsed;
                        Task.Delay(500).ContinueWith(t =>
                        {
                            this.Dispatcher.BeginInvoke((Action)(() =>
                            {
                                HandleRenderPlaybackTick();
                            }));
                        });

                        break;
                    case "TRUCK_LIVE":
                        // Active
                        TruckLiveTabButton.Background = Helpers.HexToSolidColor("#069255");
                        TruckLiveTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");
                        // InActive
                        PlaybackTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        PlaybackTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        LiveTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        LiveTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        TruckLiveSearch.Visibility = Visibility.Visible;
                        PlaybackSearch.Visibility = Visibility.Collapsed;
                        LiveSearch.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Collapsed;
                        PlaybackPage.Visibility = Visibility.Collapsed;
                        TruckLivePage.Visibility = Visibility.Visible;
                        if (_isFirstLoadTruckLivePage) return;
                        Task.Delay(500).ContinueWith(t =>
                        {
                            this.Dispatcher.BeginInvoke((Action)(() =>
                            {
                                TruckLiveSelectRegion.SetSelectedContent();
                                TruckLiveSelectProvince.SetSelectedContent();
                                TruckLiveSelectStation.SetSelectedContent();
                                TruckLiveSelectPlate.SetSelectedContent();
                                TruckLiveSelectStatus.SetSelectedContent();
                                DoSearchTruckLive();
                            }));
                        });
                        break;
                    default:
                        break;
                }
                this.TabKey = tabKey;

            }
        }

        private void PlaybackMyDateTimePickerPopup_Closed(object sender, EventArgs e)
        {
            MyDatePickerMode = "dayMode";
            DayMode_Grid.Visibility = Visibility.Visible;
            MonthMode_Grid.Visibility = Visibility.Collapsed;
            CalendarViewDateTime = SelectedDateTime;
        }

        private void PlaybackMyDateTimePickerPopup_Opened(object sender, EventArgs e)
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

            //if (currentSelectedPlaybackBox != null && currentSelectedPlaybackBox.info != null
            //    && currentSelectedPlaybackBox.info.ChannelModel != null)
            //{
            //    HandleBrowseVideoStorageDvr(currentSelectedPlaybackBox.info.ChannelModel.Id, from, to);
            //}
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
                    });
                    play_button.Visibility = Visibility.Visible;
                    play_button.IsEnabled = true;
                    pause_button.Visibility = Visibility.Collapsed;
                    PlaySpeedComboBox.SelectedIndex = 3;
                    m_CurrentSpeed = 1;
                    if (currentSelectedPlaybackBox != null)
                    {
                        if (!string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId))
                        {
                            if (currentSelectedPlaybackBox.IsPlaying && (SelectedDateTime != currentSelectedPlaybackBox.searchDateTime))
                            {
                                currentSelectedPlaybackBox.HandleStop();
                                currentSelectedPlaybackBox.searchDateTime = SelectedDateTime;
                                play_button_Click("", new RoutedEventArgs());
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

        public void CloseAllLiveVideo_Click(FiveLiveBox liveBox)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Xác nhận tắt tất cả các Video đang xem ?", "", MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                if (liveBox != null && liveBox.IsFull)
                {
                    liveBox.HandleDoubleClickScreen();
                }
                currentSelectLiveBoxIndex = 0;
                ResetAllSelectedLiveChannel();
                HandleSelectLiveBox(0, 0);
            }
        }

        private void ResetAllSelectedLiveChannel()
        {

            AllLiveBox.ForEach(liveBox =>
            {
                if (!string.IsNullOrEmpty(liveBox.info.ProcessId) && liveBox.info.ChannelModel != null)
                {
                    liveBox.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                    liveBox.info.ChannelModel.IsChecked = false;
                    liveBox.ClearLiveBox();
                }
            });

            SelectedLiveChannels.Clear();
        }

        private void LiveTreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LiveStreamFetching)
            {
                MessageBox.Show("Đang lấy video livestream. Vui lòng thử lại sau.");
                return;
            }
            e.Handled = true;
            if(sender is ContentControl {  DataContext: StationModel selectedStation })
            {
                //if (selectedStation.IsLock && !MainWindow.Instance.IsSuperAdmin) return;
                openLiveChannelByDoubleClick = true;
                LiveStreamFetching = true;
                selectedStation.IsExpanded = true;
                var allLiveBoxes = AllLiveBox;
                if (currentSelectLiveBoxIndex == -1)
                    currentSelectLiveBoxIndex = 0;
                var channelIndex = 0;

                // Xóa Cam hiện tại
                List<Task> runTasks = new();
                selectedStation.Channels.ToList().ForEach((channel) =>
                {
                    var currentPlay = allLiveBoxes.FirstOrDefault(x => x.info.ProcessId == channel.Id);
                    if (currentPlay != null)
                    {
                        currentPlay.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                        currentPlay.info.ChannelModel.IsChecked = false;
                        SelectedLiveChannels.Remove(currentPlay.info.ChannelModel);
                        currentPlay.ClearLiveBox();
                    }
                });

                selectedStation.Channels.ToList().ForEach(x =>
                {
                    if (x.Parent != null)
                    {
                        _ = MainWindow.LoginWithHighLevelSecurityEx(new DvrDto()
                        {
                            PublicIp = x.Parent.public_ip,
                            Username = x.Parent.username,
                            Password = x.Parent.password,
                            LocalIp = x.Parent.local_ip,
                            PublicPortTcp = x.Parent.public_port_tcp,
                            LocalPortTcp = x.Parent.local_port_tcp,
                        });
                    }    
                });

                FiveLiveBox lastLiveBox = null;
                for (int i = currentSelectLiveBoxIndex; i < allLiveBoxes.Count; i++)
                {
                    var liveBox = allLiveBoxes[i];
                    lastLiveBox = liveBox;
                    if (channelIndex == selectedStation.Channels.Count)
                        break;
                    if (!string.IsNullOrEmpty(liveBox.info.ProcessId) || liveBox.RealPlayID != IntPtr.Zero)
                    {
                        liveBox.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                        liveBox.info.ChannelModel.IsChecked = false;
                        SelectedLiveChannels.Remove(liveBox.info.ChannelModel);
                        liveBox.ClearLiveBox();

                    }
                    var channel = selectedStation.Channels[channelIndex];
                    if (channel.IsLock == false || MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                    {
                        channel.LiveStatus = LiveStatus.LIVE;
                        channel.IsChecked = true;
                        liveBox.info.ProcessId = channel.Id;
                        liveBox.info.ChannelModel = channel;
                        SelectedLiveChannels.Add(channel);
                        var tsk = liveBox.RunEx();
                        runTasks.Add(tsk);
                    }
                    else
                    {
                        channel.IsEnable = false;
                    }
                    ++channelIndex;
                }

                if (lastLiveBox != null)
                {
                    HandleSelectLiveBox(lastLiveBox.row_index, lastLiveBox.column_index);
                }
                if (runTasks.Count > 0)
                {
                    Task.Factory.ContinueWhenAll(runTasks.ToArray(), (tasks) => LiveStreamFetching = false);
                }
                else
                {
                    LiveStreamFetching = false;
                }
                openLiveChannelByDoubleClick = false;
            }
        }

        private void PlaybackTreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (PlaybackStreamFetching)
            {
                MessageBox.Show("Đang lấy video livestream. Vui lòng chờ.");
                return;
            }
            e.Handled = true;
            var cc = (ContentControl)sender;
            if (cc != null)
            {

                var selectedStation = cc.DataContext as StationModel;
                //if (selectedStation.IsLock && !MainWindow.Instance.IsSuperAdmin) return;
                if (selectedStation != null)
                {
                    openPlaybackChannelByDoubleClick = true;
                    selectedStation.IsExpanded = true;

                    var allPlaybackBoxes = AllPlaybackBox;
                    if (currentSelectPlaybackBoxIndex == -1)
                        currentSelectPlaybackBoxIndex = 0;
                    var channelIndex = 0;

                    // Xóa Cam hiện tại
                    selectedStation.Channels.ToList().ForEach((channel) =>
                    {
                        var currentPlay = allPlaybackBoxes.FirstOrDefault(x => x.info.ProcessId == channel.Id);
                        if (currentPlay != null)
                        {
                            currentPlay.HandleStop();
                            currentPlay.ClearLiveBox();
                            SelectedPlaybackChannels.Remove(currentPlay.info.ChannelModel);
                        }
                    });
                    var listTask = new List<Task>();
                    FivePlaybackBox lastPlaybackBox = new();
                    for (int i = currentSelectPlaybackBoxIndex; i < allPlaybackBoxes.Count; i++)
                    {
                        var playBackBox = allPlaybackBoxes[i];
                        lastPlaybackBox = playBackBox;
                        if (channelIndex == selectedStation.Channels.Count)
                            break;
                        if (!string.IsNullOrEmpty(playBackBox.info.ProcessId))
                        {
                            playBackBox.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                            playBackBox.info.ChannelModel.IsChecked = false;
                            SelectedPlaybackChannels.Remove(playBackBox.info.ChannelModel);
                            playBackBox.ClearLiveBox();
                        }
                        var channel = selectedStation.Channels[channelIndex];
                        if (channel.IsLock == false || MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        {
                            channel.LiveStatus = LiveStatus.LIVE;
                            channel.IsChecked = true;
                            playBackBox.info.ProcessId = channel.Id;
                            playBackBox.info.ChannelModel = channel;
                            SelectedPlaybackChannels.Add(channel);
                            playBackBox.IsPlaying = false;
                            var dvrModel = channel.Parent;
                            var port = Convert.ToUInt16(dvrModel.public_port_tcp);
                            var deviceInfo = LoginDevice(dvrModel.public_ip, port, dvrModel.username, dvrModel.real_password);
                            if (IntPtr.Zero == deviceInfo.loginId)
                            {
                                if (dvrModel.local_port_tcp != null && dvrModel.local_ip.Length > 0)
                                {
                                    port = Convert.ToUInt16(dvrModel.local_port_tcp);
                                    deviceInfo = LoginDevice(dvrModel.local_ip, port, dvrModel.username, dvrModel.real_password);
                                }
                            }
                            if (deviceInfo.loginId != IntPtr.Zero)
                            {
                                var seekTime = playBackProgressBar.Value;
                                listTask.Add(Task.Run(() =>
                                {
                                    playBackBox.RunPlay(seekTime);
                                }).ContinueWith((t) =>
                                {
                                    Dispatcher.BeginInvoke((Action)(() =>
                                    {
                                        playBackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                                        playBackBox.HandlePlay();

                                    }));
                                }));

                            }
                        }
                        else
                        {
                            channel.IsEnable = false;
                        }
                        ++channelIndex;
                    }
                    Task.WhenAll(listTask.ToArray()).ContinueWith(t =>
                    {
                        Dispatcher.BeginInvoke((Action)(() =>
                        {
                            playBackProgressBar.IsEnabled = true;
                            CurrentTimePicker.IsEnabled = false;
                            HandleSelectPlaybackBox(lastPlaybackBox.row_index, lastPlaybackBox.column_index);
                            openPlaybackChannelByDoubleClick = false;
                        }));
                    });

                }
            }
        }

        private void LiveHandleChannelCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (openLiveChannelByDoubleClick) return;
            if(sender is CheckBox { DataContext : ChannelModel selectedChannel } cb)
            {
                if (selectedChannel.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false)
                {
                    selectedChannel.IsChecked = false;
                    return;
                }
                var freeLiveBox = AllLiveBox[currentSelectLiveBoxIndex];
                if (freeLiveBox.FetchingVideo)
                {
                    // Thằng này đang được lấy video, ai cho mày lấy tiếp, phải biết đợi cho nó chạy xong chú
                    MessageBox.Show("Đang lấy video livestream. Vui lòng thử lại sau.");
                    cb.IsChecked = false;
                    return;
                }
                selectedChannel.LiveStatus = LiveStatus.LIVE;

                var findedIndex = SelectedLiveChannels.FindIndex(x => x.Id == selectedChannel.Id);
                if (findedIndex == -1)
                {
                    SelectedLiveChannels.Add(selectedChannel);
                }
                else
                {
                    SelectedLiveChannels[findedIndex] = selectedChannel;
                }

                if (freeLiveBox.info != null && !string.IsNullOrEmpty(freeLiveBox.info.ProcessId))
                {
                    freeLiveBox.ClearLiveBox();
                }
                freeLiveBox.info.ProcessId = selectedChannel.Id;
                freeLiveBox.info.ChannelModel = selectedChannel;
                freeLiveBox.RunEx();
                var currentIndex = AllLiveBox.FindIndex(x => x.row_index == freeLiveBox.row_index && x.column_index == freeLiveBox.column_index);
                if (currentIndex < AllLiveBox.Count - 2)
                {
                    currentIndex += 1;
                }
                else
                {
                    currentIndex = AllLiveBox.Count - 1;
                }
                var nextLiveBox = AllLiveBox[currentIndex];
                HandleSelectLiveBox(nextLiveBox.row_index, nextLiveBox.column_index);
            }
        }

        private void LiveHandleChannelCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if ((sender as CheckBox)?.DataContext is ChannelModel selectedLiveChannel)
            {

                selectedLiveChannel.LiveStatus = LiveStatus.STAND_BY;
                var removeIndex = SelectedLiveChannels.FindIndex(x => x.Id == selectedLiveChannel.Id);
                if (removeIndex > -1)
                {
                    SelectedLiveChannels.RemoveAt(removeIndex);
                    var liveboxesNeedRemove = AllLiveBox.FindAll(x => x.info.ProcessId == selectedLiveChannel.Id);
                    liveboxesNeedRemove.ForEach(releaseLiveBox =>
                    {
                        if (releaseLiveBox != null)
                        {
                            releaseLiveBox.ClearLiveBox();
                        }
                    });
                }

            }
        }

        private void PlaybackHandleChannelCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (openPlaybackChannelByDoubleClick) return;
            var checkbox = sender as CheckBox;
            if (checkbox != null)
            {
                var selectedChannel = checkbox?.DataContext as ChannelModel;
                if (selectedChannel != null)
                {
                    if (selectedChannel.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                        MainWindow.Instance.IsBod == false)
                    {
                        selectedChannel.IsChecked = false;
                        return;
                    }
                    selectedChannel.LiveStatus = LiveStatus.LIVE;
                    var findedIndex = SelectedPlaybackChannels.FindIndex(x => x.Id == selectedChannel.Id);
                    if (findedIndex == -1)
                    {
                        SelectedPlaybackChannels.Add(selectedChannel);
                    }
                    else
                    {
                        SelectedPlaybackChannels[findedIndex] = selectedChannel;
                    }
                    var freePlaybackBox = AllPlaybackBox[currentSelectPlaybackBoxIndex];
                    if (freePlaybackBox.info != null && !string.IsNullOrEmpty(freePlaybackBox.info.ProcessId))
                    {
                        freePlaybackBox.ClearLiveBox();
                    }
                    freePlaybackBox.info.ProcessId = selectedChannel.Id;
                    freePlaybackBox.info.ChannelModel = selectedChannel;
                    freePlaybackBox.SetPlaying(false);

                    var dvrModel = currentSelectedPlaybackBox.info.ChannelModel.Parent;
                    var port = Convert.ToUInt16(dvrModel.public_port_tcp);
                    var deviceInfo = LoginDevice(dvrModel.public_ip, port, dvrModel.username, dvrModel.real_password);
                    if (IntPtr.Zero == deviceInfo.loginId)
                    {
                        if (dvrModel.local_port_tcp != null && dvrModel.local_ip.Length > 0)
                        {
                            port = Convert.ToUInt16(dvrModel.local_port_tcp);
                            deviceInfo = LoginDevice(dvrModel.local_ip, port, dvrModel.username, dvrModel.real_password);
                        }
                    }
                    if(deviceInfo.loginId != IntPtr.Zero)
                    {
                        var seekTime = playBackProgressBar.Value;
                        Task.Run(() =>
                        {
                            freePlaybackBox.RunPlay(seekTime);
                        }).ContinueWith((t)=>
                        {
                            Dispatcher.BeginInvoke((Action)(() =>
                            {
                                freePlaybackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                                freePlaybackBox.HandlePlay();
                                playBackProgressBar.IsEnabled = true;
                                CurrentTimePicker.IsEnabled = false;
                            }));
                        });
                        
                    }

                    var currentIndex = AllPlaybackBox.FindIndex(x => x.row_index == freePlaybackBox.row_index && x.column_index == freePlaybackBox.column_index);
                    if (currentIndex < AllPlaybackBox.Count - 2)
                    {
                        currentIndex += 1;
                    }
                    else
                    {
                        currentIndex = AllPlaybackBox.Count - 1;
                    }
                    var nextPlaybackBox = AllPlaybackBox[currentIndex];
                    HandleSelectPlaybackBox(nextPlaybackBox.row_index, nextPlaybackBox.column_index);
                }
            }

        }

        private void PlaybackHandleChannelCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var selectedChannel = (sender as CheckBox)?.DataContext as ChannelModel;
            if (selectedChannel != null)
            {

                var allPlaybackBoxes = AllPlaybackBox;
                selectedChannel.LiveStatus = LiveStatus.STAND_BY;
                var removeIndex = SelectedPlaybackChannels.FindIndex(x => x.Id == selectedChannel.Id);
                if (removeIndex > -1)
                {
                    SelectedPlaybackChannels.RemoveAt(removeIndex);
                    if (SelectedPlaybackChannels.Count == 0)
                    {
                        play_button.IsEnabled = false;
                        stop_button.IsEnabled = false;
                        play_button.Visibility = Visibility.Visible;
                        pause_button.IsEnabled = false;
                        pause_button.Visibility = Visibility.Collapsed;
                        Dispatcher.Invoke(() => {
                            TrackCanvas.Children.Clear();
                            TrackCanvas.Children.Add(TodayGuard);
                        });
                    }
                    allPlaybackBoxes.FindAll(x => x.info.ProcessId == selectedChannel.Id).ForEach(releaseLiveBox => {
                        if (releaseLiveBox != null)
                        {
                            releaseLiveBox.ClearLiveBox();
                        }
                    });

                }
                var temList = new List<ChannelModel>();

                SelectedPlaybackChannels.ForEach(channel =>
                {
                    var temp = new ChannelModel()
                    {
                        Id = channel.Id,
                        Channel_No = channel.Channel_No,
                        Channel_Name = $"{channel.Channel_Name} ({channel.Parent.dvr_name})",
                        Parent = channel.Parent,
                    };
                    temList.Add(temp);
                });
            }
        }


        public void CloseAllPlaybackVideo_Click(FivePlaybackBox playbackBox)
        {
            MessageBoxResult messageBoxResult = MessageBox.Show("Xác nhận tắt tất cả các Video đang xem ?", "", MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                if (playbackBox != null && playbackBox.IsFull)
                {
                    playbackBox.HandleDoubleClickScreen();
                }
                currentSelectPlaybackBoxIndex = 0;
                ResetAllSelectedPlaybackChannel();
                HandleSelectPlaybackBox(0, 0);
            }
        }
        private void ResetAllSelectedPlaybackChannel()
        {
            var allPlaybackBoxes = AllPlaybackBox;

            allPlaybackBoxes.ForEach(playbackBox =>
            {
                playbackBox.ClearLiveBox();
            });
            SelectedPlaybackChannels.Clear();
        }


        private void DoSearchTruckLive()
        {
            var selectedRegions = TruckLiveSelectRegion.SelectedValues;
            var selectedProvinces = TruckLiveSelectProvince.SelectedValues;
            var selectedStations = TruckLiveSelectStation.SelectedValues;
            var selectedPlates = TruckLiveSelectPlate.SelectedValues;
            var selectedStatuses = TruckLiveSelectStatus.SelectedValues;
            Offset = 1;
            TruckLiveSearchDvrButton.IsEnabled = false;
            HandleBrowseListTruckCamera(selectedRegions, selectedProvinces, selectedStations, selectedPlates, selectedStatuses);
        }

        private void DoSearchLive()
        {
            var selectedRegions = LiveSelectRegion.SelectedValues;
            var selectedProvinces = LiveSelectProvince.SelectedValues; 
            var selectedStations = LiveSelectStation.SelectedValues;
            Offset = 1;
            LiveSearchDvrButton.IsEnabled = false;
            HandleBrowseListDvrLive(selectedRegions, selectedProvinces, selectedStations);
        }

        private void DoSearchPlayback()
        {
            var selectedRegions = PlaybackSelectRegion.SelectedValues;
            var selectedProvinces = PlaybackSelectProvince.SelectedValues;
            var selectedStations = PlaybackSelectStation.SelectedValues;
            Offset = 1;
            PlaybackSearchDvrButton.IsEnabled = false;
            HandleBrowseListDvrLive(selectedRegions, selectedProvinces, selectedStations);
        }

        public async void HandleBrowseStaticData()
        {
            var result = await MainWindow.Instance.CameraService.GetInspectionStations();
            this.LiveSelectRegion.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Areas.Select(x => new DataSourceItemModel { Label = x.AreaName, Value = x.AreaId, IsSelected = false }));
            this.PlaybackSelectRegion.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Areas.Select(x => new DataSourceItemModel { Label = x.AreaName, Value = x.AreaId, IsSelected = false }));
            this.TruckLiveSelectRegion.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Areas.Select(x => new DataSourceItemModel { Label = x.AreaName, Value = x.AreaId, IsSelected = false }));

            this.LiveSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Provinces.Select(x => new DataSourceItemModel { Label = x.ProvinceName, Value = x.ProvinceId, IsSelected = false }));
            this.PlaybackSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Provinces.Select(x => new DataSourceItemModel { Label = x.ProvinceName, Value = x.ProvinceId, IsSelected = false }));
            this.TruckLiveSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Provinces.Select(x => new DataSourceItemModel { Label = x.ProvinceName, Value = x.ProvinceId, IsSelected = false }));

            this.LiveSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Stations.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false }));
            this.PlaybackSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Stations.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false }));
            this.TruckLiveSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Data.Stations.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false }));


            var resultPlates = await MainWindow.Instance.TrackerService.GetListLicensePlate();
            if (resultPlates == null || !resultPlates.Success) return;
            this.TruckLiveSelectPlate.ItemsSource = new ObservableCollection<DataSourceItemModel>(resultPlates.Data.Select(x => new DataSourceItemModel { Label = x, Value = x, IsSelected = false }));
            DataSourceItemModel truckOnlineStatus = new() { Label = "Online", Value = "1", IsSelected = true };
            DataSourceItemModel truckOfflineStatus = new() { Label = "Offline", Value = "0", IsSelected = false };
            this.TruckLiveSelectStatus.ItemsSource = new ObservableCollection<DataSourceItemModel>()
            {
                truckOnlineStatus, truckOfflineStatus
            };
            this.TruckLiveSelectStatus.IsSingle = true;
            this.TruckLiveSelectStatus.SelectedValues.Add(truckOnlineStatus);
        }

        public async void HandleBrowseListDvrLive(List<DataSourceItemModel> selectedRegions, List<DataSourceItemModel> selectedProvinces, List<DataSourceItemModel> stationModels)
        {
            if (selectedRegions.Count == 0 && selectedProvinces.Count == 0 && stationModels.Count == 0)
            {
                if (this.TabKey == "LIVE")
                {
                    this.ListLiveTreeView.ItemsSource = new List<ProvinceModel>();
                    LiveNoData.Visibility = Visibility.Visible;
                }
                else if (this.TabKey == "PLAY_BACK")
                {
                    this.ListPlaybackTreeView.ItemsSource = new List<ProvinceModel>();
                    PlaybackNoData.Visibility = Visibility.Visible;
                }
                return;
            }

            var stationQuery = "";
            var regionQuery = "";
            var provinceQuery = "";
            if (stationModels.Count > 0)
            {
                stationQuery = "";
                var index = 0;
                stationModels.ForEach(station =>
                {
                    if (index < stationModels.Count - 1)
                    {
                        stationQuery += $"{station.Value},";

                    }
                    else
                    {
                        stationQuery += $"{station.Value}";
                    }
                    ++index;
                });
            }
            if (selectedRegions.Count > 0)
            {
                regionQuery = "";
                var index = 0;
                selectedRegions.ForEach(region =>
                {
                    if (index < selectedRegions.Count - 1)
                    {
                        regionQuery += $"{region.Value},";

                    }
                    else
                    {
                        regionQuery += $"{region.Value}";
                    }
                    ++index;
                });
            }
            if (selectedProvinces.Count > 0)
            {
                provinceQuery = "";
                var index = 0;
                selectedProvinces.ForEach(province =>
                {
                    if (index < selectedProvinces.Count - 1)
                    {
                        provinceQuery += $"{province.Value},";

                    }
                    else
                    {
                        provinceQuery += $"{province.Value}";
                    }
                    ++index;
                });
            }


            if (this.TabKey == "LIVE")
            {
                LiveLoadingDvr.Visibility = Visibility.Visible;
                LiveNoData.Visibility = Visibility.Collapsed;
            }
            else if (this.TabKey == "PLAY_BACK")
            {
                PlaybackLoadingDvr.Visibility = Visibility.Visible;
                PlaybackNoData.Visibility = Visibility.Collapsed;
            }

            
            try
            {
                var result = await MainWindow.Instance.CameraService.GetInspectionDvrAttachChannel(regionQuery, provinceQuery, stationQuery);
                if (result is { Data: { } })
                {
                    if (this.TabKey == "LIVE")
                    {
                        UpdateUiListDvrLive(result.Data);
                    }
                    else if (this.TabKey == "PLAY_BACK")
                    {
                        UpdateUiListDvrPlayback(result.Data);
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                LiveLoadingDvr.Visibility = Visibility.Collapsed;
                LiveSearchDvrButton.IsEnabled = true;
                PlaybackLoadingDvr.Visibility = Visibility.Collapsed;
                PlaybackSearchDvrButton.IsEnabled = true;
            }

        }

        private void UpdateUiListDvrPlayback(List<DvrDto> dvrDtos)
        {
            var listDvr = MainWindow.Instance.FromDvrs(dvrDtos);
            if (listDvr.Count == 0)
            {
                PlaybackNoData.Visibility = Visibility.Visible;
            }
            else
            {
                PlaybackNoData.Visibility = Visibility.Collapsed;
            }
            var oldList = PlaybackStationTrees.ToList();
            PlaybackStationTrees.Clear();
            var listDvrGroupByStationId = listDvr.GroupBy(x => x.station_id);
            var stationKeys = listDvrGroupByStationId.Select(x => x.Key.ToString());
            var currentListProvince = new List<ProvinceModel>();
            foreach (var group in listDvrGroupByStationId)
            {
                var station_id = group.Key.ToString();
                var findedProvince = MainWindow.ListStationDict[station_id.ToString()].Province;
                currentListProvince.Add(findedProvince);
                var oldProvince = oldList.FirstOrDefault(x => x.ProvinceId == findedProvince.ProvinceId);
                var listDvrInStation = group.ToList();
                var station = new StationModel
                {
                    station_id = station_id.ToString(),
                    station_name = listDvrInStation.First().station_name,
                    Channels = new ()
                };
                StationModel oldStation = null;
                if (oldProvince != null)
                {
                    oldStation = oldProvince.Stations.FirstOrDefault(x => x.station_id == station_id);
                    if (oldStation != null)
                    {
                        station.IsExpanded = oldStation.IsExpanded;
                    }
                }

                listDvrInStation.ForEach(dvr =>
                {
                    var statusMessage = Helpers.GetDvrStatus(dvr.status);
                    var lastOnlineTime = "";
                    if (dvr.latest_online != null)
                    {
                        lastOnlineTime = Helpers.GetLastOnlineStr(dvr.latest_online.Value);
                    }
                    dvr.DvrNameDisplay = $"{dvr.dvr_name} [{dvr.Channels.Count}] / {statusMessage}";
                    if (!string.IsNullOrEmpty(lastOnlineTime))
                    {
                        dvr.DvrNameDisplay += lastOnlineTime;
                    }
                    if (string.IsNullOrEmpty(dvr.password))
                    {
                        dvr.real_password = "";
                    }
                    else
                    {
                        var real_password = "";
                        if (MainWindow.PasswordVault.ContainsKey(dvr.password))
                        {
                            real_password = MainWindow.PasswordVault[dvr.password];
                        }
                        else
                        {
                            real_password = Helpers.Decrypt(dvr.password);
                            MainWindow.PasswordVault.AddOrUpdate(dvr.password, real_password, (s, s1) => real_password);
                        }
                        dvr.real_password = real_password;

                    }
                    dvr.Channels.ForEach((channel) =>
                    {
                        ChannelModel findedChannel = null;
                        if (oldStation != null)
                        {
                            findedChannel = oldStation.Channels.FirstOrDefault(x => x.Id == channel.Id);
                        }
                        channel.Parent = dvr;
                        channel.Channel_No = channel.Channel_No;
                        channel.CameraStatus = channel.Status == 1 ? "VideoSolid" : "BanSolid";
                        channel.IsOverview = channel.ChannelTypes.Contains(ChannelType.OVERVIEW) ? 1 : 0;
                        channel.IsAccounting = channel.ChannelTypes.Contains(ChannelType.ACCOUNTING) ? 1 : 0;
                        channel.Description = channel.Status == 1 ? "Đang online" : "Đang offline";
                        channel.LockFlag = dvr.lock_flg;
                        if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                        {
                            channel.IsEnable = true;
                        }
                        else
                        {
                            channel.IsEnable = channel.LockFlag == 0 ? true : false;
                            channel.ChannelNameForeGround = dvr.lock_flg == 1 ? Helpers.HexToSolidColor("#a9a9a9") : Helpers.HexToSolidColor("#000000");
                        }
                        channel.IsLockKind = channel.LockFlag == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                        channel.IsLock = channel.LockFlag == 1;
                        if (findedChannel != null)
                        {
                            channel.IsChecked = findedChannel.IsChecked;
                            channel.LiveStatus = findedChannel.LiveStatus;
                            channel.IsExpanded = false;
                            if (channel.IsChecked)
                            {

                                var searchIndex = AllPlaybackBox.FindIndex(x => x.info.ChannelModel != null && x.info.ChannelModel.Id == channel.Id);
                                if (searchIndex > -1)
                                {
                                    AllPlaybackBox[searchIndex].info.ChannelModel = channel;
                                }
                            }

                        }
                    });
                    dvr.Channels = dvr.Channels.OrderBy(x => x.Channel_No).ToList();
                    var listChannel = station.Channels.ToList();
                    listChannel.AddRange(dvr.Channels);
                    station.Channels = listChannel;
                });
                if (oldProvince == null)
                {
                    var added = new ProvinceModel { ProvinceId = findedProvince.ProvinceId, ProvinceName = findedProvince.ProvinceName, Region = findedProvince.Region };
                    var findedProvinceInTree = PlaybackStationTrees.FirstOrDefault(x => x.ProvinceId == added.ProvinceId);
                    if (findedProvinceInTree == null)
                    {
                        added.Stations = new() { station };
                        PlaybackStationTrees.Add(added);
                    }
                    else
                    {
                        findedProvinceInTree.Stations.Add(station);
                    }

                }
                else
                {
                    var findedStationIndex = oldProvince.Stations.ToList().FindIndex(x => x.station_id == station_id.ToString());
                    if (findedStationIndex > -1)
                    {
                        oldProvince.Stations[findedStationIndex] = station;
                    }
                    else
                    {
                        oldProvince.Stations.Add(station);

                    }
                    var findedProvinceInTree = PlaybackStationTrees.FirstOrDefault(x => x.ProvinceId == oldProvince.ProvinceId);
                    if (findedProvinceInTree == null)
                    {
                        PlaybackStationTrees.Add(oldProvince);
                    }
                    else
                    {
                        findedProvinceInTree = oldProvince;
                    }
                }
            }

            var flatChannels = new List<ChannelModel>();
            listDvr.ForEach(x =>
            {
                x.Channels.ForEach(y =>
                {
                    flatChannels.Add(y);
                });
            });
            for (int i = 0; i < oldList.Count; i++)
            {
                var x = oldList[i];
                var isHasProvince = currentListProvince.Find(pro => pro.ProvinceId == x.ProvinceId);
                if (isHasProvince == null)
                {
                    PlaybackStationTrees.Remove(x);
                }
                else
                {
                    x.Stations.ToList().ForEach(station =>
                    {
                        var isHasStation = stationKeys.FirstOrDefault(stationId => stationId == station.station_id);
                        if (isHasStation == null)
                        {
                            x.Stations.Remove(station);
                        }
                        else
                        {
                            station.Channels.ToList().ForEach(channel =>
                            {
                                var isHasChannel = flatChannels.FirstOrDefault(x => x.Id == channel.Id);
                                if (isHasChannel == null)
                                {
                                    station.Channels.Remove(channel);
                                }
                            });
                        }
                    });
                }
            }

            var ordered = PlaybackStationTrees.OrderBy(x => x.ProvinceName).ToList();
            ordered.ForEach(x => {
                x.Stations = x.Stations.OrderBy(st => st.station_name).ToList();
            });
            if (ordered.Count > 0)
            {
                ordered[0].IsExpanded = true;
            }
            ListPlaybackTreeView.ItemsSource = ordered;
        }


        private void UpdateUiListDvrLive(List<DvrDto> dvrDtos)
        {
            Dispatcher.Invoke(() =>
            {
                var listDvr = MainWindow.Instance.FromDvrs(dvrDtos);

                if (listDvr.Count == 0)
                {
                    LiveNoData.Visibility = Visibility.Visible;
                }
                else
                {
                    LiveNoData.Visibility = Visibility.Collapsed;
                }
                var oldList = LiveStationTrees.ToList();
                LiveStationTrees.Clear();
                var listDvrGroupByStationId = listDvr.GroupBy(x => x.station_id);
                var stationKeys = listDvrGroupByStationId.Select(x => x.Key.ToString());
                var currentListProvince = new List<ProvinceModel>();
                foreach (var group in listDvrGroupByStationId)
                {
                    var station_id = group.Key.ToString();
                    var findedProvince = MainWindow.ListStationDict[station_id.ToString()].Province;
                    currentListProvince.Add(findedProvince);
                    var oldProvince = oldList.FirstOrDefault(x => x.ProvinceId == findedProvince.ProvinceId);
                    var listDvrInStation = group.ToList();
                    var station = new StationModel
                    {
                        station_id = station_id.ToString(),
                        station_name = listDvrInStation.First().station_name,
                        Channels = new()
                    };
                    StationModel oldStation = null;
                    if (oldProvince != null)
                    {
                        oldStation = oldProvince.Stations.FirstOrDefault(x => x.station_id == station_id);
                        if (oldStation != null)
                        {
                            station.IsExpanded = oldStation.IsExpanded;
                        }
                    }
                    listDvrInStation.ForEach(dvr =>
                    {
                        var statusMessage = Helpers.GetDvrStatus(dvr.status);
                        var lastOnlineTime = "";
                        if (dvr.latest_online != null)
                        {
                            lastOnlineTime = Helpers.GetLastOnlineStr(dvr.latest_online.Value);
                        }
                        dvr.DvrNameDisplay = $"{dvr.dvr_name} [{dvr.Channels.Count}] / {statusMessage}";
                        if (!string.IsNullOrEmpty(lastOnlineTime))
                        {
                            dvr.DvrNameDisplay += lastOnlineTime;
                        }
                        if (string.IsNullOrEmpty(dvr.password))
                        {
                            dvr.real_password = "";
                        }
                        else
                        {
                            var real_password = "";
                            if (MainWindow.PasswordVault.ContainsKey(dvr.password))
                            {
                                real_password = MainWindow.PasswordVault[dvr.password];
                            }
                            else
                            {
                                real_password = Helpers.Decrypt(dvr.password);
                                MainWindow.PasswordVault.AddOrUpdate(dvr.password, real_password, (s, s1) => real_password);
                            }
                            dvr.real_password = real_password;

                        }
                        dvr.Channels.ForEach((channel) =>
                        {
                            ChannelModel findedChannel = null;
                            if (oldStation != null)
                            {
                                findedChannel = oldStation.Channels.FirstOrDefault(x => x.Id == channel.Id);
                            }
                            channel.Parent = dvr;
                            channel.Channel_No = channel.Channel_No;
                            channel.CameraStatus = channel.Status == 1 ? "VideoSolid" : "BanSolid";
                            channel.IsOverview = channel.ChannelTypes.Contains(ChannelType.OVERVIEW) ? 1 : 0;
                            channel.IsAccounting = channel.ChannelTypes.Contains(ChannelType.ACCOUNTING) ? 1 : 0;
                            channel.Description = channel.Status == 1 ? "Đang online" : "Đang offline";
                            channel.LockFlag = dvr.lock_flg;
                            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                            {
                                channel.IsEnable = true;
                            }
                            else
                            {
                                channel.IsEnable = channel.LockFlag == 0 ? true : false;
                                channel.ChannelNameForeGround = dvr.lock_flg == 1 ? Helpers.HexToSolidColor("#a9a9a9") : Helpers.HexToSolidColor("#000000");

                            }
                            channel.IsLockKind = channel.LockFlag == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                            channel.IsLock = channel.LockFlag == 1;
                            if (findedChannel != null)
                            {
                                channel.IsChecked = findedChannel.IsChecked;
                                channel.LiveStatus = findedChannel.LiveStatus;
                                if (channel.IsChecked)
                                {

                                    var searchIndex = AllLiveBox.FindIndex(x => x.info.ChannelModel != null && x.info.ChannelModel.Id == channel.Id);
                                    if (searchIndex > -1)
                                    {
                                        AllLiveBox[searchIndex].info.ChannelModel = channel;
                                    }
                                }

                            }
                        });
                        dvr.Channels = dvr.Channels.OrderBy(x => x.Channel_No).ToList();
                        var listChannel = station.Channels.ToList();
                        listChannel.AddRange(dvr.Channels);
                        station.Channels = listChannel;
                    });
                    if (oldProvince == null)
                    {
                        var added = new ProvinceModel { ProvinceId = findedProvince.ProvinceId, ProvinceName = findedProvince.ProvinceName, Region = findedProvince.Region };
                        var findedProvinceInTree = LiveStationTrees.FirstOrDefault(x => x.ProvinceId == added.ProvinceId);
                        if (findedProvinceInTree == null)
                        {
                            added.Stations = new() { station };
                            LiveStationTrees.Add(added);
                        }
                        else
                        {
                            findedProvinceInTree.Stations.Add(station);
                        }

                    }
                    else
                    {
                        var findedStationIndex = oldProvince.Stations.ToList().FindIndex(x => x.station_id == station_id.ToString());
                        if (findedStationIndex > -1)
                        {
                            oldProvince.Stations[findedStationIndex] = station;
                        }
                        else
                        {
                            oldProvince.Stations.Add(station);

                        }
                        var findedProvinceInTree = LiveStationTrees.FirstOrDefault(x => x.ProvinceId == oldProvince.ProvinceId);
                        if (findedProvinceInTree == null)
                        {
                            LiveStationTrees.Add(oldProvince);
                        }
                        else
                        {
                            findedProvinceInTree = oldProvince;
                        }
                    }
                }

                var flatChannels = new List<ChannelModel>();
                listDvr.ForEach(x =>
                {
                    x.Channels.ForEach(y =>
                    {
                        flatChannels.Add(y);
                    });
                });
                for (int i = 0; i < oldList.Count; i++)
                {
                    var x = oldList[i];
                    var isHasProvince = currentListProvince.Find(pro => pro.ProvinceId == x.ProvinceId);
                    if (isHasProvince == null)
                    {
                        LiveStationTrees.Remove(x);
                    }
                    else
                    {
                        x.Stations.ToList().ForEach(station =>
                        {
                            var isHasStation = stationKeys.FirstOrDefault(stationId => stationId == station.station_id);
                            if (isHasStation == null)
                            {
                                x.Stations.Remove(station);
                            }
                            else
                            {
                                station.Channels.ToList().ForEach(channel =>
                                {
                                    var isHasChannel = flatChannels.FirstOrDefault(x => x.Id == channel.Id);
                                    if (isHasChannel == null)
                                    {
                                        station.Channels.Remove(channel);
                                    }
                                });
                            }
                        });
                    }
                }

                var ordered = LiveStationTrees.OrderBy(x => x.ProvinceName).ToList();
                ordered.ForEach(x => {
                    x.Stations = x.Stations.OrderBy(st => st.station_name).ToList();
                });
                if (ordered.Count > 0)
                {
                    ordered[0].IsExpanded = true;
                }
                ListLiveTreeView.ItemsSource = ordered;
            });
        }


        private void UpdateUiListDvrTruckLive(List<TruckCameraModel> truckCameraModels)
        {
            Dispatcher.Invoke(() =>
            {
                if (truckCameraModels.Count == 0)
                {
                    TruckLiveNoData.Visibility = Visibility.Visible;
                }
                else
                {
                    TruckLiveNoData.Visibility = Visibility.Collapsed;
                }
                var oldList = TruckLiveStationTrees.ToList();
                TruckLiveStationTrees.Clear();
                var listCameraGroupByStationId = truckCameraModels.GroupBy(x => x.StationId);
                var stationKeys = listCameraGroupByStationId.Select(x => x.Key.ToString());
                var currentListProvince = new List<ProvinceModel>();
                foreach (var group in listCameraGroupByStationId)
                {
                    var station_id = group.Key.ToString();
                    var findedProvince = MainWindow.ListStationDict[station_id.ToString()].Province;
                    currentListProvince.Add(findedProvince);
                    var oldProvince = oldList.FirstOrDefault(x => x.ProvinceId == findedProvince.ProvinceId);
                    var listTruckCameraInStation = group.ToList();
                    var station = new StationModel
                    {
                        station_id = station_id.ToString(),
                        station_name = listTruckCameraInStation.First().StationName,
                        TruckCameras = new()
                    };
                    StationModel oldStation = null;
                    if (oldProvince != null)
                    {
                        oldStation = oldProvince.Stations.FirstOrDefault(x => x.station_id == station_id);
                        if (oldStation != null)
                        {
                            station.IsExpanded = oldStation.IsExpanded;
                        }
                    }
                    listTruckCameraInStation.ForEach(truckCamera =>
                    {
                        TruckCameraModel findedTruckCamera = null;
                        if (oldStation != null)
                        {
                            findedTruckCamera = oldStation.TruckCameras.FirstOrDefault(x => x.Sn == truckCamera.Sn);
                        }
                        if (findedTruckCamera != null)
                        {
                            truckCamera.IsChecked = findedTruckCamera.IsChecked;
                            truckCamera.LiveStatus = findedTruckCamera.LiveStatus;
                            if (MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                            {
                                truckCamera.IsEnableCheckbox = true;
                            }
                            else
                            {
                                truckCamera.IsEnableCheckbox = truckCamera.lock_flg == 0 ? true : false;
                                truckCamera.ChannelNameForeGround = truckCamera.lock_flg == 1 ? Helpers.HexToSolidColor("#a9a9a9") : Helpers.HexToSolidColor("#000000");

                            }
                            if (truckCamera.IsChecked)
                            {
                                var searchIndex = AllTruckLiveBox.FindIndex(x => x.TruckCameraModel != null && x.TruckCameraModel.Sn == truckCamera.Sn);
                                if (searchIndex > -1)
                                {
                                    AllTruckLiveBox[searchIndex].TruckCameraModel = truckCamera;
                                }
                            }

                        }
                        listTruckCameraInStation = listTruckCameraInStation.OrderBy(x => x.CameraName).ToList();
                        station.TruckCameras = listTruckCameraInStation;
                        truckCamera.IsLockKind = truckCamera.lock_flg == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                        truckCamera.IsLock = truckCamera.lock_flg == 1;
                    });
                    if (oldProvince == null)
                    {
                        var added = new ProvinceModel { ProvinceId = findedProvince.ProvinceId, ProvinceName = findedProvince.ProvinceName, Region = findedProvince.Region };
                        var findedProvinceInTree = TruckLiveStationTrees.FirstOrDefault(x => x.ProvinceId == added.ProvinceId);
                        if (findedProvinceInTree == null)
                        {
                            added.Stations = new() { station };
                            TruckLiveStationTrees.Add(added);
                        }
                        else
                        {
                            findedProvinceInTree.Stations.Add(station);
                        }

                    }
                    else
                    {
                        var findedStationIndex = oldProvince.Stations.ToList().FindIndex(x => x.station_id == station_id.ToString());
                        if (findedStationIndex > -1)
                        {
                            oldProvince.Stations[findedStationIndex] = station;
                        }
                        else
                        {
                            oldProvince.Stations.Add(station);

                        }
                        var findedProvinceInTree = TruckLiveStationTrees.FirstOrDefault(x => x.ProvinceId == oldProvince.ProvinceId);
                        if (findedProvinceInTree == null)
                        {
                            TruckLiveStationTrees.Add(oldProvince);
                        }
                        else
                        {
                            findedProvinceInTree = oldProvince;
                        }
                    }
                }

                for (int i = 0; i < oldList.Count; i++)
                {
                    var x = oldList[i];
                    var isHasProvince = currentListProvince.Find(pro => pro.ProvinceId == x.ProvinceId);
                    if (isHasProvince == null)
                    {
                        TruckLiveStationTrees.Remove(x);
                    }
                    else
                    {
                        x.Stations.ToList().ForEach(station =>
                        {
                            var isHasStation = stationKeys.FirstOrDefault(stationId => stationId == station.station_id);
                            if (isHasStation == null)
                            {
                                x.Stations.Remove(station);
                            }
                            else
                            {
                                station.TruckCameras.ToList().ForEach(channel =>
                                {
                                    var isHasChannel = truckCameraModels.FirstOrDefault(x => x.Sn == channel.Sn);
                                    if (isHasChannel == null)
                                    {
                                        station.TruckCameras.Remove(channel);
                                    }
                                });
                            }
                        });
                    }
                }

                var ordered = TruckLiveStationTrees.OrderBy(x => x.ProvinceName).ToList();
                ordered.ForEach(x => {
                    x.Stations = x.Stations.OrderBy(st => st.station_name).ToList();
                });
                if (ordered.Count > 0)
                {
                    ordered[0].IsExpanded = true;
                }
                TruckListLiveTreeView.ItemsSource = ordered;
            });
            
        }


        private void LiveSearchDvrButton_Click(object sender, RoutedEventArgs e)
        {
            DoSearchLive();
        }

        private void PlaybackSearchDvrButton_Click(object sender, RoutedEventArgs e)
        {
            DoSearchPlayback();
        }


        public DeviceInfo LoginDevice(string ip, ushort port, string username, string password)
        {
            var dvrKey = $"{ip}_{port}";
            DeviceInfo deviceInfo;
            var isExist = MainWindow.DvrLoginDict.ContainsKey(dvrKey);
            if (isExist)
            {
                return MainWindow.DvrLoginDict[dvrKey];

            }
            var m_DeviceInfo = new NET_DEVICEINFO_Ex();
            var m_LoginID = NETClient.LoginWithHighLevelSecurity(ip, port, username, password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
            if (IntPtr.Zero == m_LoginID)
            {
                return new DeviceInfo();
            }
            deviceInfo = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
            isExist = MainWindow.DvrLoginDict.ContainsKey(dvrKey);
            if (isExist)
            {
                MainWindow.DvrLoginDict[dvrKey] = deviceInfo;
            }
            else
            {
                MainWindow.DvrLoginDict.Add(dvrKey, deviceInfo);
            }
            return deviceInfo;
        }

        private void play_button_Click(object sender, RoutedEventArgs e)
        {
            isPause = false;
            if (SelectedPlaybackChannels.Count == 0)
            {
                CurrentTimePicker.IsEnabled = true;
                MessageBox.Show("Vui lòng chọn ít nhất 1 camera.");
                return;
            }
            var seekTime = playBackProgressBar.Value;
            var allPlaybackBoxes = AllPlaybackBox;
            if (currentSelectedPlaybackBox == null || string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId)) return;

            var selectedDate = currentSelectedPlaybackBox.searchDateTime;
            playBackProgressBar.IsEnabled = false;
            Task.Run(() =>
            {
                var dvrModel = currentSelectedPlaybackBox.info.ChannelModel.Parent;
                var port = Convert.ToUInt16(dvrModel.public_port_tcp);
                var deviceInfo = LoginDevice(dvrModel.public_ip, port, dvrModel.username, dvrModel.real_password);
                if (IntPtr.Zero == deviceInfo.loginId)
                {
                    if (dvrModel.local_port_tcp != null && dvrModel.local_ip.Length > 0)
                    {
                        port = Convert.ToUInt16(dvrModel.local_port_tcp);
                        deviceInfo = LoginDevice(dvrModel.local_ip, port, dvrModel.username, dvrModel.real_password);
                    }
                }
            }).ContinueWith(t =>
            {
                currentSelectedPlaybackBox.RunPlay(seekTime);
                currentSelectedPlaybackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                currentSelectedPlaybackBox.HandlePlay();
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
            });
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
            currentSelectedPlaybackBox.HandlePause();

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
                    if (currentSelectedPlaybackBox != null && string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId) == false)
                    {
                        currentSelectedPlaybackBox.HandleSetSpeed(m_CurrentSpeed, m_type, m_times);
                        currentSelectedPlaybackBox.HandlePause();
                        if (isPause == false)
                        {
                            currentSelectedPlaybackBox.HandlePlay();
                        }

                    }
                }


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

            if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId) && currentSelectedPlaybackBox.m_IsPause)
            {
                currentSelectedPlaybackBox.HandleStop();
            }
        }

        private void playBackProgressBar_DragStarted(object sender, DragStartedEventArgs e)
        {
            dragTasks.Clear();
            CurrentTimePicker.IsEnabled = false;
            if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId))
            {
                // Chỉ play ô đang được chọn
                var tsk = Task.Factory.StartNew(() =>
                {
                    currentSelectedPlaybackBox.HandleStop();
                });
                dragTasks.Add(tsk);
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
            if (currentSelectedPlaybackBox.IsFull)
            {
                currentSelectedPlaybackBox.HandleDoubleClickScreen();

            }
            currentSelectedPlaybackBox.HandleStop();
            currentSelectedPlaybackBox.ClearLiveBox();
            currentSelectedPlaybackBox.SetShowAction(false, "");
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
                todayGuard_timer.Interval = 200;
                todayGuard_timer.Start();
            }
        }

        #region Truck Live
        private void TruckLiveTreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TruckLiveStreamFetching)
            {
                MessageBox.Show("Đang lấy video livestream. Vui lòng thử lại sau.");
                return;
            }
            e.Handled = true;
            if (sender is ContentControl { DataContext: StationModel selectedStation })
            {
                //if (selectedStation.IsLock && !MainWindow.Instance.IsSuperAdmin) return;
                openTruckLiveChannelByDoubleClick = true;
                TruckLiveStreamFetching = true;
                selectedStation.IsExpanded = true;
                if (currentSelectTruckLiveBoxIndex == -1)
                    currentSelectTruckLiveBoxIndex = 0;
                var cameraIndex = 0;

                // Xóa Cam hiện tại
                selectedStation.TruckCameras.ToList().ForEach((camera) =>
                {
                    var currentPlay = AllTruckLiveBox.FirstOrDefault(x => x.Sn == camera.Sn);
                    if (currentPlay != null)
                    {
                        currentPlay.TruckCameraModel.IsChecked = false;
                        SelectedTruckLiveChannels.Remove(currentPlay.TruckCameraModel);
                        currentPlay.ClearLiveBox();
                    }
                });
                FiveTruckLiveBox lastLiveBox = null;
                var listActiveCam = selectedStation.TruckCameras.Where(x => x.IsAutoRegister && x.LiveStatus == 4).ToList();
                for (int i = currentSelectTruckLiveBoxIndex; i < AllTruckLiveBox.Count; i++)
                {
                    var liveBox = AllTruckLiveBox[i];
                    lastLiveBox = liveBox;
                    if (cameraIndex == listActiveCam.Count)
                        break;
                    if (!string.IsNullOrEmpty(liveBox.Sn))
                    {
                        liveBox.TruckCameraModel.IsChecked = false;
                        SelectedTruckLiveChannels.Remove(liveBox.TruckCameraModel);
                        liveBox.ClearLiveBox();
                    }
                    var camera = listActiveCam[cameraIndex];
                    if (camera.IsLock == false || MainWindow.Instance.IsSuperAdmin || MainWindow.Instance.IsBod)
                    {
                        camera.IsChecked = true;
                        liveBox.Sn = camera.Sn;
                        liveBox.TruckCameraModel = camera;

                        SelectedTruckLiveChannels.Add(camera);
                        liveBox.ExecutePlay(liveBox.Sn);
                    }
                    else
                    {
                        camera.IsEnableCheckbox = false;
                    }
                    ++cameraIndex;
                    currentSelectTruckLiveBoxIndex++;
                }
                if (lastLiveBox != null)
                {
                    this.HandleSelectTruckLiveBox(lastLiveBox.RowIndex, lastLiveBox.ColIndex);
                }
                this.TruckLiveStreamFetching = false;
                openTruckLiveChannelByDoubleClick = false;
            }
        }

        public void HandleSelectTruckLiveBox(int row_index, int column_index)
        {

            var index = 0;
            AllTruckLiveBox.ForEach(livebox =>
            {
                if (livebox.RowIndex == row_index && livebox.ColIndex == column_index)
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#c00");
                    currentSelectTruckLiveBox = livebox;
                    currentSelectTruckLiveBoxIndex = index;
                }
                else
                {
                    livebox.IsSelect = Helpers.HexToSolidColor("#FF707070");
                }
                ++index;
            });
        }

        private void TruckLiveHandleChannelCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (openTruckLiveChannelByDoubleClick) return;
            
            if (sender is CheckBox { DataContext: TruckCameraModel selectedCamera } cb)
            {
                if (selectedCamera.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false)
                {
                    selectedCamera.IsChecked = false;
                    return;
                }
                if (selectedCamera.IsAutoRegister != true || selectedCamera.Status != 1)
                {
                    // Cam đang offline hoặc chưa được đăng ký
                    selectedCamera.IsChecked = false;
                    MainWindow.NotificationModal.Close();
                    MainWindow.NotificationModal = new NotificationModal();
                    MainWindow.NotificationModal.SetMessage($"{selectedCamera.CameraName} đang offline hoặc chưa được đăng ký.Vui lòng thử lại sau.");
                    MainWindow.NotificationModal.Show();
                    return;
                }
                int num = SelectedTruckLiveChannels.FindIndex(x => x.Sn == selectedCamera.Sn);
                if (num == -1)
                {
                    SelectedTruckLiveChannels.Add(selectedCamera);
                }
                else
                {
                    SelectedTruckLiveChannels[num] = selectedCamera;
                }
                FiveTruckLiveBox freeLiveBox = AllTruckLiveBox[this.currentSelectTruckLiveBoxIndex];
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
                int num2 = AllTruckLiveBox.FindIndex(x => (x.RowIndex == freeLiveBox.RowIndex) && (x.ColIndex == freeLiveBox.ColIndex));
                num2 = (num2 >= (AllTruckLiveBox.Count - 2)) ? (AllTruckLiveBox.Count - 1) : (num2 + 1);
                FiveTruckLiveBox live = AllTruckLiveBox[num2];
                this.HandleSelectTruckLiveBox(live.RowIndex, live.ColIndex);
            }
        }

        private void TruckLiveHandleChannelCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if ((sender as CheckBox)?.DataContext is TruckCameraModel selectedTruckCamera)
            {
                var removeIndex = SelectedTruckLiveChannels.FindIndex(x => x.Sn == selectedTruckCamera.Sn);
                if (removeIndex > -1)
                {
                    SelectedTruckLiveChannels.RemoveAt(removeIndex);
                    var liveboxesNeedRemove = AllTruckLiveBox.FindAll(x => x.Sn == selectedTruckCamera.Sn);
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

        public void CloseAllTruckLiveStreamVideo(FiveTruckLiveBox liveBox)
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
                currentSelectTruckLiveBoxIndex = 0;
                Task.Delay(delay).ContinueWith(t =>
                {
                    ResetAllSelectedTruckCamera();
                });
                HandleSelectLiveBox(0, 0);

            }
        }
        private void ResetAllSelectedTruckCamera()
        {
            this.AllTruckLiveBox.ForEach(liveBox => {
                if (string.IsNullOrEmpty(liveBox.Sn) == false && liveBox.TruckCameraModel != null)
                {
                    //liveBox.TruckCameraModel.LiveStatus = Constants.LiveStatus.STAND_BY;
                    liveBox.ClearLiveBox();
                    SelectedTruckLiveChannels.Remove(liveBox.TruckCameraModel);
                }
            });
        }
        #endregion

        private void TruckLiveSearchDvrButton_Click(object sender, RoutedEventArgs e)
        {
            DoSearchTruckLive();
        }

        public async void HandleBrowseListTruckCamera(List<DataSourceItemModel> selectedRegions, List<DataSourceItemModel> selectedProvinces, List<DataSourceItemModel> stationModels, List<DataSourceItemModel> plateModels, List<DataSourceItemModel> statusModels)
        {
            var stationQuery = "";
            var regionQuery = "";
            var provinceQuery = "";
            if (stationModels.Count > 0)
            {
                stationQuery = "";
                var index = 0;
                stationModels.ForEach(station =>
                {
                    if (index < stationModels.Count - 1)
                    {
                        stationQuery += $"{station.Value},";

                    }
                    else
                    {
                        stationQuery += $"{station.Value}";
                    }
                    ++index;
                });
            }
            if (selectedRegions.Count > 0)
            {
                regionQuery = "";
                var index = 0;
                selectedRegions.ForEach(region =>
                {
                    if (index < selectedRegions.Count - 1)
                    {
                        regionQuery += $"{region.Value},";

                    }
                    else
                    {
                        regionQuery += $"{region.Value}";
                    }
                    ++index;
                });
            }
            if (selectedProvinces.Count > 0)
            {
                provinceQuery = "";
                var index = 0;
                selectedProvinces.ForEach(province =>
                {
                    if (index < selectedProvinces.Count - 1)
                    {
                        provinceQuery += $"{province.Value},";

                    }
                    else
                    {
                        provinceQuery += $"{province.Value}";
                    }
                    ++index;
                });
            }


            var plateQueryString = "";
            if (plateModels.Count > 0)
            {
                plateQueryString = string.Join(",", plateModels.Select(x => x.Value));
            }
            
            var status = statusModels.FirstOrDefault();
            TruckLiveLoadingDvr.Visibility = Visibility.Visible;
            TruckLiveNoData.Visibility = Visibility.Collapsed;
            try
            {

                var result = await MainWindow.Instance.CameraService.GetInspectionTruckCameras(regionQuery, provinceQuery, stationQuery, plateQueryString, status?.Value);
                if (result is { Data: { } })
                {
                    var data = MainWindow.Instance.FromTruckCameras(result.Data);
                    StringBuilder sb = new StringBuilder();
                    OrginalListTruckCamera = data.Select(x => {
                        x.LatestOnlineStr = string.IsNullOrEmpty(x.LatestOnline) ? "" : Helpers.GetLastOnlineStr(Convert.ToDateTime(x.LatestOnline));
                        x.CameraStatusColor = Helpers.HexToSolidColor(x.Status == 0 ? "#b5b5c3" : "#01904a");
                        x.CameraStatusKind = x.Status == 0 ? "Videocamoff" : "Videocam";
                        var viTri = x.SetupPosition == 1 ? "Cabin" : "Thùng";
                        var isAutoRegister = x.IsAutoRegister ? "YES" : "NO";
                        var trangThai = x.Status == 0 ? "Offline" : "Online";
                        var trangThaiLive = Helpers.GetTruckCameraStatus(x.LiveStatus);

                        x.CameraStatusName = trangThai;

                        sb.Clear();
                        sb.Append($"Tên cam: {x.CameraName}\n");
                        sb.Append($"Kho: {x.StationName}\n");
                        sb.Append($"Biển số xe: {x.LicensePlate}\n");
                        sb.Append($"Vị trí: {viTri}\n");
                        sb.Append($"Trạng thái: {trangThai}\n");
                        sb.Append($"Trạng thái livestream: {trangThaiLive}\n");
                        sb.Append($"SN: {x.Sn}\n");
                        sb.Append($"AutoRegister: {isAutoRegister}");
                        x.CameraTooltip = sb.ToString();
                        x.IsEnableCheckbox = true;

                        var isCurrentSelected = SelectedTruckLiveChannels.Any(s => s.Sn == x.Sn);
                        x.IsChecked = isCurrentSelected;
                        return x;
                    }).ToList();
                    UpdateUiListDvrTruckLive(data);
                }

            }
            catch (Exception e)
            {
            }
            finally
            {
                TruckLiveLoadingDvr.Visibility = Visibility.Collapsed;
                TruckLiveSearchDvrButton.IsEnabled = true;
            }

        }

        private void TruckLiveSelect_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            DoSearchTruckLive();
        }

        private void PlaybackSelect_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            DoSearchPlayback();
        }

        private async void LockFlagBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: ChannelModel channelModel })
            {
                if (MainWindow.Instance.IsSuperAdmin == false && MainWindow.Instance.IsBod == false)
                {
                    // Hiện thông báo : bạn không có quyền mở khóa
                    MessageBox.Show("Bạn không có quyền khoá/mở khóa!");
                    return;
                }

                var setLock = !channelModel.IsLock;
                var lockText = setLock ? "khóa đầu thu" : "mở khóa";
                var confirmDialogResult = System.Windows.Forms.MessageBox.Show(
                    $"Bạn có chắc muốn thực hiện {lockText}?", "CẢNH BÁO", (MessageBoxButtons)MessageBoxButton.YesNo,
                    MessageBoxIcon.Question);
                if (confirmDialogResult == DialogResult.Yes)
                {
                    var response =
                        await MainWindow.Instance.CameraService.ChangeDvrLockStatus(channelModel.Dvr_Id, setLock);
                    if (response is { Success: true })
                    {
                        if (setLock == false)
                        {
                            channelModel.IsLock = false;
                            channelModel.IsLockKind = PackIconMaterialDesignKind.LockOpen;
                            MessageBox.Show("Mở khoá đầu thu thành công !");
                        }
                        else
                        {
                            channelModel.IsLock = true;
                            channelModel.IsLockKind = PackIconMaterialDesignKind.Lock;
                            MessageBox.Show("Khoá đầu thu thành công !");
                        }
                    }
                }
            }
        }
        private async void TruckLockFlagBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: TruckCameraModel truckCameraModel })
            {
                if (MainWindow.Instance.IsSuperAdmin == false && MainWindow.Instance.IsBod == false)
                {
                    // Hiện thông báo : bạn không có quyền mở khóa
                    MessageBox.Show("Bạn không có quyền mở khóa!");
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
        private void ResetAllSelectedChannel()
        {
            AllPlaybackBox.ForEach(playbackBox =>
            {
                if (playbackBox.info != null && playbackBox.info.ChannelModel != null)
                {
                    playbackBox.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                    playbackBox.info.ChannelModel.IsChecked = false;
                    playbackBox.ClearLiveBox();
                }
            });
            AllLiveBox.ForEach(liveBox =>
            {
                if (liveBox.info != null && liveBox.info.ChannelModel != null)
                {
                    liveBox.info.ChannelModel.LiveStatus = LiveStatus.STAND_BY;
                    liveBox.info.ChannelModel.IsChecked = false;
                    liveBox.ClearLiveBox();
                }
            });
        }

        private void FiveSPage_OnUnloaded(object sender, RoutedEventArgs e)
        {
            ResetPage();
        }

        public void ResetPage()
        {
            ResetAllSelectedChannel();
            PlaybackBoxes.Clear();
            PlaybackContentPanel.Children.Clear();
            PlaybackContentPanel.RowDefinitions.Clear();
            PlaybackContentPanel.ColumnDefinitions.Clear();
            var playbackTickTime = (Grid)playBackProgressBar.Template.FindName("PlaybackTickTime", playBackProgressBar);
            var playbackTick = (Grid)playBackProgressBar.Template.FindName("PlaybackTick", playBackProgressBar);
            if (playbackTickTime != null)
            {
                playbackTickTime.Children.Clear();
                playbackTickTime.ColumnDefinitions.Clear();
            }
            if (playbackTick != null)
            {
                playbackTick.Children.Clear();
                playbackTick.ColumnDefinitions.Clear();
            }
            
            
            todayGuard_timer.Stop();
            todayGuard_timer.Close();

            LivePanel.Children.Clear();
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
        }
    }
}
