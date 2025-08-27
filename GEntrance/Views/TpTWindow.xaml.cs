using GEntrance.Connection;
using GEntrance.Dto;
using System;
using System.CodeDom;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using GEntrance.ViewModel;
using Newtonsoft.Json;
using WG3000_COMM.Core;
using MessageBox = System.Windows.MessageBox;
using GEntrance.Services;
using GEntrance.Utils;
using Microsoft.Extensions.DependencyInjection;
using static GEntrance.Utils.Constants;
using Application = System.Windows.Application;
using System.IO.Ports;
using System.IO;
using System.Text;
using System.Windows.Shapes;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GDevice.Common.BusinessModel;

namespace GEntrance.Views
{
    /// <summary>
    /// Interaction logic for TpTWindow.xaml
    /// </summary>
    public partial class TpTWindow
    {
        private static readonly log4net.ILog TptLog = Functions.GetLogger("Tpt");


        public VisionClient VisionClient { get; set; }
        wgWatchingService watching;
        wgMjController wgMjController = new wgMjController();

        private bool _isCapturing;
        private ConcurrentQueue<string> CardTriggerQueue = new ConcurrentQueue<string>();
        public TptWindowViewModel Vm { get; set; }

        private Dictionary<int, Readertem> _xeMayReaderHolder = new Dictionary<int, Readertem>();
        private Dictionary<string, LineItem> _otoLineHolder = new Dictionary<string, LineItem>();
        private Dictionary<string, LineItem> _motoLineHolder = new Dictionary<string, LineItem>();

        private Dictionary<string, Readertem> _waitingDetectReaderHolder = new Dictionary<string, Readertem>();

        private IBarrierService _barrierService;

        public static TpTWindow Instance;

        private ComPort _comPort;

        public TpTWindow(IBarrierService barrierService)
        {
            InitializeComponent();
            Vm = new TptWindowViewModel();
            DataContext = Vm;
            Vm.GateName = App.GateName;
            _barrierService = barrierService;
            Instance = this;
        }

        private void TpTWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            InitQueueCapture();
            VisionClient = new VisionClient();
            VisionClient.OnReceiveVisionData += VisionClientOnReceiveVisionData;
            StartConnectCtl();

            #region Xe máy

            Vm.LineOne.DoorNo = 1;
            Vm.LineOne.ReaderIn.Configure(1, App.LineOne, true);
            Vm.LineOne.ReaderOut.Configure(2, App.LineOne, false);
            Vm.LineOne.InitEvents();

            Vm.LineTwo.DoorNo = 2;
            Vm.LineTwo.ReaderIn.Configure(3, App.LineTwo, true);
            Vm.LineTwo.ReaderOut.Configure(4, App.LineTwo, false);
            Vm.LineTwo.InitEvents();

            _xeMayReaderHolder.Add(1, Vm.LineOne.ReaderIn);
            _xeMayReaderHolder.Add(2, Vm.LineOne.ReaderOut);
            _xeMayReaderHolder.Add(3, Vm.LineTwo.ReaderIn);
            _xeMayReaderHolder.Add(4, Vm.LineTwo.ReaderOut);

            _motoLineHolder.Add(App.LineOne, Vm.LineOne);
            _motoLineHolder.Add(App.LineTwo, Vm.LineTwo);

            #endregion

            #region Oto

            Vm.LineThree.DoorNo = 3;
            Vm.LineThree.ReaderIn.Configure(1, App.LineThree, true);
            Vm.LineThree.ReaderOut.Configure(2, App.LineThree, false);
            Vm.LineThree.InitEvents();

            Vm.LineFour.DoorNo = 4;
            Vm.LineFour.ReaderIn.Configure(3, App.LineFour, true);
            Vm.LineFour.ReaderOut.Configure(4, App.LineFour, false);
            Vm.LineFour.InitEvents();

            _otoLineHolder.Add(App.LineThree, Vm.LineThree);
            _otoLineHolder.Add(App.LineFour, Vm.LineFour);

            #endregion

            InitSerialComPorts();
            
            if (App.LayoutType == "OtoOnly")
            {
                this.LayoutMotoItemBackDrop.Visibility = Visibility.Visible;
            }
            else if (App.LayoutType == "MotoOnly")
            {
                this.LayoutOtoItemBackDrop.Visibility = Visibility.Visible;
            }

        }

        private void InitSerialComPorts()
        {
            _comPort = new ComPort();
            _comPort.OnConnectComport += ComPort_OnConnectComport;

        }

        private void ComPort_OnConnectComport(bool isConnect)
        {
            Dispatcher.Invoke(() =>
            {
                Vm.ConnectComportStatus = isConnect ? "Đã kết nối" : "Chưa kết nối";
                Vm.ConnectComportStatusForeground = isConnect ? Brushes.Lime : Brushes.Red;
            });
        }


        private void InitQueueCapture()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        if (_isCapturing == false && CardTriggerQueue.Count > 0)
                        {
                            _isCapturing = true;
                            CardTriggerQueue.TryDequeue(out var captureItem);
                            if (captureItem != null)
                                ExecuteQueueCapture(captureItem);
                        }

                        if (_waitingDetectReaderHolder.Count > 0)
                        {
                            // Nếu quá hạn thời gian chờ vision thì sẽ action luôn
                            var listHandle = new List<string>();
                            foreach (var item in _waitingDetectReaderHolder)
                            {
                                if (item.Value.CardTriggerTimeStamp < App.CTimer.ElapsedMilliseconds)
                                {
                                    listHandle.Add(item.Key);
                                    CheckCardAction(item.Value);
                                }
                            }
                            listHandle.ForEach(x=>_waitingDetectReaderHolder.Remove(x));
                        }

                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine(ex);
                    }
                    finally
                    {
                        Thread.Sleep(500);
                    }

                }
            });
        }

        private void ExecuteQueueCapture(string text)
        {
            wgMjControllerSwipeRecord record = new wgMjControllerSwipeRecord(text);

            _isCapturing = false;
            TptLog.Info($"[ExecuteQueueCapture] {record.ToDisplaySimpleInfo(false)}");
            if (record.ReasonNo == ReasonNo.SwipePass || record.ReasonNo == ReasonNo.SwipeNoPassNoPrivilege)
            {
                _xeMayReaderHolder.TryGetValue((int)record.ReaderNo, out var readerItem);
                if (readerItem != null)
                {
                    // Sự kiện quẹt thẻ
                    // Fake đây là reader no 1
                    var waitId = Guid.NewGuid().ToString();
                    var cardTriggerDto = new CardTriggerDto
                    {
                        Direction = record.IsEnterIn ? "IN" : "OUT",
                        GateId = readerItem.GateId,
                        Id = waitId,
                        OpenType = OpenType.AUTO.ToString(),
                        CardNumber = record.CardID,
                        DoorNo = record.DoorNo,
                        ReaderNo = record.ReaderNo,
                        ReasonNo = record.ReasonNo,
                        ControllerSn = record.ControllerSN,
                        EventCategory = record.eventCategory,
                        Late = false
                    };
                    var body = JsonConvert.SerializeObject(cardTriggerDto);
                    VisionClient.Send(body);

                    // Bắn log


                    readerItem.CheckInItem = null;
                    _waitingDetectReaderHolder.Add(waitId, readerItem);
                    readerItem.UpdateTriggerInfo(record);
                }
            }
            else if (record.ReasonNo == ReasonNo.MoCong)
            {
                // Sự kiện mở barier
            }

        }


        private async Task CheckCardAction(Readertem readerItem)
        {
            if (readerItem == null || readerItem.WgMjControllerSwipeRecord == null)
                return;
            var record = readerItem.WgMjControllerSwipeRecord;
            if (record.IsEnterIn)
            {
                readerItem.LineItem.ResetCheckIn();
                // Nếu user quẹt thẻ vào thì
                // Step 1: Bắn log
                var overviewImage = string.Empty;
                var licenseImage = string.Empty;
                if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                {
                    overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                    licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                }
                _barrierService.LogMoto(
                     stationId: App.StationId, 
                     gateId: readerItem.GateId, 
                     cardNumber:(int)readerItem.WgMjControllerSwipeRecord.CardID, 
                     licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ?  readerItem.DetectLicenseText : "No plate",
                     direction: GateDirectionDetect.In,
                     logTime: record.ReadDate,
                     overviewImage, licenseImage, OpenType.AUTO.ToString());
                // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                RemoteOpenDoorIp(record.DoorNo, OpenDoorBy.Auto, record.ToDisplaySimpleInfo(false));

                _barrierService.GetCardInfo(record.CardID).ContinueWith(t =>
                {
                    if (t.Result is { Success: true, Data: { } })
                    {
                        var card = t.Result.Data;
                        readerItem.CardTriggerOwner = $"{card.Fullname} ({card.Username})";
                        readerItem.CardTriggerDepartment = $"{card.Department}";
                        readerItem.SeIsRegistered(true);
                        // Xe đã đăng ký thì barier sẽ tự động mở
                    }
                    else
                    {
                        readerItem.SeIsRegistered(false);
                    }
                });
            }
            else
            {
                // Nếu user quẹt thẻ ra thì
                // Step 1: Bắn log
                var overviewImage = string.Empty;
                var licenseImage = string.Empty;
                if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                {
                    overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                    licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                }

                if (string.IsNullOrEmpty(overviewImage))
                {
                    readerItem.LineItem.DetectOverviewMessage = "Không có hình ảnh";
                }
                if (string.IsNullOrEmpty(licenseImage))
                {
                    readerItem.LineItem.DetectLicenseMessage = "Không có hình ảnh";
                }
                var logResult = await _barrierService.LogMoto(
                    stationId: App.StationId,
                    gateId: readerItem.GateId,
                    cardNumber: (int)readerItem.WgMjControllerSwipeRecord.CardID,
                    licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ? readerItem.DetectLicenseText : "No plate",
                    direction: GateDirectionDetect.Out,
                    logTime: record.ReadDate,
                    overviewImage, licenseImage, OpenType.AUTO.ToString());
                if (logResult is { Success: true, Data: { } })
                {
                    overviewImage = string.Empty;
                    licenseImage = string.Empty;
                    var licenseText = string.Empty;
                    var checkInTime = string.Empty;
                    if (logResult.Data.CheckInLog != null)
                    {
                        if (logResult.Data.CheckInLog.OverviewImages is {Count: > 0})
                        {
                            overviewImage = logResult.Data.CheckInLog.OverviewImages.First();
                        }
                        if (logResult.Data.CheckInLog.LicensePlateImages is { Count: > 0 })
                        {
                            licenseImage = logResult.Data.CheckInLog.LicensePlateImages.First();
                        }
                        if (string.IsNullOrEmpty(logResult.Data.CheckInLog.LicensePlate) == false)
                        {
                            licenseText = logResult.Data.CheckInLog.LicensePlate;
                        }
                        checkInTime = logResult.Data.CheckInLog.LogTime.ToString("dd/MM/yyyy HH:mm:ss");
                    }

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        // Hiển thị thông tin checkIn của card này
                        readerItem.CheckInItem = new CheckInItem()
                        {
                            CardTriggerDateTime = checkInTime
                        };
                        if (string.IsNullOrEmpty(overviewImage) == false)
                        {
                            BitmapImage bi = new BitmapImage();
                            // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                            bi.BeginInit();
                            bi.UriSource = new Uri(overviewImage);
                            bi.EndInit();
                            readerItem.CheckInItem.DetectOverviewImage = bi;
                        }
                        if (string.IsNullOrEmpty(licenseImage) == false)
                        {
                            BitmapImage bi = new BitmapImage();
                            // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                            bi.BeginInit();
                            bi.UriSource = new Uri(licenseImage);
                            bi.EndInit();
                            readerItem.CheckInItem.DetectLicenseImage = bi;
                        }

                        readerItem.CheckInItem.DetectLicenseText = licenseText;

                        if (readerItem.CheckInItem.DetectLicenseImage != null)
                        {
                            readerItem.LineItem.DetectCheckInOverviewMessage = string.Empty;
                        }
                        if (readerItem.CheckInItem.DetectOverviewImage != null)
                        {
                            readerItem.LineItem.DetectCheckInLicenseMessage = string.Empty;
                        }

                    });
                    
                }
                RemoteOpenDoorIp(record.DoorNo, OpenDoorBy.Auto, record.ToDisplaySimpleInfo(false));
                // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                _barrierService.GetCardInfo(record.CardID).ContinueWith(t =>
                {
                    if (t.Result is { Success: true, Data: { } })
                    {
                        var card = t.Result.Data;
                        readerItem.CardTriggerOwner = $"{card.Fullname} ({card.Username})";
                        readerItem.CardTriggerDepartment = $"{card.Department}";
                        readerItem.SeIsRegistered(true);
                        // Xe đã đăng ký thì barier sẽ tự động mở
                    }
                    else
                    {
                        readerItem.SeIsRegistered(false);
                    }
                });
            }
        }

        /// <summary>
        /// Nhận data từ vision
        /// </summary>
        /// <param name="text"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void VisionClientOnReceiveVisionData(string text)
        {
            try
            {
                // Trace.WriteLine(text);
                var detectInfo = JsonConvert.DeserializeObject<GateInfoDto>(text);
                if (detectInfo != null)
                {
                    if (detectInfo.Type == "CAR")
                    {
                        ExecuteDetectCar(detectInfo);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(detectInfo.Id) == false)
                        {
                            if (_waitingDetectReaderHolder.TryGetValue(detectInfo.Id, out var readerItem))
                            {
                                _waitingDetectReaderHolder.Remove(detectInfo.Id);
                                readerItem.UpdateDetectInfo(detectInfo);
                                CheckCardAction(readerItem);
                            }
                            else
                            {
                                ExecuteDetectMoto(detectInfo);
                            }
                        }
                        
                    }
                    
                }
            }
            catch (Exception e)
            {
                Trace.WriteLine(e);
                TptLog.Error($"[VisionClientOnReceiveVisionData]", e);
            }
        }

        private ConcurrentDictionary<string, long> _inCarDetectPlateHolder = new ConcurrentDictionary<string, long>();
        private ConcurrentDictionary<string, long> _outCarDetectPlateHolder = new ConcurrentDictionary<string, long>();

        private bool IsValidPlate(string plate)
        {
            if(string.IsNullOrEmpty(plate)) return false;
            var format = plate.Replace("-", "").Replace("_", "").Replace(".", "").Replace(" ", "");
            var regex = new Regex("^\\d{2}[A-Z0-9]{1,2}\\d{4,5}$");
            return regex.IsMatch(format);
        }

        public void ExecuteDetectCar(GateInfoDto detectInfo)
        {
            if (_otoLineHolder.TryGetValue(detectInfo.GateId.ToString(), out var lineItem) && lineItem != null)
            {
                if (detectInfo.Direction == "IN")
                {
                    var readerItem = lineItem.ReaderIn;
                    readerItem.CardTriggerDateTime = DateTime.Now.ToString(Constants.Ddmmyyyyhhmmss);
                    readerItem.UpdateDetectInfo(detectInfo);
                    // Nếu user quẹt thẻ vào thì
                    // Step 1: Bắn log
                    readerItem.LineItem.SelectedReader = readerItem;
                    readerItem.LineItem.ResetCheckIn();

                    var overviewImage = string.Empty;
                    var licenseImage = string.Empty;
                    var detectPlate = string.Empty;
                    if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                    {
                        overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                        licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                        detectPlate = readerItem.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                    }


                    if (IsValidPlate(detectPlate) == false)
                        return;


                    if (string.IsNullOrEmpty(detectPlate) == false &&
                        _inCarDetectPlateHolder.TryGetValue(detectPlate, out var timeStamp))
                    {
                        if (timeStamp > App.CTimer.ElapsedMilliseconds)
                            return;
                    }

                    if (string.IsNullOrEmpty(detectPlate) == false)
                    {
                        var stamp = App.CTimer.ElapsedMilliseconds + App.DelayPushLog;
                        _inCarDetectPlateHolder.AddOrUpdate(detectPlate, stamp, (s, l) => stamp);
                    }

                    
                    // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                    // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                    _barrierService.GetRegisterPlate(VehicleType.CAR, false, App.StationId).ContinueWith(t =>
                    {
                        var isDetectWhiteList = false;
                        if (t.Result is { Success: true, Data: { } })
                        {
                            var listLicensePlate = t.Result.Data;
                            if (listLicensePlate is { Count: > 0 })
                            {
                                var findedPlate = listLicensePlate.FirstOrDefault(x =>
                                    string.IsNullOrEmpty(x.LicensePlate) == false &&
                                    string.IsNullOrEmpty(detectPlate) &&
                                    x.LicensePlate.ToLower().Trim() == detectPlate.ToLower().Trim());
                                if (findedPlate != null)
                                {
                                    isDetectWhiteList = true;
                                    // Xe đã đăng ký thì barier sẽ tự động mở
                                    readerItem.CardTriggerOwner = $"{findedPlate.Fullname} ({findedPlate.Username})";
                                    readerItem.CardTriggerDepartment = $"{findedPlate.Department}";
                                    readerItem.SeIsRegistered(true);
                                    _barrierService.Log(
                                         stationId: App.StationId,
                                         gateId: readerItem.GateId,
                                         licensePlate: detectPlate,
                                         direction: GateDirectionDetect.In,
                                         logTime: DateTime.Now, 
                                         overviewImage, licenseImage, OpenType.AUTO_WHITELIST.ToString());
                                    ExecuteOpenBarrier(OpenType.AUTO_WHITELIST);
                                }
                            }
                        }

                        if (isDetectWhiteList == false)
                        {
                            if (string.IsNullOrEmpty(detectPlate) == false)
                            {
                                ExecuteOpenBarrier(OpenType.AUTO);
                            }
                            // Nếu không detect được biển số thì log là Auto
                            readerItem.SeIsRegistered(false);
                            _barrierService.Log(
                                        stationId: App.StationId,
                                        gateId: readerItem.GateId,
                                        licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ? readerItem.DetectLicenseText : "No license plate",
                                        direction: GateDirectionDetect.In,
                                        logTime: DateTime.Now,
                                        overviewImage, licenseImage, OpenType.AUTO.ToString());
                        }
                    });
                }
                else
                {
                    // Detect có xe ra
                    var readerItem = lineItem.ReaderOut;
                    readerItem.UpdateDetectInfo(detectInfo);
                    readerItem.LineItem.SelectedReader = readerItem;
                    readerItem.LineItem.ResetCheckIn();

                    var overviewImage = string.Empty;
                    var licenseImage = string.Empty;
                    var detectPlate = string.Empty;
                    if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                    {
                        overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                        licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                        detectPlate = readerItem.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                    }
                    if (IsValidPlate(detectPlate) == false)
                        return;

                    if (string.IsNullOrEmpty(detectPlate) == false &&
                        _outCarDetectPlateHolder.TryGetValue(detectPlate, out var timeStamp))
                    {
                        if (timeStamp > App.CTimer.ElapsedMilliseconds)
                            return;
                    }

                    if (string.IsNullOrEmpty(detectPlate) == false)
                    {
                        var stamp = App.CTimer.ElapsedMilliseconds + App.DelayPushLog;
                        _outCarDetectPlateHolder.AddOrUpdate(detectPlate, stamp, (s, l) => stamp);
                    }


                    // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                    // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                    _barrierService.GetRegisterPlate(VehicleType.CAR, false, App.StationId).ContinueWith(async t =>
                    {
                        BaseResponse<CheckingDto> logResult = null;
                        var isDetectWhiteList = false;
                        if (t.Result is { Success: true, Data: { } })
                        {
                            var listLicensePlate = t.Result.Data;
                            if (listLicensePlate is { Count: > 0 })
                            {
                                var findedPlate = listLicensePlate.FirstOrDefault(x =>
                                    string.IsNullOrEmpty(x.LicensePlate) == false &&
                                    string.IsNullOrEmpty(detectPlate) &&
                                    x.LicensePlate.ToLower().Trim() == detectPlate.ToLower().Trim());
                                if (findedPlate != null)
                                {
                                    isDetectWhiteList = true;
                                    // Xe đã đăng ký thì barier sẽ tự động mở
                                    readerItem.CardTriggerOwner = $"{findedPlate.Fullname} ({findedPlate.Username})";
                                    readerItem.CardTriggerDepartment = $"{findedPlate.Department}";
                                    readerItem.SeIsRegistered(true);
                                    logResult = await _barrierService.Log(
                                         stationId: App.StationId,
                                         gateId: readerItem.GateId,
                                         licensePlate: detectPlate,
                                         direction: GateDirectionDetect.Out,
                                         logTime: DateTime.Now,
                                         overviewImage, licenseImage, OpenType.AUTO_WHITELIST.ToString());
                                    ExecuteOpenBarrier(OpenType.AUTO_WHITELIST);
                                }
                            }
                        }

                        if (isDetectWhiteList == false)
                        {
                            if (string.IsNullOrEmpty(detectPlate) == false)
                            {
                                ExecuteOpenBarrier(OpenType.AUTO);
                            }
                            // Nếu không detect được biển số thì log là Auto
                            readerItem.SeIsRegistered(false);
                            logResult = await _barrierService.Log(
                                        stationId: App.StationId,
                                        gateId: readerItem.GateId,
                                        licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ? readerItem.DetectLicenseText : "No license plate",
                                        direction: GateDirectionDetect.Out,
                                        logTime: DateTime.Now,
                                        overviewImage, licenseImage, OpenType.AUTO.ToString());
                        }

                        if (logResult is { Success: true, Data: { } })
                        {
                            overviewImage = string.Empty;
                            licenseImage = string.Empty;
                            var licenseText = string.Empty;
                            var checkInTime = string.Empty;
                            if (logResult.Data.CheckInLog != null)
                            {
                                if (logResult.Data.CheckInLog.OverviewImages is { Count: > 0 })
                                {
                                    overviewImage = logResult.Data.CheckInLog.OverviewImages.First();
                                }
                                if (logResult.Data.CheckInLog.LicensePlateImages is { Count: > 0 })
                                {
                                    licenseImage = logResult.Data.CheckInLog.LicensePlateImages.First();
                                }
                                if (string.IsNullOrEmpty(logResult.Data.CheckInLog.LicensePlate) == false)
                                {
                                    licenseText = logResult.Data.CheckInLog.LicensePlate;
                                }
                                checkInTime = logResult.Data.CheckInLog.LogTime.ToString("dd/MM/yyyy HH:mm:ss");
                            }

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                // Hiển thị thông tin checkIn của card này
                                readerItem.CheckInItem = new CheckInItem()
                                {
                                    CardTriggerDateTime = checkInTime
                                };
                                if (string.IsNullOrEmpty(overviewImage) == false)
                                {
                                    BitmapImage bi = new BitmapImage();
                                    // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                                    bi.BeginInit();
                                    bi.UriSource = new Uri(overviewImage);
                                    bi.EndInit();
                                    readerItem.CheckInItem.DetectOverviewImage = bi;
                                }
                                if (string.IsNullOrEmpty(licenseImage) == false)
                                {
                                    BitmapImage bi = new BitmapImage();
                                    // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                                    bi.BeginInit();
                                    bi.UriSource = new Uri(licenseImage);
                                    bi.EndInit();
                                    readerItem.CheckInItem.DetectLicenseImage = bi;
                                }

                                readerItem.CheckInItem.DetectLicenseText = licenseText;

                                if (readerItem.CheckInItem.DetectLicenseImage != null)
                                {
                                    readerItem.LineItem.DetectCheckInOverviewMessage = string.Empty;
                                }
                                if (readerItem.CheckInItem.DetectOverviewImage != null)
                                {
                                    readerItem.LineItem.DetectCheckInLicenseMessage = string.Empty;
                                }

                            });
                        }
                    });
                }
            }
        }


        public void ExecuteDetectMoto(GateInfoDto detectInfo)
        {
            if (_motoLineHolder.TryGetValue(detectInfo.GateId.ToString(), out var lineItem) && lineItem != null)
            {
                if (detectInfo.Direction == "IN")
                {
                    var readerItem = lineItem.ReaderIn;
                    readerItem.CardTriggerDateTime = DateTime.Now.ToString(Constants.Ddmmyyyyhhmmss);
                    readerItem.UpdateDetectInfo(detectInfo);
                    // Nếu user quẹt thẻ vào thì
                    // Step 1: Bắn log
                    readerItem.LineItem.SelectedReader = readerItem;
                    readerItem.LineItem.ResetCheckIn();

                    var overviewImage = string.Empty;
                    var licenseImage = string.Empty;
                    var detectPlate = string.Empty;
                    if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                    {
                        overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                        licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                        detectPlate = readerItem.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                    }


                    if (IsValidPlate(detectPlate) == false)
                        return;


                    if (string.IsNullOrEmpty(detectPlate) == false &&
                        _inCarDetectPlateHolder.TryGetValue(detectPlate, out var timeStamp))
                    {
                        if (timeStamp > App.CTimer.ElapsedMilliseconds)
                            return;
                    }

                    if (string.IsNullOrEmpty(detectPlate) == false)
                    {
                        var stamp = App.CTimer.ElapsedMilliseconds + App.DelayPushLog;
                        _inCarDetectPlateHolder.AddOrUpdate(detectPlate, stamp, (s, l) => stamp);
                    }


                    // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                    // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                    _barrierService.GetRegisterPlate(VehicleType.CAR, false, App.StationId).ContinueWith(t =>
                    {
                        var isDetectWhiteList = false;
                        if (t.Result is { Success: true, Data: { } })
                        {
                            var listLicensePlate = t.Result.Data;
                            if (listLicensePlate is { Count: > 0 })
                            {
                                var findedPlate = listLicensePlate.FirstOrDefault(x =>
                                    string.IsNullOrEmpty(x.LicensePlate) == false &&
                                    string.IsNullOrEmpty(detectPlate) &&
                                    x.LicensePlate.ToLower().Trim() == detectPlate.ToLower().Trim());
                                if (findedPlate != null)
                                {
                                    isDetectWhiteList = true;
                                    // Xe đã đăng ký thì barier sẽ tự động mở
                                    readerItem.CardTriggerOwner = $"{findedPlate.Fullname} ({findedPlate.Username})";
                                    readerItem.CardTriggerDepartment = $"{findedPlate.Department}";
                                    readerItem.SeIsRegistered(true);
                                    _barrierService.Log(
                                         stationId: App.StationId,
                                         gateId: readerItem.GateId,
                                         licensePlate: detectPlate,
                                         direction: GateDirectionDetect.In,
                                         logTime: DateTime.Now,
                                         overviewImage, licenseImage, OpenType.AUTO_WHITELIST.ToString());
                                    ExecuteOpenBarrier(OpenType.AUTO_WHITELIST);
                                }
                            }
                        }

                        if (isDetectWhiteList == false)
                        {
                            if (string.IsNullOrEmpty(detectPlate) == false)
                            {
                                ExecuteOpenBarrier(OpenType.AUTO);
                            }
                            // Nếu không detect được biển số thì log là Auto
                            readerItem.SeIsRegistered(false);
                            _barrierService.Log(
                                        stationId: App.StationId,
                                        gateId: readerItem.GateId,
                                        licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ? readerItem.DetectLicenseText : "No license plate",
                                        direction: GateDirectionDetect.In,
                                        logTime: DateTime.Now,
                                        overviewImage, licenseImage, OpenType.AUTO.ToString());
                        }
                    });
                }
                else
                {
                    // Detect có xe ra
                    var readerItem = lineItem.ReaderOut;
                    readerItem.UpdateDetectInfo(detectInfo);
                    readerItem.LineItem.SelectedReader = readerItem;
                    readerItem.LineItem.ResetCheckIn();

                    var overviewImage = string.Empty;
                    var licenseImage = string.Empty;
                    var detectPlate = string.Empty;
                    if (readerItem.VisionDetectDto is { DetectPlates.Count: > 0 })
                    {
                        overviewImage = readerItem.VisionDetectDto.DetectPlates[0].Image;
                        licenseImage = readerItem.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                        detectPlate = readerItem.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                    }
                    if (IsValidPlate(detectPlate) == false)
                        return;

                    if (string.IsNullOrEmpty(detectPlate) == false &&
                        _outCarDetectPlateHolder.TryGetValue(detectPlate, out var timeStamp))
                    {
                        if (timeStamp > App.CTimer.ElapsedMilliseconds)
                            return;
                    }

                    if (string.IsNullOrEmpty(detectPlate) == false)
                    {
                        var stamp = App.CTimer.ElapsedMilliseconds + App.DelayPushLog;
                        _outCarDetectPlateHolder.AddOrUpdate(detectPlate, stamp, (s, l) => stamp);
                    }


                    // Step 2: Kiểm tra thẻ này đã được đăng ký chưa
                    // Nếu thẻ được đăng ký rồi thì tự động mở cổng luôn
                    _barrierService.GetRegisterPlate(VehicleType.CAR, false, App.StationId).ContinueWith(async t =>
                    {
                        BaseResponse<CheckingDto> logResult = null;
                        var isDetectWhiteList = false;
                        if (t.Result is { Success: true, Data: { } })
                        {
                            var listLicensePlate = t.Result.Data;
                            if (listLicensePlate is { Count: > 0 })
                            {
                                var findedPlate = listLicensePlate.FirstOrDefault(x =>
                                    string.IsNullOrEmpty(x.LicensePlate) == false &&
                                    string.IsNullOrEmpty(detectPlate) &&
                                    x.LicensePlate.ToLower().Trim() == detectPlate.ToLower().Trim());
                                if (findedPlate != null)
                                {
                                    isDetectWhiteList = true;
                                    // Xe đã đăng ký thì barier sẽ tự động mở
                                    readerItem.CardTriggerOwner = $"{findedPlate.Fullname} ({findedPlate.Username})";
                                    readerItem.CardTriggerDepartment = $"{findedPlate.Department}";
                                    readerItem.SeIsRegistered(true);
                                    logResult = await _barrierService.Log(
                                         stationId: App.StationId,
                                         gateId: readerItem.GateId,
                                         licensePlate: detectPlate,
                                         direction: GateDirectionDetect.Out,
                                         logTime: DateTime.Now,
                                         overviewImage, licenseImage, OpenType.AUTO_WHITELIST.ToString());
                                    ExecuteOpenBarrier(OpenType.AUTO_WHITELIST);
                                }
                            }
                        }

                        if (isDetectWhiteList == false)
                        {
                            if (string.IsNullOrEmpty(detectPlate) == false)
                            {
                                ExecuteOpenBarrier(OpenType.AUTO);
                            }
                            // Nếu không detect được biển số thì log là Auto
                            readerItem.SeIsRegistered(false);
                            logResult = await _barrierService.Log(
                                        stationId: App.StationId,
                                        gateId: readerItem.GateId,
                                        licensePlate: string.IsNullOrEmpty(readerItem.DetectLicenseText) == false ? readerItem.DetectLicenseText : "No license plate",
                                        direction: GateDirectionDetect.Out,
                                        logTime: DateTime.Now,
                                        overviewImage, licenseImage, OpenType.AUTO.ToString());
                        }

                        if (logResult is { Success: true, Data: { } })
                        {
                            overviewImage = string.Empty;
                            licenseImage = string.Empty;
                            var licenseText = string.Empty;
                            var checkInTime = string.Empty;
                            if (logResult.Data.CheckInLog != null)
                            {
                                if (logResult.Data.CheckInLog.OverviewImages is { Count: > 0 })
                                {
                                    overviewImage = logResult.Data.CheckInLog.OverviewImages.First();
                                }
                                if (logResult.Data.CheckInLog.LicensePlateImages is { Count: > 0 })
                                {
                                    licenseImage = logResult.Data.CheckInLog.LicensePlateImages.First();
                                }
                                if (string.IsNullOrEmpty(logResult.Data.CheckInLog.LicensePlate) == false)
                                {
                                    licenseText = logResult.Data.CheckInLog.LicensePlate;
                                }
                                checkInTime = logResult.Data.CheckInLog.LogTime.ToString("dd/MM/yyyy HH:mm:ss");
                            }

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                // Hiển thị thông tin checkIn của card này
                                readerItem.CheckInItem = new CheckInItem()
                                {
                                    CardTriggerDateTime = checkInTime
                                };
                                if (string.IsNullOrEmpty(overviewImage) == false)
                                {
                                    BitmapImage bi = new BitmapImage();
                                    // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                                    bi.BeginInit();
                                    bi.UriSource = new Uri(overviewImage);
                                    bi.EndInit();
                                    readerItem.CheckInItem.DetectOverviewImage = bi;
                                }
                                if (string.IsNullOrEmpty(licenseImage) == false)
                                {
                                    BitmapImage bi = new BitmapImage();
                                    // BitmapImage.UriSource must be in a BeginInit/EndInit block.
                                    bi.BeginInit();
                                    bi.UriSource = new Uri(licenseImage);
                                    bi.EndInit();
                                    readerItem.CheckInItem.DetectLicenseImage = bi;
                                }

                                readerItem.CheckInItem.DetectLicenseText = licenseText;

                                if (readerItem.CheckInItem.DetectLicenseImage != null)
                                {
                                    readerItem.LineItem.DetectCheckInOverviewMessage = string.Empty;
                                }
                                if (readerItem.CheckInItem.DetectOverviewImage != null)
                                {
                                    readerItem.LineItem.DetectCheckInLicenseMessage = string.Empty;
                                }

                            });
                        }
                    });
                }
            }
        }

        public void StartConnectCtl()
        {

            if (watching == null)
            {
                watching = new wgWatchingService();  //Dịch vụ giám sát tải
                watching.EventHandler += EvtNewInfoCallBack; //事件处理
            }
            else
            {
                watching.EventHandler -= EvtNewInfoCallBack; //事件处理
                watching.EventHandler += EvtNewInfoCallBack; //事件处理
            }
            wgMjController.ControllerSN = Convert.ToInt32(App.ControllerSn);
            wgMjController.IP = App.ControllerIp;
            wgMjController.PORT = Convert.ToInt32(App.ControllerPort);
            watching.WatchingController = new Dictionary<int, wgMjController>()
            {
                {wgMjController.ControllerSN, wgMjController}
            };
        }

        private void EvtNewInfoCallBack(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;
            TptLog.Info($"[EvtNewInfoCallBack] {text}");
            CardTriggerQueue.Enqueue(text);
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
           
        }


        private void F1Button_OnClick(object sender, RoutedEventArgs e)
        {
            DoF1Execute();
        }

        private void F2Button_OnClick(object sender, RoutedEventArgs e)
        {
            DoF2Execute();
        }

        private void F3Button_OnClick(object sender, RoutedEventArgs e)
        {
            DoF3Execute();
        }

        private void F4Button_OnClick(object sender, RoutedEventArgs e)
        {
            DoF4Execute();
        }

        private void F5Button_OnClick(object sender, RoutedEventArgs e)
        {

        }


        private void SwitchF1_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            DoF1Execute();
        }
        private void SwitchF2_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            DoF2Execute();
        }
        private void SwitchF3_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            DoF3Execute();
        }
        private void SwitchF4_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            DoF4Execute();
        }
        private void DoF1Execute()
        {
            RemoteOpenDoorIp(Vm.LineOne.DoorNo, OpenDoorBy.Manual, "Bảo vệ mở cổng bằng tay");
        }
        private void DoF2Execute()
        {
            RemoteOpenDoorIp(Vm.LineTwo.DoorNo, OpenDoorBy.Manual, "Bảo vệ mở cổng bằng tay");
        }
        private void DoF3Execute()
        {
            if (Vm.LineThree.SelectedReader != null)
            {
                var overviewImage = string.Empty;
                var licenseImage = string.Empty;
                var detectPlate = string.Empty;
                if (Vm.LineThree.SelectedReader.VisionDetectDto is { DetectPlates.Count: > 0 })
                {
                    overviewImage = Vm.LineThree.SelectedReader.VisionDetectDto.DetectPlates[0].Image;
                    licenseImage = Vm.LineThree.SelectedReader.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                    detectPlate = Vm.LineThree.SelectedReader.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                }
                // Log lại
                _barrierService.Log(
                    stationId: App.StationId,
                    gateId: Vm.LineThree.SelectedReader.GateId,
                    licensePlate: string.IsNullOrEmpty(detectPlate) == false ? detectPlate : "",
                    direction: Vm.LineThree.SelectedReader.IsEnterIn ? GateDirectionDetect.In : GateDirectionDetect.Out,
                    logTime: DateTime.Now,
                    overviewImage, licenseImage, OpenType.MANUAL.ToString());
            }
            ExecuteOpenBarrier(OpenType.MANUAL);
        }

        private void DoF4Execute()
        {
            if (Vm.LineFour.SelectedReader != null)
            {
                var overviewImage = string.Empty;
                var licenseImage = string.Empty;
                var detectPlate = string.Empty;
                if (Vm.LineFour.SelectedReader.VisionDetectDto is { DetectPlates.Count: > 0 })
                {
                    overviewImage = Vm.LineFour.SelectedReader.VisionDetectDto.DetectPlates[0].Image;
                    licenseImage = Vm.LineFour.SelectedReader.VisionDetectDto.DetectPlates[0].LicensePlateImage;
                    detectPlate = Vm.LineFour.SelectedReader.VisionDetectDto.DetectPlates[0].DetectedLicensePlate;
                }
                // Log lại
                _barrierService.Log(
                    stationId: App.StationId,
                    gateId: Vm.LineFour.SelectedReader.GateId,
                    licensePlate: string.IsNullOrEmpty(detectPlate) == false ? detectPlate : "",
                    direction: Vm.LineThree.SelectedReader.IsEnterIn ? GateDirectionDetect.In : GateDirectionDetect.Out,
                    logTime: DateTime.Now,
                    overviewImage, licenseImage, OpenType.MANUAL.ToString());
            }
            ExecuteOpenBarrier(OpenType.MANUAL);
        }

        private void SwitchF5_OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            DoF5Execute();
        }
            
        
        private void DoF5Execute()
        {

        }

        private void SetupControllerBtn_OnClick(object sender, RoutedEventArgs e)
        {
            using (var control = new wgMjController())
            {
                control.NetIPConfigure(App.ControllerSn, App.ControllerMac, App.ControllerIp, App.ControllerMask, App.ControllerGateway, App.ControllerPort, App.ControllerPcIp);
            }

            MessageBox.Show("Setup controller");
        }
        private void ConnectControllerBtn_OnClick(object sender, RoutedEventArgs e)
        {
            StartConnectCtl();
        }
        private void CheckControllerStatusBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (watching != null)
            {
                wgMjControllerRunInformation conRunInfo = null;
                int commStatus;
                commStatus = watching.CheckControllerCommStatus(Convert.ToInt32(App.ControllerSn), ref conRunInfo);
                if (commStatus == -1)
                {
                    ////实时监控 超过3秒后 仍未通信上, 则提示未连接
                    /*                            MessageBox.Show("Status: failed");
                    */
                    MessageBox.Show("Status: failed");
                }
                else if (commStatus == 1)
                {
                    MessageBox.Show("Status: OK");
                    // /*MessageBox.Show("Status: OK");
                    // MessageBox.Show("Clock: ", conRunInfo.dtNow.ToString("yyyy-MM-dd HH:mm:ss"));*/

                }
            }
        }

        private void CardManagementBtn_OnClick(object sender, RoutedEventArgs e)
        {
            var cardWindow = App.DiServiceProvider.GetService<CardManagementWindow>();
            cardWindow.Owner = this;
            cardWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            cardWindow.ShowDialog();
        }

        /// <summary>
        /// Mở cổng
        /// </summary>
        /// <param name="record"></param>
        /// <param name="by"></param>
        public void RemoteOpenDoorIp(int doorNo, string by, string message)
        {
           var result = wgMjController.RemoteOpenDoorIP(doorNo);
           if (result > 0)
           {
                TptLog.Info($"[RemoteOpenDoorIp by {by}] Success {message}");
           }
           else
           {
               TptLog.Info($"[RemoteOpenDoorIp by {by}] Failed {message}");
           }
        }


        private void ScanPortsBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (_comPort != null)
            {
                _comPort.Init();
            }
        }


        private void ExecuteOpenBarrier(OpenType openType)
        {
            try
            {
                if (_comPort.SerialPort != null)
                {
                    if (_comPort.OpenBarrier())
                    {
                        TptLog.Info($"[ExecuteOpenBarrier] Open barier success");
                    }
                    else
                    {
                        TptLog.Error($"[ExecuteOpenBarrier] Open barier fail");
                    }

                    if (!App.SerialPortVersion.Equals("1"))
                    {
                        Task.Delay(500).ContinueWith(t => { _comPort.CloseRelayOpenBarrier(); });
                    }
                }
                else
                {
                    _comPort.Init().ContinueWith(t =>
                    {
                        if (_comPort.SerialPort != null)
                        {
                            if (_comPort.OpenBarrier())
                            {
                                TptLog.Info($"[ExecuteOpenBarrier] Open barier success");
                            }
                            else
                            {
                                TptLog.Error($"[ExecuteOpenBarrier] Open barier fail");
                            }

                            if (!App.SerialPortVersion.Equals("1"))
                            {
                                Task.Delay(500).ContinueWith(t => { _comPort.CloseRelayOpenBarrier(); });
                            }
                        }
                    });
                    
                }
            }
            catch (Exception ex)
            {
                TptLog.Error($"[ExecuteOpenBarrier] Open barier fail", ex);
            }
            
        }

        private void TpTWindow_Closing(object sender, EventArgs e)
        {
            Application.Current.Shutdown();
            Environment.Exit(0);
        }

        private void CloseBarierBtn_OnClick(object sender, RoutedEventArgs e)
        {
            bool openSuccess = false;
            try
            {
                if (_comPort.SerialPort != null)
                {
                    if (_comPort.CloseBarrier())
                    {
                        TptLog.Info($"[ExecuteCloseBarrier] Close barier success");
                    }
                    else
                    {
                        TptLog.Error($"[ExecuteCloseBarrier] Close barier fail");
                    }

                    if (!App.SerialPortVersion.Equals("1"))
                    {
                        Task.Delay(500).ContinueWith(t => { _comPort.CloseRelayOpenBarrier(); });
                    }
                }
                else
                {
                    _comPort.Init().ContinueWith(t =>
                    {
                        if (_comPort.SerialPort != null)
                        {
                            if (_comPort.CloseBarrier())
                            {
                                TptLog.Info($"[ExecuteCloseBarrier] Close barier success");
                            }
                            else
                            {
                                TptLog.Error($"[ExecuteCloseBarrier] Close barier fail");
                            }

                            if (!App.SerialPortVersion.Equals("1"))
                            {
                                Task.Delay(500).ContinueWith(t => { _comPort.CloseRelayOpenBarrier(); });
                            }
                        }
                    });
                    
                }
            }
            catch (Exception ex)
            {
                TptLog.Error($"[ExecuteCloseBarrier] Close barier fail", ex);
            }
        }
    }
}
