using RestSharp;
using System.Diagnostics;
using System.Timers;
using System.Windows;
using System.Windows.Input;
using Newtonsoft.Json;
using Wcs.Notification.Dto;
using Timer = System.Timers.Timer;
using log4net;

namespace Wcs.Notification
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        private static readonly log4net.ILog _log = LogManager.GetLogger(typeof(MainWindow));
        private Timer _countDownTimer;
        private Timer _schedulerTimer;
        private long _count = 10;
        private int _step = 0;
        private bool _isRunning = false;

        public static Stopwatch CTimer = new Stopwatch();

        private long _getConfigStamp;

        private long _lastCloseStamp;

        public MainWindow()
        {
            InitializeComponent();
            CTimer.Start();
            _countDownTimer = new Timer();
            _countDownTimer.Interval = 1000;
            _countDownTimer.Elapsed += CountDownTimerOnElapsed;

            _schedulerTimer = new Timer();
            _schedulerTimer.Interval = 100;
            _schedulerTimer.Elapsed += SchedulerTimerOnElapsed;
            _schedulerTimer.Start();
        }

        private void SchedulerTimerOnElapsed(object? sender, ElapsedEventArgs e)
        {
            if (_getConfigStamp < CTimer.ElapsedMilliseconds)
            {
                _getConfigStamp = CTimer.ElapsedMilliseconds + App.GetConfigInterval;
                GetConfig();
            }
            
        }

        private void CountDownTimerOnElapsed(object? sender, ElapsedEventArgs e)
        {
            if (_count <= 0 && _step == 0)
            {
                _step = 1;
                _count = 10;
                Dispatcher.Invoke(() =>
                {
                    TitleTxt.Text = "Thông báo tự động đóng sau";
                    MessageTxt.Text = $"Vui lòng tiếp tục cấp hàng";
                    MessageTxt.FontSize = 50;
                    this.TimeLeftTxt.Text = $"{_count} giây";
                    this.RightCol.Width = new GridLength(0);
                });
            }
            else if (_count <= 0 && _step == 1)
            {
                _step = 0;
                Dispatcher.Invoke(DoClosePopup);
            }
            else
            {
                --_count;
                Dispatcher.Invoke(() =>
                {
                    this.TimeLeftTxt.Text = $"{_count} giây";
                });
            }
            
        }

        private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            // this.WindowStartupLocation = WindowStartupLocation.Manual;
            // this.WindowState = WindowState.Maximized;
            // Task.Delay(2000).ContinueWith(t =>
            // {
            //     _isRunning = true;
            //     Dispatcher.Invoke(() =>
            //     {
            //         _count = 10;
            //         _step = 0;
            //         _countDownTimer.Start();
            //         this.Topmost = true;
            //         this.WindowStartupLocation = WindowStartupLocation.Manual;
            //         this.WindowState = WindowState.Maximized;
            //         this.TimeLeftTxt.Text = $"{_count} giây";
            //         MessageTxt.Text = $"Vui lòng tạm dừng cấp hàng trong 2 phút.";
            //     });
            // });
        }

        private void ClosePopup_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DoClosePopup();
            _lastCloseStamp = CTimer.ElapsedMilliseconds;
        }

        private void DoClosePopup()
        {
            Dispatcher.Invoke(() =>
            {
                _isRunning = false;
                _countDownTimer.Stop();
                this.WindowState = WindowState.Minimized;
                this.Topmost = false;
                // TaskbarIcon.Visibility = Visibility.Visible;
            });
            
        }


        private async void GetConfig()
        {
            _log.Info($"GetConfig (0) _isRunning:{_isRunning}");
            var options = new RestClientOptions(App.BaseUrl)
            {
                MaxTimeout = -1,
            };
            // eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VybmFtZSI6IkNCUyIsInVzZXJfaWQiOiI2MWVmOWQ1YjFiZWNkZDQ3M2QwMDgzYjciLCJuYW1lIjoiSGFyZCB0b2tlbiBmb3IgQ0JTIiwic3RhdHVzIjoidmVyaWZpZWQiLCJpYXQiOjE2NDMwOTMzMzl9.qDAo_qGzy4GzyZ2HQe7ue_YHc_OHpgRMt7lo0R_aCNQ
            var client = new RestClient(options);
            var request = new RestRequest("/wcs/maintenance", Method.Get);
            request.AddHeader("x-access-token", App.NeverMindThisLine);
            _log.Info($"GetConfig (1) _isRunning:{_isRunning}");
            var response = await client.ExecuteGetAsync<BaseResponse<ConfigDto>>(request);
            _log.Info($"GetConfig (2) _isRunning:{_isRunning}");
            if (string.IsNullOrEmpty(response.Content)) return;
            _log.Info($"GetConfig (3) response.Content:{response.Content}");
            var result = JsonConvert.DeserializeObject<BaseResponse<ConfigDto>>(response.Content);
            if (result is { Success: true, Data: not null })
            {
                var config = result.Data;
                if (config is { IsMaintenance: 0, IsPeriodic: 0 })
                {
                    DoClosePopup();
                    return;
                }
                _isRunning = true;
                Dispatcher.Invoke(() =>
                {
                    if (config is { IsMaintenance: 1, IsPeriodic: 1 })
                    {
                        var maintainDuration = (config.MaintenanceEndAt - config.MaintenanceStartAt).TotalSeconds;
                        _count = (int)maintainDuration;
                        MessageTxt.Text = $"Vui lòng dừng cấp hàng trong {ConvertSecondsToMinutesAndSeconds(_count)}.";
                    }
                    else if (config.IsMaintenance == 1)
                    {
                        var maintainDuration = (config.MaintenanceEndAt - config.MaintenanceStartAt).TotalSeconds;
                        _count = (int)maintainDuration;
                        MessageTxt.Text = $"Vui lòng dừng cấp hàng trong {ConvertSecondsToMinutesAndSeconds(_count)}.";
                    }
                    else if (config.IsPeriodic == 1)
                    {
                        _count = config.TotalPeriodicTime;
                        MessageTxt.Text = $"Vui lòng tạm dừng cấp hàng trong {ConvertSecondsToMinutesAndSeconds(_count)}.";
                    }
                    _step = 0;
                    _countDownTimer.Start();
                    MaximizeToWorkingArea();
                    this.TimeLeftTxt.Text = $"{_count} giây";
                    MessageTxt.FontSize = 40;
                    // this.Activate();
                    this.RightCol.Width = new GridLength(1, GridUnitType.Star);
                });
            }
        }
        public string ConvertSecondsToMinutesAndSeconds(long totalSeconds)
        {
            long minutes = totalSeconds / 60;
            long seconds = totalSeconds % 60;

            return $"{minutes} phút {seconds} giây";
        }

        private void ExitTrayItem_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Application.Current.Shutdown();
        }
        private void ResetTrayItem_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _lastCloseStamp = 0;
        }
        private void MaximizeToWorkingArea()
        {
            if (_lastCloseStamp > 0 && CTimer.ElapsedMilliseconds < (_lastCloseStamp + (5 * 60 * 1000)))
                return;
            _lastCloseStamp = 0;
            // Get the working area of the primary screen
            var workingArea = SystemParameters.WorkArea;

            // Set the window's position and size to the working area
            this.Left = 0;
            this.Top = 0;
            this.Width = workingArea.Width;
            this.Height = workingArea.Height;
            this.Topmost = true;
            // // Optionally set the WindowState to Normal if it was Maximized
            if (this.WindowState == WindowState.Maximized || this.WindowState == WindowState.Minimized)
            {
                this.WindowState = WindowState.Normal;
            }
        }
    }
}