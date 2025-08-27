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
using GDevice.Common.Utils;
using ToastNotifications.Messages;

namespace GDevice.Component.Modal
{
    /// <summary>
    /// Interaction logic for IncidentStationModal.xaml
    /// </summary>
    public partial class IncidentStationModal
    {
        private ChannelDto _channelDto;
        public IncidentStationModal()
        {
            InitializeComponent();
        }

        public void SetDataSource(ChannelDto channelModel)
        {
            var station = MainWindow.ListStationDict[channelModel.Dvr.StationId.ToString()];
            StationTxt.Text = channelModel.Dvr.StationName;
            DvrTxt.Text = channelModel.Dvr.DvrName;
            ChannelTxt.Text = channelModel.ChannelName;
            _channelDto = channelModel;
        }

        private async void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(DescriptionTxt.Text))
            {
                ResultMessageTxt.Text = $"Nhập mô tả lỗi";
                ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                return;
            }
            if (_channelDto.Dvr.StationId != null)
            {
                try
                {
                    var data = new IncidentStationDto()
                    {
                        Description = DescriptionTxt.Text,
                        DeviceId = _channelDto.Dvr.Sn,
                        DeviceType = "CAMERA_STATION",
                        StationId = _channelDto.Dvr.StationId.Value,
                        ExtendDataStationDto = new ExtendDataStationDto()
                        {
                            DvrId = _channelDto.DvrId,
                            DvrName = _channelDto.Dvr.DvrName,
                            ChannelName = _channelDto.ChannelName
                        }

                    };
                    var result = await MainWindow.Instance.GdmsService.ReportStationIncident(data);
                    if (result is { Success: true })
                    {
                        this.Close();
                        MainWindow.ShowNotifier("Báo lỗi camera kho thành công.");
                    }
                    else
                    {
                        ResultMessageTxt.Text = $"Báo lỗi camera kho không thành công.\n{result.Message}";
                        ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                    }
                }
                catch (Exception)
                {
                    ResultMessageTxt.Text = "Báo lỗi camera kho không thành công.Vui lòng thử lại.";
                    ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                }

            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            HandleResetUi();
        }

        public void HandleResetUi()
        {
            StationTxt.Text = "";
            DvrTxt.Text = "";
            ChannelTxt.Text = "";
            DescriptionTxt.Text = "";
            ResultMessageTxt.Text = "";
        }

        private void IncidentStationModal_OnClosing(object sender, CancelEventArgs e)
        {
            e.Cancel = true;
            HandleResetUi();
            this.Visibility = Visibility.Hidden;
        }
    }
}
