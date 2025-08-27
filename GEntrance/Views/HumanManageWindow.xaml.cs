using System;
using System.Collections.Generic;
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
using GEntrance.Services;
using GEntrance.ViewModel;

namespace GEntrance.Views
{
    /// <summary>
    /// Interaction logic for HumanManageWindow.xaml
    /// </summary>
    public partial class HumanManageWindow
    {
        public HumanWindowViewModel Vm { get; set; }
        public static IBarrierService BarrierService;
        public HumanManageWindow(IBarrierService barrierService)
        {
            InitializeComponent();
            Vm = new HumanWindowViewModel();
            this.DataContext = Vm;
            BarrierService = barrierService;
            Vm.GateItemOne.CheckInTime = DateTime.Now;
            Vm.GateItemOne.DetectLicensePlate = "Không có thông tin";
            Vm.GateItemOne.DetectLicensePlateColor = MainWindow.GreenColor;
            Vm.GateItemOne.CheckInOwner = "Không có thông tin";
            Vm.GateItemOne.CheckInDepartment = "Không có thông tin";
            Vm.GateItemOne.DetectLicenseRegisteredColor = MainWindow.RedColor;
            Vm.GateItemOne.IsShowRegistered = true;
            Vm.GateItemOne.DetectLicenseRegistered = "Yêu cầu đăng ký";
        }

        private void F1Button_OnClick(object sender, RoutedEventArgs e)
        {
            
        }

        private void HumanManageWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            
        }

        private void HumanManageWindow_OnClosing(object sender, CancelEventArgs e)
        {
            this.Hide();
            e.Cancel = true;
        }
    }
}
