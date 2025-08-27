using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using GCallCenter.ViewModels;
using SIPSorcery.SIP.App;
using SIPSorcery.SIP;
using Timer = System.Timers.Timer;
using SIPSorcery.Media;
using SIPSorceryMedia.Abstractions;
using SIPSorceryMedia.Windows;
using System.Net;
using System.Configuration;
using System.IO;
using GCallCenter.Dto;
using Path = System.IO.Path;
using System.ComponentModel;
using System.IO.Compression;
using GCallCenter.Utils;
using MahApps.Metro.IconPacks;
using NLog;
using Newtonsoft.Json;
using Logger = NLog.Logger;
using Fleck;
using System.Security.Policy;
using System.Text.Json;
using Org.BouncyCastle.Math.Field;
using System.Text;

namespace GCallCenter.Modules
{
    /// <summary>
    /// Interaction logic for MainModule.xaml
    /// </summary>
    public partial class MainModule
    {
        public class RemoteCallAction
        {
            public const string Dial = "dial";
        }
        private static readonly Logger _log = LogManager.GetLogger("MainModule");
        public string AppTempPath = "";
        public string AppCurrentTempPath = "";

        private MainWindow _mainWindow;

        // Event định nghĩa kiểu dữ liệu của sự kiện
        public event EventHandler Expand;
        public event EventHandler Collapse;

        private void OnExpand()
        {
            // Phát sự kiện khi người dùng đăng nhập thành công
            Expand?.Invoke(this, EventArgs.Empty);
        } 

        private void OnCollapse()
        {
            // Phát sự kiện khi người dùng đăng nhập thành công
            Collapse?.Invoke(this, EventArgs.Empty);
        }

        private SIPTransport _sipTransport;
        private SIPRegistrationUserAgent _registrationUserAgent;
        private MainModuleModel _vm;
        private Timer _updateDialingTimer;

        private WebSocketServer _server;
        private readonly HashSet<IWebSocketConnection> _clients = new();


        public MainModule()
        {
            InitializeComponent();
            _vm = new MainModuleModel();
            this.DataContext = _vm;
        }

        public async void Init(MainWindow mainWindow)
        {
            AppTempPath = $"{Path.GetTempPath()}GCaller";
            if (Directory.Exists(AppTempPath) == false)
                Directory.CreateDirectory(AppTempPath);
            AppCurrentTempPath = $"{AppTempPath}\\Current";
            if (Directory.Exists(AppCurrentTempPath) == false)
                Directory.CreateDirectory(AppCurrentTempPath);

            _mainWindow = mainWindow;

            HandleCheckAppVersion();

            _updateDialingTimer = new Timer();
            _updateDialingTimer.Interval = 1000;
            _updateDialingTimer.Elapsed += UpdateDialingTimerOnElapsed;
            _updateDialingTimer.Start();


            // string domain = "sip.example.com"; // Máy chủ SIP hoặc proxy


            // Lấy contact
            _vm.AccountDataSource = new ObservableCollection<AccountModel>()
            {
                // new()
                // {
                //     Extend = "10362",
                //     Password = "123456",
                //     Domain = "103.188.250.83",
                //     Source = "voip"
                // },
                // new()
                // {
                //     Extend = "10362",
                //     Password = "123456",
                //     Domain = "103.188.250.83",
                //     Source = "cskh"
                // },
                new()
                {
                    // Extend = "10362",
                    // Password = "123456",
                    // Domain = "103.188.250.83",
                    Source = "cod"
                }
            };
            var codResult = await App.Services.DialService.GetCallAccount("cod", App.Username);
            if (codResult is { Success: true, Data: { } })
            {
                _vm.AccountDataSource[0].Extend = codResult.Data.Extend;
                _vm.AccountDataSource[0].Domain = codResult.Data.Domain;
                _vm.AccountDataSource[0].Password = codResult.Data.Password;
                if (string.IsNullOrEmpty(codResult.Data.Password) == false)
                {
                    _vm.AccountDataSource[0].Password = Helpers.DecryptRsa(codResult.Data.Password);
                    // _vm.AccountDataSource[0].Password = codResult.Data.Password;
                }
            }

            // Mặc định chọn cskh
            var cskhItem = _vm.AccountDataSource.FirstOrDefault(x => x.Source == "cod");
            if (cskhItem != null)
            {
                cskhItem.IsSelected = true;
                _vm.SelectedAccountDataSource = cskhItem;
            }
            else
            {
                _vm.SelectedAccountDataSource = _vm.AccountDataSource.First();
                _vm.SelectedAccountDataSource.IsSelected = true;
            }

            // _vm.DialHistoryDataSource = new ObservableCollection<ContactModel>();
            // foreach (var dialHistory in App.Services.DialService.GetDialHistories())
            // {
            //     _vm.DialHistoryDataSource.Add(new ContactModel()
            //     {
            //         Destination = dialHistory.Destination,
            //         DestinationType = dialHistory.DestinationType,
            //         LastActiveDateTime = dialHistory.LastActiveDateTime,
            //         IsContact = dialHistory.IsContact,
            //         Histories = new ObservableCollection<ContactHistoryModel>(dialHistory.Histories.Select(x => new ContactHistoryModel()
            //         {
            //             From = x.From,
            //             Status = x.Status,
            //             CallType = x.CallType,
            //             CreatedDateTime = x.CreatedDateTime,
            //             Destination = x.Destination, Reason = x.Reason
            //         }))
            //     });
            // }
            _vm.DialHistoryDataSource = new ObservableCollection<CallHistoryByDayModel>();
            // _vm.DialHistoryDataSource = new ObservableCollection<CallHistoryByDayModel>(
            //     new List<CallHistoryByDayModel>()
            //     {
            //         new()
            //         {
            //             HistoryDateTime = DateTime.Now,
            //             Contacts = new ObservableCollection<ContactModel>(new List<ContactModel>()
            //             {
            //                 new()
            //                 {
            //                     Destination = "10366",
            //                     Histories = new ObservableCollection<ContactHistoryModel>(
            //                         new List<ContactHistoryModel>()
            //                         {
            //                             new()
            //                             {
            //                                 Destination = "10366",
            //                                 CallType = "missed_call",
            //                                 From = "10367",
            //                                 Status = "test"
            //                             }
            //                         })
            //                 },
            //                 new()
            //                 {
            //                     Destination = "10367",
            //                     Histories = new ObservableCollection<ContactHistoryModel>(
            //                         new List<ContactHistoryModel>()
            //                         {
            //                             new()
            //                             {
            //                                 Destination = "10366",
            //                                 CallType = "missed_call",
            //                                 From = "10367",
            //                                 Status = "test"
            //                             }
            //                         })
            //                 }
            //             })
            //         },
            //         new()
            //         {
            //             HistoryDateTime = DateTime.Now.AddDays(-1),
            //             Contacts = new ObservableCollection<ContactModel>(new List<ContactModel>()
            //             {
            //                 new()
            //                 {
            //                     Destination = "10366",
            //                     Histories = new ObservableCollection<ContactHistoryModel>(
            //                         new List<ContactHistoryModel>()
            //                         {
            //                             new()
            //                             {
            //                                 Destination = "10366",
            //                                 CallType = "missed_call",
            //                                 From = "10367",
            //                                 Status = "test"
            //                             }
            //                         })
            //                 }
            //             })
            //         }
            //     });
            ConnectCallCenter();
            StartWebsocketServer();

        }

        private void StartWebsocketServer()
        {
            _server = new WebSocketServer("ws://0.0.0.0:9000");
            _server.Start(socket =>
            {
                socket.OnOpen = () => HandleClientConnected(socket);
                socket.OnMessage = message => HandleMessage(socket, message);
                socket.OnClose = () => HandleClientDisconnected(socket);
                socket.OnError = exception => HandleError(socket, exception);
            });
        }

        // 🟢 Xử lý khi client kết nối
        private void HandleClientConnected(IWebSocketConnection socket)
        {
            Console.WriteLine($"✅ Client kết nối: {socket.ConnectionInfo.ClientIpAddress}:{socket.ConnectionInfo.ClientPort}");
            _clients.Add(socket);
        }

        // 🔴 Xử lý khi client ngắt kết nối
        private void HandleClientDisconnected(IWebSocketConnection socket)
        {
            Console.WriteLine("❌ Client đã ngắt kết nối.");
            _clients.Remove(socket);
        }

        // ⚠ Xử lý lỗi WebSocket
        private void HandleError(IWebSocketConnection socket, Exception exception)
        {
            Console.WriteLine($"⚠ Lỗi WebSocket: {exception.Message}");
        }

        // 📩 Xử lý tin nhắn từ client
        private void HandleMessage(IWebSocketConnection socket, string message)
        {
            _log.Info($"[HandleMessage]: {message}");

            if (IsValidJson(message))
            {
                var data = JsonConvert.DeserializeObject<RemoteCallDto>(message);
                if (data != null)
                {
                    if (data.Action == RemoteCallAction.Dial && data.Payload != null && string.IsNullOrEmpty(data.Payload.Number) == false)
                    {
                        var number = data.Payload.Number;
                        _vm.IsRemote = true;
                        _vm.DialContact = number;
                        DoDialContact();
                    }
                }
                else
                {
                    _log.Error("❌ Lỗi khi parse JSON.");
                }
            }
            else
            {
                _log.Error("❌ Tin nhắn không phải JSON hợp lệ.");
            }
        }
        private bool IsValidJson(string str)
        {
            try
            {
                JsonDocument.Parse(str);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ConnectCallCenter()
        {
            if (_vm.SelectedAccountDataSource == null || string.IsNullOrEmpty(_vm.SelectedAccountDataSource.Domain) ||
                string.IsNullOrEmpty(_vm.SelectedAccountDataSource.Extend) ||
                string.IsNullOrEmpty(_vm.SelectedAccountDataSource.Password)) return;
            _vm.IsRegisteredMessage = "Connecting...";
            _vm.IsRegisteredForegroundColor = Brushes.YellowGreen;
            _vm.IsRegisteredIconKind = PackIconMaterialDesignKind.RssFeed;
            // Tạo một đối tượng SIPTransport để quản lý giao thông SIP
            _sipTransport = new SIPTransport();
            // Add a UDP transport channel (binding to port 5060)
            _sipTransport.AddSIPChannel(new SIPUDPChannel(new IPEndPoint(IPAddress.Any, 5060)));
            _sipTransport.SIPTransportRequestReceived += SipTransportOnSIPTransportRequestReceived;
            _sipTransport.SIPBadRequestInTraceEvent += _sipTransport_SIPBadRequestInTraceEvent;
            _sipTransport.SIPTransportResponseReceived += SipTransportOnSIPTransportResponseReceived;
            _sipTransport.SIPRequestInTraceEvent += SipTransportOnSIPRequestInTraceEvent;
            _sipTransport.SIPRequestOutTraceEvent += SipTransportOnSIPRequestOutTraceEvent;
            // Tạo User Agent
            _registrationUserAgent = new SIPRegistrationUserAgent(_sipTransport, _vm.SelectedAccountDataSource.Extend,
                _vm.SelectedAccountDataSource.Password, _vm.SelectedAccountDataSource.Domain, 300, // Expiry time
                1, // Retry interval
                20, // Max retries
                10 // Minimum retries;
            );
            _registrationUserAgent.RegistrationSuccessful += RegUserAgent_RegistrationSuccessful;
            _registrationUserAgent.RegistrationFailed += RegUserAgent_RegistrationFailed;
            // Run registration asynchronously
            Task.Run(() => _registrationUserAgent.Start());

        }

        private void _sipTransport_SIPBadRequestInTraceEvent(SIPEndPoint localSIPEndPoint, SIPEndPoint remotePoint, string message, SIPValidationFieldsEnum errorField, string rawMessage)
        {
            throw new NotImplementedException();
        }

        private void SipTransportOnSIPRequestOutTraceEvent(SIPEndPoint localsipendpoint, SIPEndPoint remoteendpoint, SIPRequest siprequest)
        {
            if (siprequest.Method == SIPMethodsEnum.REGISTER)
            {

            }
        }

        private void SipTransportOnSIPRequestInTraceEvent(SIPEndPoint localEndPoint, SIPEndPoint remoteEndPoint, SIPRequest sipRequest)
        {
            // Example: Respond to OPTIONS request
            // if (sipRequest.Method != SIPMethodsEnum.OPTIONS)
            // {
            //     Trace.WriteLine($"Request received: {sipRequest.Method} from {remoteEndPoint} to {localEndPoint}");
            //     Trace.WriteLine($"Raw SIP message:\n{sipRequest.ToString()}");
            //     _sipTransport.SendResponseAsync(SIPResponse.GetResponse(localEndPoint, remoteEndPoint, SIPResponseStatusCodesEnum.Ok, "OK"));
            //     Trace.WriteLine("Responded to OPTIONS request.");
            // }
            // throw new NotImplementedException();
        }

        private Task SipTransportOnSIPTransportResponseReceived(SIPEndPoint localsipendpoint,
            SIPEndPoint remoteendpoint, SIPResponse sipresponse)
        {
            return Task.CompletedTask;
        }

        private Task SipTransportOnSIPTransportRequestReceived(SIPEndPoint localSipEndpoint, SIPEndPoint remoteEndpoint,
            SIPRequest sipRequest)
        {
            if (sipRequest.Method == SIPMethodsEnum.INVITE)
            {
                SIPUserAgent incomingCall = new SIPUserAgent(_sipTransport, null);
                var dialItem = new DialingModel()
                {
                    SipUserAgent = incomingCall,
                    State = DialingModel.Incoming,
                    Destination = sipRequest.Header.From.FromURI.UserWithoutParameters,
                    MainModuleModel = _vm,
                    RingingTime = Brushes.Gainsboro
                };
                incomingCall.ClientCallFailed += (uac, message, response) =>
                    UserAgent_ClientCallFailed(uac, message, response, dialItem);
                incomingCall.OnCallHungup += (obj) => UserAgent_OnCallHungup(obj, dialItem);
                incomingCall.ClientCallAnswered +=
                    (uac, response) => UserAgent_ClientCallAnswered(uac, response, dialItem);
                dialItem.SIPServerUserAgent = incomingCall.AcceptCall(sipRequest);
                dialItem.SIPServerUserAgent.CallCancelled += (uas, request) =>
                    SIPServerUserAgent_CallCancelled(uas, request, dialItem);

                Dispatcher.Invoke(() =>
                {
                    _vm.DialDataSource.Add(dialItem);
                    _vm.SelectedDialDataSource = dialItem;
                    _vm.ShowDialingRegion(true);
                    dialItem.CurrentContactHistory =
                        DoAddCallRecent(dialItem.Destination, DateTime.Now, CallType.Ingoing);
                });

            }

            // if (sipRequest.Method != SIPMethodsEnum.OPTIONS)
            // {
            //
            // }

            return Task.CompletedTask;
        }

        private void SIPServerUserAgent_CallCancelled(ISIPServerUserAgent uas, SIPRequest sipRequest,
            DialingModel dialingModel)
        {
            if (sipRequest != null && sipRequest.Method == SIPMethodsEnum.CANCEL)
            {
                dialingModel.State = DialingModel.CallEnded;
                if (dialingModel.CurrentContactHistory != null)
                    dialingModel.CurrentContactHistory.Status = CallStatus.Failed;
                ResetDialingRegion(dialingModel);
            }
        }


        private void UserAgent_ClientCallAnswered(ISIPClientUserAgent uac, SIPResponse sipResponse,
            DialingModel dialingModel)
        {
            if (sipResponse != null && sipResponse.Status == SIPResponseStatusCodesEnum.Ok)
            {
                dialingModel.State = DialingModel.Accepted;
                dialingModel.CreateDateTime = DateTime.Now;
                if(dialingModel.CurrentContactHistory != null)
                    dialingModel.CurrentContactHistory.Status = CallStatus.Accepted;
            }
        }

        private void UpdateDialingTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            if (_vm.DialDataSource.Count == 0) return;
            foreach (var dialingModel in _vm.DialDataSource)
            {
                if (dialingModel.State == DialingModel.Calling || dialingModel.State == DialingModel.Accepted)
                {
                    var timespan = DateTime.Now - dialingModel.CreateDateTime;
                    dialingModel.Duration = timespan.ToString(@"mm\:ss");
                }
            }

            if (_vm.SelectedDialDataSource != null)
            {
                if (_vm.SelectedDialDataSource.State == DialingModel.Incoming)
                {
                    _vm.SelectedDialDataSource.RingingTime =
                        _vm.SelectedDialDataSource.RingingTime == Brushes.Transparent
                            ? Brushes.Gainsboro
                            : Brushes.Transparent;
                    _mainWindow.SetTitleBarBackground(_vm.SelectedDialDataSource.RingingTime == Brushes.Transparent
                        ? App.AppResources.AccentGreenBrush
                        : App.AppResources.AccentGreenFocusBrush);
                }
                else
                {
                    _mainWindow.SetTitleBarBackground(App.AppResources.AccentGreenBrush);
                }
            }

        }

        private void FindContactTxt_OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                DoDialContact();
            }
        }

        private async void DoDialContact()
        {
            if (_vm.IsRegistered == false || _sipTransport == null)
            {
                return;
            }

            if (_vm.SelectedDialDataSource != null && _vm.SelectedDialDataSource.Destination == _vm.DialContact)
                return;
            OnExpand();
            var dialingItem = new DialingModel()
            {
                SipUserAgent = new SIPUserAgent(_sipTransport, null),
                State = DialingModel.Calling,
                Destination = _vm.DialContact,
                From = _vm.SelectedAccountDataSource.Extend,
                MainModuleModel = _vm,
                IsRemote = _vm.IsRemote
            };
            if (_vm.IsRemote == false)
            {
                var history = DoAddCallRecent(dialingItem.Destination, DateTime.Now, CallType.Outgoing);
                dialingItem.CurrentContactHistory = history;
            }
           
            this.Dispatcher.Invoke(() => { _vm.DialDataSource.Add(dialingItem); });
            _vm.ShowDialingRegion(true);
            _vm.DialContact = string.Empty;
            _vm.SelectedDialDataSource = dialingItem;

            string destination = $"sip:{dialingItem.Destination}@{_vm.SelectedAccountDataSource.Domain}";
            SIPURI destUri = SIPURI.ParseSIPURI(destination);
            var audioEndPoint = new WindowsAudioEndPoint(new AudioEncoder(), -1, -1);


            MediaEndPoints mediaEndPoints = new MediaEndPoints
            {
                AudioSink = audioEndPoint,
                AudioSource = audioEndPoint,
            };

            var voipMediaSession = new VoIPMediaSession(mediaEndPoints);
            voipMediaSession.AcceptRtpFromAny = true;
            dialingItem.SipUserAgent.ClientCallFailed += (uac, message, response) =>
                UserAgent_ClientCallFailed(uac, message, response, dialingItem);
            dialingItem.SipUserAgent.OnCallHungup += (obj) => UserAgent_OnCallHungup(obj, dialingItem);
            dialingItem.SipUserAgent.ClientCallAnswered +=
                (uac, response) => UserAgent_ClientCallAnswered(uac, response, dialingItem);
            // Bắt đầu cuộc gọi
            var result = await dialingItem.SipUserAgent.Call(destUri.ToString(), _vm.SelectedAccountDataSource.Extend,
                _vm.SelectedAccountDataSource.Password, voipMediaSession);
            if (dialingItem.CurrentContactHistory != null)
            {
                dialingItem.CurrentContactHistory.Status = result ? CallStatus.Accepted : CallStatus.Failed;
            }

            if (result == false)
            {
                dialingItem.State = DialingModel.CallEnded;
                ResetDialingRegion(dialingItem);
            }


        }

        private void EndCallBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: DialingModel item })
            {
                item.SipUserAgent.Cancel();
                item.State = DialingModel.CallEnded;
                ResetDialingRegion(item);
            }
        }

        private void ResetDialingRegion(DialingModel item)
        {
            _vm.IsRemote = false;
            Task.Delay(3000).ContinueWith(t =>
            {
                Dispatcher.Invoke(() =>
                {
                    _vm.DialDataSource.Remove(item);
                    if (_vm.DialDataSource.Count == 0)
                    {
                        _vm.ShowDialingRegion(false);
                        _vm.SelectedDialDataSource = null;
                        OnCollapse();
                    }
                    else
                    {
                        // Chuyển selectedItem về item cuối
                        _vm.SelectedDialDataSource = _vm.DialDataSource[^1];
                        _vm.ShowDialingRegion(true);
                    }
                });
            });
        }

        private void UserAgent_ClientCallFailed(ISIPClientUserAgent uac, string errorMessage, SIPResponse sipResponse,
            DialingModel dialingModel)
        {
            if (sipResponse == null) return;
            if (sipResponse.Status == SIPResponseStatusCodesEnum.BusyHere)
            {
                dialingModel.State = DialingModel.BusyHere;
                ResetDialingRegion(dialingModel);
            }
            else if (sipResponse.Status is SIPResponseStatusCodesEnum.Unauthorised
                     or SIPResponseStatusCodesEnum.NotFound or SIPResponseStatusCodesEnum.ProxyAuthenticationRequired
                     or SIPResponseStatusCodesEnum.TemporarilyUnavailable or SIPResponseStatusCodesEnum.RequestTimeout or SIPResponseStatusCodesEnum.AddressIncomplete)
            {
                dialingModel.State = DialingModel.Unauthorised;
                dialingModel.StateReasonTxt = sipResponse.ShortDescription;
                ResetDialingRegion(dialingModel);
            }
            if(dialingModel.CurrentContactHistory != null)
                dialingModel.CurrentContactHistory.Status = CallStatus.Failed;
        }


        private void UserAgent_OnCallHungup(SIPDialogue obj, DialingModel dialingModel)
        {
            if (obj != null)
            {
                dialingModel.State = DialingModel.CallEnded;
                ResetDialingRegion(dialingModel);
            }

        }

        private void RegUserAgent_RegistrationFailed(SIPURI arg1, SIPResponse arg2, string arg3)
        {
            _vm.IsRegistered = false;
            _vm.IsRegisteredMessage = arg2 != null ? arg2.ShortDescription : arg3;
        }

        private void RegUserAgent_RegistrationSuccessful(SIPURI arg1, SIPResponse arg2)
        {
            _vm.IsRegistered = true;
            _vm.IsRegisteredMessage = arg2.ShortDescription;
        }

        public void Exit()
        {
            _sipTransport?.Shutdown();
            _registrationUserAgent?.Stop();
        }

        private void DialpadButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                // Lấy nội dung của nút được nhấn
                string number = button.Content.ToString();
                _vm.DialContact += number;
            }
        }

        private void DialPadBtn_OnClick(object sender, RoutedEventArgs e)
        {
            _vm.IsShowDialPad = true;
        }

        private void DialBtn_OnClick(object sender, RoutedEventArgs e)
        {
            _vm.IsShowDialPad = false;
            DoDialContact();
        }

        private void AcceptCallBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: DialingModel item })
            {
                var audioEndPoint = new WindowsAudioEndPoint(new AudioEncoder(), -1, -1);


                MediaEndPoints mediaEndPoints = new MediaEndPoints
                {
                    AudioSink = audioEndPoint,
                    AudioSource = audioEndPoint,
                };

                var voipMediaSession = new VoIPMediaSession(mediaEndPoints);
                voipMediaSession.AcceptRtpFromAny = true;
                item.SipUserAgent.Answer(item.SIPServerUserAgent, voipMediaSession).ContinueWith(t =>
                {
                    if (t.Result)
                    {
                        item.State = DialingModel.Accepted;
                        OnExpand();
                    }
                });
            }
        }

        private void CallEndBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedDialDataSource != null && _vm.SelectedDialDataSource.SipUserAgent != null)
            {
                _vm.SelectedDialDataSource.SipUserAgent.Cancel();
                _vm.SelectedDialDataSource.State = DialingModel.CallEnded;
                ResetDialingRegion(_vm.SelectedDialDataSource);
            }
        }

        private void DialItem_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid { DataContext: DialingModel item })
            {
                _vm.SelectedDialDataSource = item;
            }
        }

        private void ManageAccountBtn_OnClick(object sender, RoutedEventArgs e)
        {
            _vm.IsShowManageAccount = true;
        }

        private void AccountItem_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid { DataContext: AccountModel item } && item != _vm.SelectedAccountDataSource)
            {

                item.IsSelected = true;
                _vm.SelectedAccountDataSource = item;
                CloseCurrentAccount();
                ConnectCallCenter();
                foreach (var accountModel in _vm.AccountDataSource)
                {
                    if (accountModel != item)
                        accountModel.IsSelected = false;
                }
            }
        }

        public void CloseCurrentAccount()
        {
            // Đóng tất cả các cuộc gọi nếu có
            foreach (var dialingModel in _vm.DialDataSource)
            {
                if (dialingModel.SipUserAgent != null)
                {
                    dialingModel.SipUserAgent.Cancel();
                    dialingModel.SipUserAgent.Close();
                }
            }

            _vm.DialDataSource.Clear();
            _registrationUserAgent.Stop();
            _sipTransport.Shutdown();
        }

        private async void HandleCheckAppVersion()
        {
            try
            {
                var result = await App.Services.DialService.CheckAppVersion();
                if (result.Success && result.Data != null && string.IsNullOrEmpty(result.Data.Value) == false)
                {
                    var appSetting = JsonConvert.DeserializeObject<AppVersionDto>(result.Data.Value);
                    if (appSetting == null) return;
                    string currentVersion = ConfigurationManager.AppSettings["AppVersion"];
                    var newVersion = new Version(appSetting.Version);
                    if (currentVersion != null)
                    {
                        var appVersion = new Version(currentVersion);
                        if (appVersion.CompareTo(newVersion) < 0)
                        {
                            UpdateApplicationNowBtn.Tag = appSetting;
                            CheckUpdateContainer.Visibility = Visibility.Visible;
                            UpdateInfoTxt.Text =
                                $"Ứng dụng GHTK Caller đã có phiên bản {appSetting.Version}";

                        }
                    }
                }
            }
            catch (Exception e)
            {
                _log.Error(e, $"[HandleCheckAppVersion]");
            }
            
        }

        private void UpdateApplicationNowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: AppVersionDto appVersionDto })
            {
                // Tải file mới về
                var pid = Process.GetCurrentProcess();
                var gDevices = Process.GetProcessesByName("GCallCenter");
                foreach (var process in gDevices)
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
                Helpers.DeleteInFolder(folderName);
            }

            var webClient = new WebClient();
            webClient.DownloadFileCompleted += delegate(object sender, AsyncCompletedEventArgs args)
            {

                if (File.Exists(filename))
                {
                    ZipFile.ExtractToDirectory(filename, folderName);
                    var folders = Directory.GetDirectories(folderName, "GCaller_v*");
                    if (folders.Length > 0)
                    {
                        Helpers.DeleteInFolder(AppCurrentTempPath);
                        var folder = folders[0];
                        Helpers.CopyFilesRecursively(folder, AppCurrentTempPath);
                        // Tắt app 
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                UpdateBtnIcon.Visibility = Visibility.Collapsed;
                                UpdateBtnIcon.Spin = false;
                                UpdateBtnIcon.IsEnabled = true;
                                _mainWindow.Close();
                            });
                            string sAppPath = $"{AppCurrentTempPath}\\GCaller\\GCallCenter.exe";
                            var processInfo = new ProcessStartInfo(sAppPath);
                            var format = string.Format(
                                "CheckingUpdate \" {0} \" {1}",
                                AppDomain.CurrentDomain.BaseDirectory, appVersion);
                            processInfo.Arguments = format;
                            Process.Start(processInfo);
                        });
                    }
                }
            };
            await webClient.DownloadFileTaskAsync(new Uri(url), filename);
        }

        private ContactHistoryModel DoAddCallRecent(string destination, DateTime when, string callType)
        {
            var history = new ContactHistoryModel()
            {
                Destination = destination,
                CallType = callType,
                CreatedDateTime = when
            };
            var findDialByDay = _vm.DialHistoryDataSource.FirstOrDefault(x =>
                x.HistoryDateTime.Day == when.Day && x.HistoryDateTime.Month == when.Month &&
                x.HistoryDateTime.Year == when.Year);
            if (findDialByDay == null)
            {
                findDialByDay = new CallHistoryByDayModel()
                {
                    HistoryDateTime = when,
                    Contacts = new ObservableCollection<ContactModel>()
                    {
                        new ContactModel()
                        {
                            Destination = destination,
                            LastContactHistoryModel = history
                        }
                    }
                };
                this.Dispatcher.Invoke(() =>
                {
                    _vm.DialHistoryDataSource.Add(findDialByDay);
                });
            }
            else
            {
                var findContact =  findDialByDay.Contacts.FirstOrDefault(x => x.Destination == destination);
                if (findContact == null)
                {
                    findContact = new ContactModel()
                    {
                        Destination = destination,
                        LastContactHistoryModel = history
                    };
                    this.Dispatcher.Invoke(() =>
                    {
                        findDialByDay.Contacts.Insert(0, findContact);
                    });
                    
                }
                else
                {
                    findContact.LastContactHistoryModel = history;
                }
            }

            return history;
        }

        private void ContactDialItem_OnMouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border { DataContext: ContactModel item })
            {
                SetContactDialItemHover(item, true);
            }
        }
        private void ContactDialItem_OnMouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border { DataContext: ContactModel item })
            {
                SetContactDialItemHover(item, false);
            }
        }

        private void SetContactDialItemHover(ContactModel item, bool isHover)
        {
            item.IsHover = isHover;
        }

        private void RedialBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: ContactModel item })
            {
                _vm.DialContact = item.Destination;
                DoDialContact();
            }
        }
    }
}
