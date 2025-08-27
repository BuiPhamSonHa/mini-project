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
using GDevice.Common.Dto;
using GDevice.Common.UIModel;
using GDevice.Common.Utils;
using ToastNotifications.Messages;

namespace GDevice.Component.Modal
{
    /// <summary>
    /// Interaction logic for IncidentTruckModal.xaml
    /// </summary>
    public partial class IncidentTruckModal
    {
        private TruckCameraModel _truckCameraModel;
        public IncidentTruckModal()
        {
            InitializeComponent();
        }

        public void SetDataSource(TruckCameraModel truckCameraModel)
        {
            StationTxt.Text = truckCameraModel.StationName;
            PlateTxt.Text = truckCameraModel.LicensePlate;
            ChannelTxt.Text = truckCameraModel.CameraName;
            _truckCameraModel = truckCameraModel;
        }

        private void BackButton_OnClick(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            HandleResetUi();
        }

        public void HandleResetUi()
        {
            StationTxt.Text = "";
            PlateTxt.Text = "";
            ChannelTxt.Text = "";
            DescriptionTxt.Text = "";
            ResultMessageTxt.Text = "";
        }


        private async void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(DescriptionTxt.Text))
                {
                    ResultMessageTxt.Text = $"Nhập mô tả lỗi";
                    ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                    return;
                }
                var data = new IncidentTruckDto()
                {
                    Description = DescriptionTxt.Text,
                    DeviceId = _truckCameraModel.Sn,
                    DeviceType = "CAMERA_TRUCK",
                    StationId = Convert.ToInt16(_truckCameraModel.StationId),
                    ExtendDataTruckDto = new ExtendDataTruckDto()
                    {
                        CameraStatus = _truckCameraModel.CameraStatusName.ToUpper(),
                        CameraType = _truckCameraModel.SetupPosition == 1 ? "CABIN" : "CAM_THUNG",
                        LicensePlate = _truckCameraModel.LicensePlate,
                        LatestOnline = _truckCameraModel.LatestOnline
                    }

                };
                var result = await MainWindow.Instance.GdmsService.ReportTruckIncident(data);
                if (result is { Success: true })
                {
                    this.Close();
                    MainWindow.ShowNotifier("Báo lỗi camera xe tải thành công.");
                }
                else
                {
                    ResultMessageTxt.Text = $"Báo lỗi camera xe tải không thành công.\n{result.Message}";
                    ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                }
            }
            catch (Exception)
            {
                ResultMessageTxt.Text = "Báo lỗi camera xe tải không thành công.Vui lòng thử lại.";
                ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
            }
        }


        private void IncidentTruckModal_OnClosing(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            HandleResetUi();
            this.Visibility = Visibility.Hidden;
        }
    }
}
