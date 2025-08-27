using GDevice.Common.UIModel;
using GDevice.Component;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GDevice.Page
{
    /// <summary>
    /// Interaction logic for VideoOrderPage.xaml
    /// </summary>
    public partial class VideoOrderPage
    {
        public static VideoOrderPage instance;
        private bool _isLoaded = false;

        public VideoOrderPage()
        {
            InitializeComponent();
            instance = this;
        }

        private void SearchOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            DoSearch();
        }

        private async void DoSearch()
        {
            var term = SearchOrderTxt.Text.Trim();
            SelectedItemLv.Children.Clear();
            SelectedStationTxt.Text = "";
            PackageOrderTxt.Text = "";
            PackageOrderTreeView.ItemsSource = new List<OrderStationModel>();
            if (string.IsNullOrEmpty(term)) return;
            ShowFetchingPackage(true);
            var result = await MainWindow.Instance.CameraService.GetVideosByPackageOrder(term);
            ShowFetchingPackage(false);
            if (result != null && result.Data != null && result.Data.OrderVideos.Count > 0)
            {
                ShowPackageTreeView(true);
                result.Data.OrderVideos.ForEach(item =>
                {
                    item.Orders.ToList().ForEach(order =>
                    {
                        var displayLabel = $"{order.CreatedUsername} ({order.Created.ToString("dd/MM/yyyy HH:mm:ss")}) {order.Description}";
                        order.DisplayLabel = displayLabel;
                        order.Parent = item;
                    });
                });
                PackageOrderTxt.Text = term;
                PackageOrderTreeView.ItemsSource = result.Data.OrderVideos;
                foreach (var item in PackageOrderTreeView.Items)
                {
                    var tvi = item as OrderStationModel;
                    if (tvi != null)
                        tvi.IsExpanded = true;
                }
            }
            else
            {
                ShowPackageTreeView(false);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            SearchOrderTxt.Focus();
            var path = AppDomain.CurrentDomain.BaseDirectory + @"data";
            if (!Directory.Exists(path))
            {
                var created = Directory.CreateDirectory(path);
                created.Attributes = FileAttributes.Directory | FileAttributes.Hidden;
            }
            else
            {
                DateTime dt = Directory.GetCreationTime(path);
                if (DateTime.Now.Subtract(dt).TotalDays > 3)
                {
                    System.IO.DirectoryInfo di = new DirectoryInfo(path);
                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }
                    Directory.Delete(path);
                    var created = Directory.CreateDirectory(path);
                    created.Attributes = FileAttributes.Directory | FileAttributes.Hidden;

                }
            }

        }

        #region UpdateUi

        private void ShowPackageTreeView(bool isShow)
        {
            PackageOrderTreeView.Visibility = isShow ? Visibility.Visible : Visibility.Collapsed;
            NoResultTxt.Visibility = !isShow ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowFetchingPackage(bool isShow)
        {
            LoadingTxt.Visibility = isShow ? Visibility.Visible : Visibility.Collapsed;
            NoResultTxt.Visibility = Visibility.Collapsed;
            PackageOrderTreeView.Visibility = Visibility.Collapsed;
        }

        private void BuildListViewUi(OrderStationModel station)
        {
            // Cập nhật tên kho
            SelectedStationTxt.Text = station.StationName;
            // Xóa item cũ
            SelectedItemLv.Children.Clear();

            int index = 0;
            station.Orders.ToList().ForEach(order =>
            {

                // List Video xem được
                var listVideoCanView = order.Videos.ToList().FindAll(x => x.Status == 2);
                var listVideoCannotView = order.Videos.ToList().FindAll(x => x.Status != 2 && x.Status >= 0);

                // Mô tả của package log
                var descriptionTxt = new TextBlock();
                descriptionTxt.Text = order.DisplayLabel;
                descriptionTxt.Margin = new Thickness(0, 0, 0, 10);
                descriptionTxt.FontWeight = FontWeights.DemiBold;
                descriptionTxt.FontSize = 16;
                descriptionTxt.TextWrapping = TextWrapping.Wrap;

                var wrapperStack = new StackPanel();
                wrapperStack.Children.Add(descriptionTxt);
                if(order.Videos.Count == 0 && string.IsNullOrEmpty(order.RouteInfo) == false)
                {
                    var routeInfoTxt = new TextBlock();
                    routeInfoTxt.Text = $"Đơn hàng {SearchOrderTxt.Text} - {order.RouteInfo} - chưa được cấu hình camera";
                    routeInfoTxt.Margin = new Thickness(0, 0, 0, 10);
                    routeInfoTxt.FontStyle = FontStyles.Italic;
                    routeInfoTxt.TextWrapping = TextWrapping.Wrap;
                    wrapperStack.Children.Add(routeInfoTxt);
                }
                if(listVideoCannotView.Count > 0)
                {
                    listVideoCannotView.ForEach(cV =>
                    {
                        var videoTxt = new TextBlock();
                        videoTxt.Text = $"Đơn hàng {SearchOrderTxt.Text} - {cV.DvrName} - {cV.ChannelName} - đang kéo video";
                        videoTxt.Margin = new Thickness(0, 0, 0, 10);
                        videoTxt.FontStyle = FontStyles.Italic;
                        videoTxt.TextWrapping = TextWrapping.Wrap;
                        wrapperStack.Children.Add(videoTxt);
                    });
                }
     
                if (listVideoCanView.Count > 0)
                {
                    var numberOfVideo = listVideoCanView.Count;
                    var previewGridVideo = new Grid();
                    var numberOfColumn = 4;

                    wrapperStack.Children.Add(previewGridVideo);
                    var actualWidth = SelectedItemLv.ActualWidth;
                    if (numberOfVideo <= 4)
                    {
                        numberOfColumn = 4;
                        var maxWidth = (actualWidth - numberOfColumn * 5  )/ numberOfColumn;
                        for (int i = 0; i < numberOfColumn; i++)
                        {
                            var gridColumnDefition = new ColumnDefinition();
                            previewGridVideo.ColumnDefinitions.Add(gridColumnDefition);
                            previewGridVideo.MaxHeight = 200;
                        }
                    }
                    else
                    {
                        numberOfColumn = 4;
                        var maxWidth = (actualWidth  - numberOfColumn  * 5) / numberOfColumn;
                        var numberOfRow = numberOfVideo % numberOfColumn == 0 ? numberOfVideo / numberOfColumn : (numberOfVideo / numberOfColumn) + 1;
                        for (int i = 0; i < numberOfColumn; i++)
                        {
                            var gridCol = new ColumnDefinition();
                            previewGridVideo.ColumnDefinitions.Add(gridCol);
                        }
                        for (int i = 0; i < numberOfRow; i++)
                        {
                            var gridRow = new RowDefinition() { MaxHeight = 200, Height = new GridLength(200), MinHeight = 200 };
                            previewGridVideo.RowDefinitions.Add(gridRow);
                        }
                        
                    }
                    var index = 0;
                    var row_index = 0;
                    var column_index = 0;
                    listVideoCanView.ToList().ForEach(box => {
                        var videoBox = new OrderVideoBox();
                        videoBox.Margin = new Thickness(0, 0, 5, 5);
                        videoBox.RefPage = this;
                        videoBox.SetMediaSource(box.Url, box.Thumbnail);
                        videoBox.SetDescription($"{box.DvrName} | {box.ChannelName}");

                        Grid.SetRow(videoBox, row_index);
                        Grid.SetColumn(videoBox, column_index);
                        videoBox.boxIndex = previewGridVideo.Children.Add(videoBox);
                        videoBox.Parent = previewGridVideo;

                        ++index;
                        ++column_index;
                        if (index % numberOfColumn == 0)
                        {
                            column_index = 0;
                            ++row_index;
                        }
                    });
                }
                SelectedItemLv.RowDefinitions.Add(new RowDefinition());
                Grid.SetRow(wrapperStack, index);
                SelectedItemLv.Children.Add(wrapperStack);
                ++index;
            });
        }

        #endregion UpdateUi

        public IntPtr hwnd = IntPtr.Zero;
        public int play_port = 0;
        public void GoToFullScreen(OrderVideoBox videoBox)
        {
            this.SelectedItemLv.Visibility = Visibility.Collapsed;
            this.FullScreenPanel.Visibility = Visibility.Visible;
            this.FullScreenPanel.Children.Clear();
            this.FullScreenPanel.Children.Add(videoBox);
        }
        public void ExitFullScreen(OrderVideoBox videoBox)
        {
            this.SelectedItemLv.Visibility = Visibility.Visible;
            this.FullScreenPanel.Visibility = Visibility.Collapsed;
            this.FullScreenPanel.Children.Clear();
            videoBox.Parent.Children.Insert(videoBox.boxIndex, videoBox);
        }

        private void ContentControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is ContentControl cc)
            {
                this.SelectedItemLv.Visibility = Visibility.Visible;
                this.FullScreenPanel.Visibility = Visibility.Collapsed;
                this.FullScreenPanel.Children.Clear();
                if (cc.DataContext is OrderStationModel station)
                {
                    // Click vào kho
                    BuildListViewUi(station);
                }
                else if (cc.DataContext is OrderPackageModel oPkg)
                {
                    // Click vào package log
                    var cloneParent = oPkg.Parent.GetClone();
                    cloneParent.Orders = new ObservableCollection<OrderPackageModel> { oPkg };
                    BuildListViewUi(cloneParent);
                }
            }
        }

        private void CollapseAllBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in PackageOrderTreeView.Items)
            {
                var tvi = item as OrderStationModel;
                if (tvi != null)
                    tvi.IsExpanded = false;

            }
        }

        private void ExpandAllBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in PackageOrderTreeView.Items)
            {
                var tvi = item as OrderStationModel;
                if (tvi != null)
                    tvi.IsExpanded = true;
            }
        }

        private void SearchOrderTxt_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            DoSearch();
        }

        private void SelectedItemLv_SizeChanged(object sender, SizeChangedEventArgs e)
        {

        }
    }
}