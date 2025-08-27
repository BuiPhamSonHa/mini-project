using GDevice.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Configuration;
using System.IO;
using GDevice.Common.UIModel;
using Constants = GDevice.Common.Utils.Constants;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for NewTabPage.xaml
    /// </summary>
    public partial class NewTabPage
    {
        public static NewTabPage Instance;
        public NewTabPage()
        {
            InitializeComponent();
            string appVersion = ConfigurationManager.AppSettings["AppVersion"];
            this.AppVersionTxt.Text = $"GHTK CAMERA v{appVersion}";
            Instance = this;
        }

        private void ViewLiveStreamButton_Click(object sender, RoutedEventArgs e)
        {
            DoViewLiveStreamPage();
        }

        public void DoViewLiveStreamPage()
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.LIVESTREAM_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.LIVESTREAM_TAB_PAGE,
                    new TabContent(Constants.LIVESTREAM_TAB_PAGE, new LiveStreamPage()));
                MainWindow.MainTabs.Add(Constants.LIVESTREAM_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }


        private void ViewPlaybackButton_Click(object sender, RoutedEventArgs e)
        {
            DoViewPlaybackPage();
        }

        public void DoViewPlaybackPage()
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.PLAYBACK_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.PLAYBACK_TAB_PAGE,
                    new TabContent(Constants.PLAYBACK_TAB_PAGE, new PlaybackPage()));
                MainWindow.MainTabs.Add(Constants.PLAYBACK_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }


        private void ViewVideoOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.ORDER_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.ORDER_TAB_PAGE,
                    new TabContent(Constants.ORDER_TAB_PAGE, new VideoOrderPage()));
                MainWindow.MainTabs.Add(Constants.ORDER_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }


        private void ViewBagOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.ORDER_BAG_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.ORDER_BAG_TAB_PAGE,
                    new TabContent(Constants.ORDER_BAG_TAB_PAGE, new BagOrderPage()));
                MainWindow.MainTabs.Add(Constants.ORDER_BAG_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }

        private void ViewGreenBoxButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.GREEN_BOX_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.GREEN_BOX_TAB_PAGE,
                    new TabContent(Constants.GREEN_BOX_TAB_PAGE, new GreenBoxPage()));
                MainWindow.MainTabs.Add(Constants.GREEN_BOX_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }

        private void ViewTruckLiveButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.TRUCK_LIVESTREAM_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.TRUCK_LIVESTREAM_TAB_PAGE,
                    new TabContent(Constants.TRUCK_LIVESTREAM_TAB_PAGE, new TruckLiveStreamPage()));
                MainWindow.MainTabs.Add(Constants.TRUCK_LIVESTREAM_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }


        private void FeatureButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if(sender is Button { Tag: string typeFeature })
            {
                switch (typeFeature)
                {
                    case "truck_monitoring":
                        TruckDescription.Text = "Giám sát lộ trình xe tải";
                        break;
                    case "truck_live":
                        TruckDescription.Text = "Xem trực tiếp video từ các xe tải trên toàn quốc";
                        break;
                    case "new_truck_live":
                        TruckDescription.Text = "Xem trực tiếp video từ các xe tải trên toàn quốc (bản thử nghiệm)";
                        break;
                    case "truck_playback":
                        TruckDescription.Text = "Xem lại và download video từ các xe tải trên toàn quốc";
                        break;
                    case "video_order":
                        Description.Text = "Tìm kiếm, xem video đơn hàng";
                        break;
                    case "bag_order":
                        Description.Text = "Tìm kiếm, xem video bao hàng";
                        break;
                    case "green_box":
                        Description.Text = "Tìm kiếm, xem video hộp xanh";
                        break;
                    case "account":
                        Description.Text = "Thông tin tài khoản người dùng";
                        break;
                    case "station_livestream":
                        Description.Text = "Xem trực tiếp video từ các kho, bưu cục trên toàn quốc";
                        break;
                    case "station_playback":
                        Description.Text = "Xem lại, cắt và lưu video của các camera từ các kho, bưu cục trên toàn quốc";
                        break;
                    case "5s":
                        Description.Text = "Giám sát 5S và nội quy";
                        break;
                    case "hc":
                        Description.Text = "Giám sát 5S và kỷ luật";
                        break;
                    default:
                        break;
                }
            }
        }

        private void FeatureButton_MouseLeave(object sender, MouseEventArgs e)
        {
            TruckDescription.Text = "";
            Description.Text = "";
        }

        private void ViewTruckPlaybackButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.TRUCK_PLAYBACK_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.TRUCK_PLAYBACK_TAB_PAGE,
                    new TabContent(Constants.TRUCK_PLAYBACK_TAB_PAGE, new TruckPlaybackPage()));
                MainWindow.MainTabs.Add(Constants.TRUCK_PLAYBACK_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }

        private void View5sButton_Click(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.FIVES_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.FIVES_TAB_PAGE,
                    new TabContent(Constants.FIVES_TAB_PAGE, new FiveSPage()));
                MainWindow.MainTabs.Add(Constants.FIVES_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            // Kiểm tra xem có file layout không để hiện thông báo
            if(File.Exists(MainWindow.LayoutFile))
            {
                RestoreLayoutContainer.Visibility = Visibility.Visible;
            }
            MainWindow.Instance.LoadBookMark();
        }

        public void DisplayPermissionFeatures()
        {
            this.View5SButton.Visibility = MainWindow.Instance.IsInThanhTraGroup == false ? Visibility.Collapsed : Visibility.Visible;
            this.ViewHcButton.Visibility = MainWindow.Instance.IsUserAdmin == false ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ViewHcButton_OnClick(object sender, RoutedEventArgs e)
        {
            var isExist = MainWindow.MainTabs.TryGetValue(Constants.HC_TAB_PAGE, out var content);
            if (isExist == false)
            {
                content = new TabContent(Constants.HC_TAB_PAGE,
                    new TabContent(Constants.HC_TAB_PAGE, new HcPage()));
                MainWindow.MainTabs.Add(Constants.HC_TAB_PAGE, content);
            }
            MainWindowViewModel.instance.HandleClickAddNewTab(content);
        }

        /// <summary>
        /// User click vào nút restore layout
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RestoreBtn_OnClick(object sender, RoutedEventArgs e)
        {
            RestoreLayoutContainer.Visibility = Visibility.Collapsed;
            MainWindow.Instance.LoadLayout();
        }

        private void Ignore_OnClick(object sender, RoutedEventArgs e)
        {
            RestoreLayoutContainer.Visibility = Visibility.Collapsed;
        }

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            System.Windows.Clipboard.SetText(App.DeviceId);
        }
    }
}
