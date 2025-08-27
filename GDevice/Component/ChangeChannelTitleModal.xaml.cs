using GDevice.Common.BusinessModel;
using GDevice.Common.Utils;
using System;
using System.Net.Http;
using System.Windows;
using GDevice.Common.Dto;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for ChangeChannelTitleModal.xaml
    /// </summary>
    public partial class ChangeChannelTitleModal : Window
    {
        public ChannelDto currentChannel;
        private static readonly HttpClient client = new();
        public ChangeChannelTitleModal()
        {
            InitializeComponent();
            client.DefaultRequestHeaders.Add("x-access-token", "Xtv6jsOKhHsisEAFGAdh0ZHFqybUcK1N");
        }

        public void HandleUpdateUi(ChannelDto channelModel)
        {
            var station = MainWindow.ListStationDict[channelModel.Dvr.StationId.ToString()];
            ProvinceTxt.Text = station.Province.ProvinceName;
            StationTxt.Text = channelModel.Dvr.StationName;
            DvrTxt.Text = channelModel.Dvr.DvrName;
            ChannelNameTxt.Text = channelModel.ChannelName;
            currentChannel = channelModel;
        }
        public void HandleResetUi()
        {
            ProvinceTxt.Text = "";
            StationTxt.Text = "";
            DvrTxt.Text = "";
            ChannelNameTxt.Text = "";
            ResultMessageTxt.Text = "";
            currentChannel = null;
        }

        private async void HandleChangeChannelTitle(ChangeChannelTitleRequest channelTitleRequest)
        {
            try
            {
                var result = await MainWindow.Instance.DvrService.ChangeChannelName(channelTitleRequest.Sn,
                    channelTitleRequest.ChannelNo, channelTitleRequest.Title);
                if (result is { Success: true })
                {
                    currentChannel.ChannelName = channelTitleRequest.Title;
                    ResultMessageTxt.Text = "Đổi tên kênh thành công.";
                    ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#069255");
                    this.Close();
                }
                else
                {
                    ResultMessageTxt.Text = $"Đổi tên kênh không thành công.Vui lòng thử lại.\n{result.Message}";
                    ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
                }
            }
            catch (Exception)
            {
                ResultMessageTxt.Text = "Đổi tên kênh không thành công.Vui lòng thử lại.";
                ResultMessageTxt.Foreground = Helpers.HexToSolidColor("#c00");
            }

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Hidden;
            HandleResetUi();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            var request = new ChangeChannelTitleRequest()
            {
                Ip = currentChannel.Dvr.PublicIp,
                ChannelNo = currentChannel.ChannelNo,
                Sn = currentChannel.Dvr.Sn,
                Password = currentChannel.Dvr.Password,
                Username = currentChannel.Dvr.Username,
                Port = currentChannel.Dvr.PublicPortHttp.GetValueOrDefault(),
                Title = ChannelNameTxt.Text
            };
            HandleChangeChannelTitle(request);
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            HandleResetUi();
            this.Visibility = Visibility.Hidden;
        }
    }
}
