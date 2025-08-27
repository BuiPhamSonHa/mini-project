using GDevice.Common.BusinessModel;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using GDevice.Component;
using GDevice.Component.VideoBox;
using MahApps.Metro.IconPacks;
using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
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
    /// Interaction logic for HcPage.xaml
    /// </summary>
    public partial class HcPage
    {

        public string TabKey = "LIVE";
        public bool FormLoaded = false;
        public static HcPage instance;
        public int Offset = 1;

        #region Live
        public Grid LivePanel = new Grid();

        public bool IsLiveFullScreen = false;

        public string LiveLayoutSetting = "4x4";

        public int LiveNumberOfLiveBox = 16;

        public List<LiveBoxInfo> LiveBoxes = new List<LiveBoxInfo>();

        public List<HcLiveBox> AllLiveBox = new List<HcLiveBox>();
        public List<HcLiveBox> ListActiveLiveBox = new List<HcLiveBox>();

        public int currentSelectLiveBoxIndex = 0;
        public HcLiveBox currentSelectLiveBox;
        public List<ProvinceModel> LiveStationTrees = new();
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

        public List<HcPlaybackBox> AllPlaybackBox = new List<HcPlaybackBox>();
        public List<HcPlaybackBox> ListActivePlayback = new List<HcPlaybackBox>();

        public int currentSelectPlaybackBoxIndex = 0;
        public HcPlaybackBox currentSelectedPlaybackBox;
        public ObservableCollection<ProvinceModel> PlaybackStationTrees = new();
        public bool openPlaybackChannelByDoubleClick = false;
        public List<ChannelModel> SelectedPlaybackChannels = new List<ChannelModel>();
        public bool PlaybackStreamFetching = false;
        public string ConfirmTagString = "";
        public string AddTagString = "";
        #endregion


        private Timer _killSessionCheckTimer;

        public AddTagHcModal AddTagModal = new AddTagHcModal();

        public HcPage()
        {
            InitializeComponent();

            todayGuard_timer.Interval = 3000;
            todayGuard_timer.Elapsed += todayGuard_timer_Elapsed;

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

        public void ChangeConfirmTagButton(string channelId)
        {
            foreach (var hcLiveBox in this.AllLiveBox)
            {
                if (hcLiveBox.IsPlaying && hcLiveBox.info != null && hcLiveBox.info.ChannelModel.Id == channelId)
                {
                    hcLiveBox.info.ChannelModel.AdminChecked.Passed = 1;
                    this.Dispatcher.BeginInvoke((Action)(() =>
                    {
                        hcLiveBox.ConfirmButton.Background = Brushes.DimGray;
                    }));
                    break;
                }
            }
            foreach (var hcPlaybackBox in this.AllPlaybackBox)
            {
                if (hcPlaybackBox.IsPlaying && hcPlaybackBox.info != null && hcPlaybackBox.info.ChannelModel.Id == channelId)
                {
                    hcPlaybackBox.info.ChannelModel.AdminChecked.Passed = 1;
                    this.Dispatcher.BeginInvoke((Action)(() =>
                    {
                        hcPlaybackBox.ConfirmButton.Background = Brushes.DimGray;
                    }));
                    break;
                }
            }
        }

        public void ChangeAddTagButton(string channelId)
        {
            foreach (var hcLiveBox in this.AllLiveBox)
            {
                if (hcLiveBox.IsPlaying && hcLiveBox.info != null && hcLiveBox.info.ChannelModel.Id == channelId)
                {
                    hcLiveBox.info.ChannelModel.AdminChecked.Tagged = 1;
                    this.Dispatcher.BeginInvoke((Action)(() =>
                    {
                        hcLiveBox.AddTagButton.Background = Brushes.DimGray;
                    }));
                    break;
                }
            }
            foreach (var hcPlaybackBox in this.AllPlaybackBox)
            {
                if (hcPlaybackBox.IsPlaying && hcPlaybackBox.info != null && hcPlaybackBox.info.ChannelModel.Id == channelId)
                {
                    hcPlaybackBox.info.ChannelModel.AdminChecked.Tagged = 1;
                    this.Dispatcher.BeginInvoke((Action)(() =>
                    {
                        hcPlaybackBox.AddTagButton.Background = Brushes.DimGray;
                    }));
                    break;
                }
            }
        }

        private void LiveSelect_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            // DoSearchLive();
        }


        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            instance = this;
            LiveTabButton.Background = Helpers.HexToSolidColor("#069255");
            LiveTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");

            LiveSelectCameraType.SelectContentPlaceHolder = "Chưa chọn trạng thái";
            LiveSelectCameraType.SelectContentPlaceHolderTip = "trạng thái";
            LiveSelectRegion.SelectContentPlaceHolder = "Chưa chọn miền";
            LiveSelectRegion.SelectContentPlaceHolderTip = "miền";
            LiveSelectProvince.SelectContentPlaceHolder = "Chưa chọn tỉnh";
            LiveSelectProvince.SelectContentPlaceHolderTip = "tỉnh";
            LiveSelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            LiveSelectStation.SelectContentPlaceHolderTip = "kho";

            PlaybackSelectCameraType.SelectContentPlaceHolder = "Chưa chọn loại camera";
            PlaybackSelectCameraType.SelectContentPlaceHolderTip = "camera";
            PlaybackSelectRegion.SelectContentPlaceHolder = "Chưa chọn miền";
            PlaybackSelectRegion.SelectContentPlaceHolderTip = "miền";
            PlaybackSelectProvince.SelectContentPlaceHolder = "Chưa chọn tỉnh";
            PlaybackSelectProvince.SelectContentPlaceHolderTip = "tỉnh";
            PlaybackSelectStation.SelectContentPlaceHolder = "Chưa chọn kho";
            PlaybackSelectStation.SelectContentPlaceHolderTip = "kho";

            Initialize_LiveBox();
            AddLiveBoxesToLayout();
            // Playback
            Initialize_PlaybackBox();
            AddPlaybackBoxesToLayout();

            HandleSelectLiveBox(0, 0);
            HandleSelectPlaybackBox(0, 0);
            FormLoaded = true;
            SelectedDateText.Text = DateTime.Now.ToString("dd/MM/yyyy");
            HandleBrowseStaticData();
            var result = await DoBrowseAdminStation(new List<DataSourceItemModel>(), new List<DataSourceItemModel>(), new List<DataSourceItemModel>());
            if (result != null)
            {
                this.LiveSelectRegion.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item1);

                this.LiveSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item2);

                this.LiveSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3);


                this.PlaybackSelectRegion.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item1.Select(x => new DataSourceItemModel { Label = x.Label, Value = x.Value, IsSelected = false }));

                this.PlaybackSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item2.Select(x => new DataSourceItemModel { Label = x.Label, Value = x.Value, IsSelected = false }));

                this.PlaybackSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3.Select(x => new DataSourceItemModel { Label = x.Label, Value = x.Value, IsSelected = false }));
            }
            DoSearchLive();

        }

        public void HandleSelectPlaybackBox(int rowIndex, int columnIndex)
        {

            currentSelectPlaybackBoxIndex = AllPlaybackBox.FindIndex(x => x.row_index == rowIndex && x.column_index == columnIndex);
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

        public void HandleSelectLiveBox(int rowIndex, int columnIndex)
        {

            var index = 0;
            AllLiveBox.ForEach(livebox =>
            {
                if (livebox.row_index == rowIndex && livebox.column_index == columnIndex)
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

        public void Initialize_LiveBox()
        {
            var prevLiveBoxes = LivePanel.Children.Cast<HcLiveBox>();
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
            var prevPlaybackBoxes = PlaybackContentPanel.Children.Cast<HcPlaybackBox>();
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
                var liveBox = new HcPlaybackBox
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
                var liveBox = new HcLiveBox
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
                        LiveSearch.Visibility = Visibility.Visible;
                        PlaybackSearch.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Visible;
                        PlaybackPage.Visibility = Visibility.Collapsed;
                        break;
                    case "PLAY_BACK":
                        // Active
                        PlaybackTabButton.Background = Helpers.HexToSolidColor("#069255");
                        PlaybackTabButton.Foreground = Helpers.HexToSolidColor("#ffffff");
                        // InActive
                        LiveTabButton.Background = Helpers.HexToSolidColor("#EAEAEA");
                        LiveTabButton.Foreground = Helpers.HexToSolidColor("#069255");
                        PlaybackSearch.Visibility = Visibility.Visible;
                        LiveSearch.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Collapsed;
                        PlaybackPage.Visibility = Visibility.Collapsed;

                        LiveStreamPage.Visibility = Visibility.Collapsed;
                        PlaybackPage.Visibility = Visibility.Visible;
                        Task.Delay(500).ContinueWith(t =>
                        {
                            this.Dispatcher.BeginInvoke((Action)(HandleRenderPlaybackTick));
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

        public void CloseAllLiveVideo_Click(HcLiveBox liveBox)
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
                        MainWindow.LoginWithHighLevelSecurityEx(new DvrDto()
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

                HcLiveBox lastLiveBox = null;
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
                    if (channel.IsLock == false || MainWindow.Instance.IsSuperAdmin)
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
                    HcPlaybackBox lastPlaybackBox = new();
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
                var freeLiveBox = AllLiveBox[currentSelectLiveBoxIndex];
                if (freeLiveBox.FetchingVideo)
                {
                    // Thằng này đang được lấy video, ai cho mày lấy tiếp, phải biết đợi cho nó chạy xong chú
                    MessageBox.Show("Đang lấy video livestream. Vui lòng thử lại sau.");
                    cb.IsChecked = false;
                    return;
                }
                if (selectedChannel.IsLock && MainWindow.Instance.IsSuperAdmin == false &&
                    MainWindow.Instance.IsBod == false)
                {
                    selectedChannel.IsChecked = false;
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


        private void DoSearchLive()
        {
            var selectedRegions = LiveSelectRegion.SelectedValues;
            var selectedProvinces = LiveSelectProvince.SelectedValues; 
            var selectedStations = LiveSelectStation.SelectedValues;
            var selectedCameraTypes = LiveSelectCameraType.SelectedValues;
            Offset = 1;
            HandleBrowseListDvrLive(selectedRegions, selectedProvinces, selectedStations, selectedCameraTypes);
        }

        private void DoSearchPlayback()
        {
            var selectedRegions = PlaybackSelectRegion.SelectedValues;
            var selectedProvinces = PlaybackSelectProvince.SelectedValues;
            var selectedStations = PlaybackSelectStation.SelectedValues;
            var selectedCameraTypes = PlaybackSelectCameraType.SelectedValues;
            Offset = 1;
            HandleBrowseListDvrLive(selectedRegions, selectedProvinces, selectedStations, selectedCameraTypes);
        }

        private async Task<Tuple<List<DataSourceItemModel>, List<DataSourceItemModel>, List<DataSourceItemModel>>> DoBrowseAdminStation(List<DataSourceItemModel> selectedRegions, List<DataSourceItemModel> selectedProvinces, List<DataSourceItemModel> stationModels)
        {
            var stationQuery = "";
            var regionQuery = "";
            var provinceQuery = "";
            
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



            var result = await MainWindow.Instance.CameraService.GetAdminStations(regionQuery, provinceQuery, stationQuery);
            if (result == null || result.Data == null) return null;

            var listRegion = new List<DataSourceItemModel>();
            var listProvince = new List<DataSourceItemModel>();
            var listStation = new List<DataSourceItemModel>();
            

            foreach (var staticAdminStationDataModel in result.Data)
            {
                var region = listRegion.FirstOrDefault(x => x.Value == staticAdminStationDataModel.RegionId.ToString());
                if (region == null)
                {
                    var dataRegion = new DataSourceItemModel()
                    {
                        Value = staticAdminStationDataModel.RegionId.ToString(),
                        Label = staticAdminStationDataModel.RegionName
                    };
                    listRegion.Add(dataRegion);
                }
                var province = listProvince.FirstOrDefault(x => x.Value == staticAdminStationDataModel.ProvinceId.ToString());
                if (province == null)
                {
                    var dataProvince = new DataSourceItemModel()
                    {
                        Value = staticAdminStationDataModel.ProvinceId.ToString(),
                        Label = staticAdminStationDataModel.ProvinceName
                    };
                    listProvince.Add(dataProvince);
                }
                var station = listStation.FirstOrDefault(x => x.Value == staticAdminStationDataModel.StationId.ToString());
                if (station == null)
                {
                    var dataStation = new DataSourceItemModel()
                    {
                        Value = staticAdminStationDataModel.StationId.ToString(),
                        Label = staticAdminStationDataModel.StationName
                    };
                    listStation.Add(dataStation);
                }
            }

            return new Tuple<List<DataSourceItemModel>, List<DataSourceItemModel>, List<DataSourceItemModel>>(
                listRegion, listProvince, listStation);
        }

        public void HandleBrowseStaticData()
        {
            // await MainWindow.instance.CheckExpiredTokenAsync();
            // var restClient = new RestClient("https://iot.ghtk.vn/camera/v2/inspection/stations")
            // {
            //     Timeout = -1
            // };
            // var request = new RestRequest(Method.GET);
            // request.AddHeader("Authorization", $"Bearer {MainWindow.oAuth.access_token}");
            // IRestResponse response = await restClient.ExecuteAsync(request);
            // var result = JsonConvert.DeserializeObject<BaseResponse<StaticStationDataModel>>(response.Content);
            // if (result == null || !result.success) return;
            //
            this.LiveSelectCameraType.ItemsSource = new ObservableCollection<DataSourceItemModel>()
            {
                new()
                {
                    Value = "1",
                    Label = "Online"
                },
                new()
                {
                    Value = "0",
                    Label = "Offline"
                },
            };
            this.PlaybackSelectCameraType.ItemsSource = new ObservableCollection<DataSourceItemModel>()
            {
                new()
                {
                    Value = "1",
                    Label = "Online"
                },
                new()
                {
                    Value = "0",
                    Label = "Offline"
                },
            };
            //
            // this.LiveSelectRegion.ItemsSource = result.data.Areas.Select(x => new DataSourceItemModel { Label = x.AreaName, Value = x.AreaId, IsSelected = false });
            // this.PlaybackSelectRegion.ItemsSource = result.data.Areas.Select(x => new DataSourceItemModel { Label = x.AreaName, Value = x.AreaId, IsSelected = false });
            //
            // this.LiveSelectProvince.ItemsSource = result.data.Provinces.Select(x => new DataSourceItemModel { Label = x.ProvinceName, Value = x.ProvinceId, IsSelected = false });
            // this.PlaybackSelectProvince.ItemsSource = result.data.Provinces.Select(x => new DataSourceItemModel { Label = x.ProvinceName, Value = x.ProvinceId, IsSelected = false });
            //
            // this.LiveSelectStation.ItemsSource = result.data.Stations.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false });
            // this.PlaybackSelectStation.ItemsSource = result.data.Stations.Select(x => new DataSourceItemModel { Label = x.StationName, Value = x.StationId, IsSelected = false });

            if (File.Exists("hchistory"))
            {
                var text = File.ReadAllText("hchistory");
                if (string.IsNullOrEmpty(text)) return;
                AddTagString = text;
            }
            if (File.Exists("hcConfirmHistory"))
            {
                var text = File.ReadAllText("hcConfirmHistory");
                if (string.IsNullOrEmpty(text)) return;
                ConfirmTagString = text;
            }   
        }

        public async void HandleBrowseListDvrLive(List<DataSourceItemModel> selectedRegions, List<DataSourceItemModel> selectedProvinces, List<DataSourceItemModel> stationModels, List<DataSourceItemModel> cameraTypeModels)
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
                regionQuery = "";
            }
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
                regionQuery = "";
                provinceQuery = "";
            }


            var status = cameraTypeModels.FirstOrDefault();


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
                var result = await MainWindow.Instance.CameraService.GetListDvrAttachChannel(regionQuery, provinceQuery, stationQuery, status?.Value);

                if (result != null && result.Data != null)
                {
                    if(this.TabKey == "LIVE")
                    {
                        UpdateUiListDvrLive(result.Data);
                    } else if(this.TabKey == "PLAY_BACK")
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
                PlaybackLoadingDvr.Visibility = Visibility.Collapsed;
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
                        if (MainWindow.Instance.IsSuperAdmin)
                        {
                            channel.IsEnable = true;
                        }
                        else
                        {
                            channel.IsEnable = dvr.lock_flg == 0 ? true : false;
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
            var listDvr = MainWindow.Instance.FromDvrs(dvrDtos);
            if (listDvr.Count == 0)
            {
                LiveNoData.Visibility = Visibility.Visible;
            }
            else
            {
                LiveNoData.Visibility = Visibility.Collapsed;
            }

            var oldList = LiveStationTrees;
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
                        if (MainWindow.Instance.IsSuperAdmin)
                        {
                            channel.IsEnable = true;
                        }
                        else
                        {
                            channel.IsEnable = dvr.lock_flg == 0 ? true : false;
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
                    // Nếu dvr đang bị khóa
                    //dvr.IsLockKind = dvr.lock_flg == 1 ? PackIconMaterialDesignKind.Lock : PackIconMaterialDesignKind.LockOpen;
                    //dvr.IsLock = dvr.lock_flg == 1;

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

        private void PlaybackSelect_OnPopupClosed(object sender, RoutedEventArgs e)
        {
            // DoSearchPlayback();
        }

        private async void LiveSelect_OnOnCheckedChange(object sender, RoutedEventArgs e)
        {
            
            var empty = new List<DataSourceItemModel>();
            if (sender is GMultipleComboBox gMultipleComboBox)
            {
                if (TabKey == "LIVE")
                {
                    var selectedRegions = LiveSelectRegion.SelectedValues;
                    var selectedProvinces = LiveSelectProvince.SelectedValues;
                    var selectedStations = LiveSelectStation.SelectedValues;
                    if (gMultipleComboBox.Name == "LiveSelectRegion")
                    {
                        var result = await DoBrowseAdminStation(selectedRegions, empty, empty);
                        // Nếu danh sách selected tỉnh không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedProvinces = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item2)
                        {
                            if (selectedProvinces.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedProvinces.Add(dataSourceItemModel);
                            }
                        }

                        LiveSelectProvince.SelectedValues = newSelectedProvinces;
                        this.LiveSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item2);
                        LiveSelectProvince.SetSelectedContent();

                        // Nếu có chọn tỉnh thì không truyền miền
                        if (selectedProvinces.Count == 0)
                        {
                            result = await DoBrowseAdminStation(selectedRegions, selectedProvinces, empty);
                        }
                        else
                        {
                            result = await DoBrowseAdminStation(empty, selectedProvinces, empty);
                        }
                        // Nếu danh sách selected kho không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedStations = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item3)
                        {
                            if (selectedStations.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedStations.Add(dataSourceItemModel);
                            }
                        }
                        LiveSelectStation.SelectedValues = newSelectedStations;
                        this.LiveSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3);
                        LiveSelectProvince.SetSelectedContent();
                        LiveSelectStation.SetSelectedContent();
                        DoSearchLive();
                    }
                    else if (gMultipleComboBox.Name == "LiveSelectProvince")
                    {
                        var result = await DoBrowseAdminStation(selectedProvinces.Count > 0 ? empty : selectedRegions, selectedProvinces, empty);
                        // Nếu danh sách selected kho không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedStations = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item3)
                        {
                            if (selectedStations.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedStations.Add(dataSourceItemModel);
                            }
                        }
                        LiveSelectStation.SelectedValues = newSelectedStations;
                        this.LiveSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3);
                        LiveSelectStation.SetSelectedContent();
                        DoSearchLive();
                    }
                    else if (gMultipleComboBox.Name == "LiveSelectStation")
                    {
                        DoSearchLive();
                    } else if (gMultipleComboBox.Name == "LiveSelectCameraType")
                    {
                        DoSearchLive();
                    }
                }
                else
                {
                    var selectedRegions = PlaybackSelectRegion.SelectedValues;
                    var selectedProvinces = PlaybackSelectProvince.SelectedValues;
                    var selectedStations = PlaybackSelectStation.SelectedValues;
                    if (gMultipleComboBox.Name == "PlaybackSelectRegion")
                    {
                        var result = await DoBrowseAdminStation(selectedRegions, empty, empty);
                        // Nếu danh sách selected tỉnh không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedProvinces = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item2)
                        {
                            if (selectedProvinces.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedProvinces.Add(dataSourceItemModel);
                            }
                        }

                        PlaybackSelectProvince.SelectedValues = newSelectedProvinces;
                        this.PlaybackSelectProvince.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item2);
                        PlaybackSelectProvince.SetSelectedContent();

                        // Nếu có chọn tỉnh thì không truyền miền
                        if (selectedProvinces.Count == 0)
                        {
                            result = await DoBrowseAdminStation(selectedRegions, selectedProvinces, empty);
                        }
                        else
                        {
                            result = await DoBrowseAdminStation(empty, selectedProvinces, empty);
                        }
                        // Nếu danh sách selected kho không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedStations = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item3)
                        {
                            if (selectedStations.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedStations.Add(dataSourceItemModel);
                            }
                        }
                        PlaybackSelectStation.SelectedValues = newSelectedStations;
                        this.PlaybackSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3);
                        PlaybackSelectProvince.SetSelectedContent();
                        PlaybackSelectStation.SetSelectedContent();
                        DoSearchPlayback();
                    }
                    else if (gMultipleComboBox.Name == "PlaybackSelectProvince")
                    {
                        var result = await DoBrowseAdminStation(selectedProvinces.Count > 0 ? empty : selectedRegions, selectedProvinces, empty);
                        // Nếu danh sách selected kho không có trong danh sách trả về thì xóa khỏi list
                        var newSelectedStations = new List<DataSourceItemModel>();
                        foreach (var dataSourceItemModel in result.Item3)
                        {
                            if (selectedStations.Any(x => x.Value == dataSourceItemModel.Value))
                            {
                                dataSourceItemModel.IsSelected = true;
                                newSelectedStations.Add(dataSourceItemModel);
                            }
                        }
                        PlaybackSelectStation.SelectedValues = newSelectedStations;
                        this.PlaybackSelectStation.ItemsSource = new ObservableCollection<DataSourceItemModel>(result.Item3);
                        PlaybackSelectStation.SetSelectedContent();
                        DoSearchPlayback();
                    }
                    else if (gMultipleComboBox.Name == "PlaybackSelectStation")
                    {
                        DoSearchPlayback();
                    }
                    else if (gMultipleComboBox.Name == "PlaybackSelectCameraType")
                    {
                        DoSearchPlayback();
                    }
                }
                
            }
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

        private void HcSPage_OnUnloaded(object sender, RoutedEventArgs e)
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
