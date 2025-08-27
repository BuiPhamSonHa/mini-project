using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GEntrance.Dto;
using GEntrance.Services;
using GEntrance.Utils;
using GEntrance.ViewModel;
using ToastNotifications;
using ToastNotifications.Lifetime;
using ToastNotifications.Messages;
using ToastNotifications.Position;
using WG3000_COMM.Core;
using static GEntrance.Utils.Constants;

namespace GEntrance.Views
{
    /// <summary>
    /// Interaction logic for CardManagementWindow.xaml
    /// </summary>
    public partial class CardManagementWindow
    {
        /// <summary>
        /// Notification cho TradeModal
        /// </summary>
        private readonly Notifier _notifier;
        private static readonly log4net.ILog _log = Functions.GetLogger("CardManagement");
        private IBarrierService _barrierService;
        public CardManagementWindowViewModel Vm { get; set; }  
        public CardManagementWindow(IBarrierService barrierService)
        {
            InitializeComponent();
            Vm = new CardManagementWindowViewModel();
            DataContext = Vm;
            _barrierService = barrierService;
            _notifier = new Notifier(cfg =>
            {
                cfg.PositionProvider = new WindowPositionProvider(this, Corner.BottomRight, 0, 10);
                cfg.LifetimeSupervisor = new TimeAndCountBasedLifetimeSupervisor(
                    notificationLifetime: TimeSpan.FromSeconds(2),
                    maximumNotificationCount: MaximumNotificationCount.FromCount(1));
                cfg.Dispatcher = Dispatcher;
            });
        }

        private void CardManagementWindow_OnClosing(object sender, CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }

        private void CardManagementWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            Vm.RegisteredCards = new ObservableCollection<RegisteredCardModel>();
            StartConnectCtl();
            GetListRegisterPlate();
        }

        private async void GetListRegisterPlate()
        {
            var result = await _barrierService.GetRegisterPlate(type: VehicleType.Moto, true, App.StationId);
            if (result is { Success: true, Data: { Count: > 0 } })
            {
                Vm.RegisteredCards.Clear();
                foreach (var cartDto in result.Data)
                {
                    Vm.RegisteredCards.Add(new RegisteredCardModel()
                    {
                        IsEdit = true,
                        CardNumber = cartDto.CardNumber,
                        Username = cartDto.Username,
                        Fullname = cartDto.Fullname,
                        Department = cartDto.Department,
                        LicensePlate = cartDto.LicensePlate,
                        CheckCard = cartDto.CheckCard ?? true,
                    });
                }
            }
        }

        /// <summary>
        /// Xử lý khi user muốn tạo một card mới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void AddNewCardInfo_OnClick(object sender, RoutedEventArgs e)
        {
            Vm.SelectedRegisteredCard = new RegisteredCardModel();
            Vm.ModalHeader = "Tạo thẻ mới";
        }

        /// <summary>
        /// Xử lý
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void EditCardInfo_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: RegisteredCardModel registeredCardModel })
            {
                Vm.SelectedRegisteredCard = new RegisteredCardModel()
                {
                    IsEdit = registeredCardModel.IsEdit,
                    CardNumber = registeredCardModel.CardNumber,
                    Fullname = registeredCardModel.Fullname,
                    Department = registeredCardModel.Department,
                    Username = registeredCardModel.Username,
                    LicensePlate = registeredCardModel.LicensePlate,

                };
                Vm.ModalHeader = $"Thẻ {registeredCardModel.Fullname} [{registeredCardModel.CardNumber}]";
            }
        }

        private async void SaveCardInfo_OnClick(object sender, RoutedEventArgs e)
        {
            if (Vm.SelectedRegisteredCard.CardNumber == 0 ||
                string.IsNullOrEmpty(Vm.SelectedRegisteredCard.Username) ||
                string.IsNullOrEmpty(Vm.SelectedRegisteredCard.Fullname) ||
                string.IsNullOrEmpty(Vm.SelectedRegisteredCard.Department) ||
                string.IsNullOrEmpty(Vm.SelectedRegisteredCard.LicensePlate)
               )
            {
                _notifier.ShowWarning("Sai thông tin thẻ.Vui lòng thử lại");
                return;
            }
            // Đăng ký thẻ vào trong controller


            MjRegisterCard mjrc = new MjRegisterCard();

            //注册卡信息修改
            mjrc.CardID = Vm.SelectedRegisteredCard.CardNumber; //卡号 
            mjrc.Password = Vm.SelectedRegisteredCard.Password; //密码
            mjrc.ymdStart = DateTime.Now;  //起始日期
            mjrc.ymdEnd = DateTime.Now.AddYears(100);  //结束日期
            mjrc.ControlSegIndexSet(1, 1); //1号门时段
            mjrc.ControlSegIndexSet(2, 1); //2号门时段
            mjrc.ControlSegIndexSet(3, 1); //3号门时段
            mjrc.ControlSegIndexSet(4, 1); //4号门时段
            _log.Info($"[Save card info] {mjrc.CardID} {Vm.SelectedRegisteredCard.Username} {Vm.SelectedRegisteredCard.Fullname}");
            int ret = -1;
            using (wgMjControllerPrivilege pri = new wgMjControllerPrivilege())
            {
                ret = pri.AddPrivilegeOfOneCardIP(wgMjController.ControllerSN, wgMjController.IP, wgMjController.PORT, mjrc);

            }
            if (ret >= 0)
            {
                var dto = new CartDto()
                {
                    CheckCard = Vm.SelectedRegisteredCard.CheckCard,
                    CardNumber = Vm.SelectedRegisteredCard.CardNumber,
                    Username = Vm.SelectedRegisteredCard.Username,
                    Fullname = Vm.SelectedRegisteredCard.Fullname,
                    Department = Vm.SelectedRegisteredCard.Department,
                    LicensePlate = Vm.SelectedRegisteredCard.LicensePlate,
                    Type = VehicleType.Moto,
                    StationId = App.StationId
                };
                var result = await _barrierService.SaveCardInfo(new List<CartDto>() { dto });
                if (result is { Success: true })
                {
                    _notifier.ShowSuccess("Tạo quyền cho thẻ thành công");
                    Vm.SelectedRegisteredCard = new RegisteredCardModel();
                    var editModel = Vm.RegisteredCards.FirstOrDefault(x => x.CardNumber == dto.CardNumber);
                    if (editModel == null)
                    {
                        Vm.RegisteredCards.Add(new RegisteredCardModel()
                        {
                            IsEdit = true,
                            CardNumber = dto.CardNumber,
                            Username = dto.Username,
                            Fullname = dto.Fullname,
                            Department = dto.Department,
                            LicensePlate = dto.LicensePlate,
                            CheckCard = dto.CheckCard ?? true,
                        });
                    }
                    else
                    {
                        editModel.CardNumber = dto.CardNumber;
                        editModel.Username = dto.Username;
                        editModel.Fullname = dto.Fullname;
                        editModel.Department = dto.Department;
                        editModel.LicensePlate = dto.LicensePlate;
                        editModel.CheckCard = dto.CheckCard ?? true;
                    }
                }
            }
            else
            {
                _notifier.ShowError("Tạo quyền cho thẻ không thành công");
            }

        }

        private async void DeleteCardInfo_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { DataContext: RegisteredCardModel registeredCardModel })
            {
                var result = await _barrierService.DeleteCardInfo(registeredCardModel.CardNumber);
                if (result is { Success: true })
                {
                    // Xóa quyền thẻ thành công
                    Vm.RegisteredCards.Remove(registeredCardModel);
                    _notifier.ShowSuccess("Xóa quyền cho thẻ thành công");

                }
                else
                {
                    _notifier.ShowError("Xóa quyền cho thẻ không thành công");
                }
            }
        }


        wgWatchingService watching;
        wgMjController wgMjController = new wgMjController();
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
            wgMjControllerSwipeRecord record = new wgMjControllerSwipeRecord(text);
            Dispatcher.Invoke(() =>
            {
                if (Vm.SelectedRegisteredCard == null)
                    Vm.SelectedRegisteredCard = new RegisteredCardModel();
                Vm.SelectedRegisteredCard.CardNumber = record.CardID;
            });
        }

        private void ConnectCtrlBtn_OnClick(object sender, RoutedEventArgs e)
        {
            StartConnectCtl();
        }

        private void RefreshCardInfo_OnClick(object sender, RoutedEventArgs e)
        {
            GetListRegisterPlate();
        }
    }
}
