using GDevice.Common.BusinessModel;
using GDevice.Common.Utils;
using MahApps.Metro.IconPacks;
using NetSDKCS;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using GDevice.Page;
using CheckBox = System.Windows.Controls.CheckBox;
using Size = System.Windows.Size;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for AddTagHcModal.xaml
    /// </summary>
    public partial class AddTagHcModal
    {
        public Dictionary<string, string> ProblemContent { get; set; }
        public Dictionary<string, bool> ProblemCollapse { get; set; }
        public Dictionary<string, RowDefinition> ProblemRowDef { get; set; }
        public Dictionary<string, PackIconFontAwesome> ProblemIcon { get; set; }
        public Dictionary<string, double> ProblemRowDefHeight { get; set; }
        public List<CheckBox> ListCheckBox { get; set; }
        public List<string > CurrentSelectedOptions { get; set; } =  new List<string>();
        public List<string> CurrentSelectedCardType { get; set; } = new List<string>();
        public int StationId { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }

        public string DrawingMode { get; set; } = "FreeDrawing";

        public BitmapSource CaptureImageSource { get; set; }

        private System.Windows.Point iniP;
        private System.Windows.Point iniPText;

        private StrokeCollection _freeDrawingStrokeCollection { get; set; } = new StrokeCollection();

        private fDataCallBack fDataCallBack;
        private fTimeDownLoadPosCallBack m_DownloadPosCallBack;
        private int _freePort { get; set; }
        private string _videoFileName;
        private const int DOWNLOAD_END = -1;
        private const int DOWNLOAD_FAILED = -2;
        public static AddTagHcModal instance;
        private System.Timers.Timer todayGuard_timer = new System.Timers.Timer();
        public Line TodayGuard;
        public Canvas TrackCanvas;
        private bool isVideo;

        public AddTagHcModal()
        {
            InitializeComponent();
            instance = this;
            fDataCallBack = new fDataCallBack(DownLoadDataCallBack);
            m_DownloadPosCallBack = new fTimeDownLoadPosCallBack(DownLoadPosCallBack);
            this.PlaybackVideo.LoadedBehavior = MediaState.Manual;
            ProblemCollapse = new Dictionary<string, bool>()
            {
                { "5s", false },
                { "an_ninh", false },
                { "noi_quy_chung", false },
                { "tai_xe", false },
                { "doi_tac", false },
            };
            ProblemRowDef = new Dictionary<string, RowDefinition>()
            {
                { "5s", fiveSRowDef },
                { "an_ninh", anNinhRowDef },
                { "noi_quy_chung", noiQuyRowDef },
                { "tai_xe", taiXeRowDef },
                { "doi_tac", doiTacRowDef },
            };
            ProblemIcon = new Dictionary<string, PackIconFontAwesome>()
            {
                { "5s", fiveIcon },
                { "an_ninh", anNinhIcon },
                { "noi_quy_chung", noiQuyIcon },
                { "tai_xe", taiXeIcon },
                { "doi_tac", doiTacIcon },
            };
            ProblemRowDefHeight = new Dictionary<string, double>()
            {
                { "5s", 150 },
                { "an_ninh", 225 },
                { "noi_quy_chung", 250 },
                { "tai_xe", 250 },
                { "doi_tac", 165 },
            };
            ProblemContent = new Dictionary<string, string>() {
                { "5s_1", "Công cụ dụng cụ, thiết bị thừa, hàng hóa cần thanh lý không xử lý đúng quy định" },
                { "5s_2", "Layout khu vực hàng hóa, lối đi không rõ ràng, không phân loại/dán nhãn mica từng khu vực" },
                { "5s_3", "Hàng hóa/CCDC/Đồ cá nhân để vị trí sai quy định" },
                { "5s_4", "Sử dụng tài sản/CCDC không đúng mục đích" },
                { "5s_5", "Sàn nhà/Trần nhà/CCDC/Thiết bị bẩn, nhiều rác, vết giấy in nhiệt" },

                { "security_1", "Gian lận/Trộm cắp tài sản, hàng hóa trong kho" },
                { "security_2", "Sử dụng chất cấm trong công ty" },
                { "security_3", "Gây gổ, đánh nhau, tụ tập gây mất trật tự (Đánh bài) trong khuôn viên công ty" },
                { "security_4", "Mang vũ khí, các đồ vật dễ gây cháy nổ vào kho" },
                { "security_5", "Quay phim, chụp ảnh, phán tán hình ảnh khi chưa được cho phép" },
                { "security_6", "Dẫn người lạ vào kho khi chưa được cho phép" },
                { "security_7", "Tổ chức nấu nướng tại kho" },
                { "security_8", "Hút thuốc, sử dụng chất kích thích trong kho" },

                { "rule_1", "Tự ý bán tài sản công ty" },
                { "rule_2", "Quăng ném, tác động tiêu cực lên hàng hóa/CCDC (Làm vỡ, dẫm, đạp, để hàng hóa nơi ẩm ướt,..)" },
                { "rule_3", "Đi trên lego" },
                { "rule_4", "Đóng/mở cửa không đúng thời gian quy định/Ra khỏi kho không có sự đồng ý của Quản lý" },
                { "rule_5", "Không tuân thủ quy định kiểm tra an ninh, luồng an ninh" },
                { "rule_6", "Mang các vật dụng khác ngoài danh sách được mang vào kho" },
                { "rule_7", "Không tuân thủ thời gian làm việc theo quy định (Đi muộn, về sớm, ngủ trong giờ làm việc,..)" },
                { "rule_8", "Làm việc riêng, sử dụng điện thoại cho mục đích cá nhân trong giờ làm việc" },
                { "rule_9", "Đồng phục/tác phong/lời nói không chuẩn mực" },
                { "rule_10", "Để xe sai vị trí trong khung giờ vận hành" },

                { "driver_1", "Chở hàng/người ngoài, sử dụng xe vào mục đích riêng" },
                { "driver_2", "Quăng ném, tác động tiêu cực lên hàng hóa/CCDC (Làm vỡ, dẫm, đạp, để hàng hóa nơi ẩm ướt,..)" },
                { "driver_3", "Lái xe tự chốt, trữ seal, tự ý lấy hàng ra khỏi kho" },
                { "driver_4", "Mang các vật dụng khác ngoài danh sách cho phép vào cabin xe tải" },
                { "driver_5", "Tụ tập, sử dụng chất kích thích trong cabin xe tải" },
                { "driver_6", "Làm việc riêng (Call video, xem điện thoại,...) khi lái xe" },
                { "driver_7", "Thay đổi cấu trúc xe" },
                { "driver_8", "Không tham gia lên xuống tải cùng XLHH" },
                { "driver_9", "Cabin, thùng xe không đạt 5S" },
                { "driver_10", "Đồng phục không đúng quy định" },

                { "partner_1", "Cho người lạ vào kho khi chưa được cho phép" },
                { "partner_2", "Không tuân thủ quy định kiểm tra an ninh, luồng an ninh" },
                { "partner_3", "Không tuân thủ thời gian làm việc theo quy định (Đi muộn, về sớm, ngủ trong giờ làm việc, bỏ trống vị trí trực..)" },
                { "partner_4", "Đồng phục không đúng quy định" },
                { "partner_5", "Làm việc riêng, sử dụng điện thoại cho mục đích cá nhân trong giờ làm việc" },
                { "partner_6", "Sàn nhà/Trần nhà/CCDC/Thiết bị bẩn, nhiều rác, vết giấy in nhiệt" },
            };
            ListCheckBox = new List<CheckBox>();
            ListCheckBox.Add(CheckboxFive1);
            ListCheckBox.Add(CheckboxFive2);
            ListCheckBox.Add(CheckboxFive3);
            ListCheckBox.Add(CheckboxFive4);
            ListCheckBox.Add(CheckboxFive5);

            ListCheckBox.Add(CheckboxAnNinh6);
            ListCheckBox.Add(CheckboxAnNinh7);
            ListCheckBox.Add(CheckboxAnNinh8);
            ListCheckBox.Add(CheckboxAnNinh9);
            ListCheckBox.Add(CheckboxAnNinh10);
            ListCheckBox.Add(CheckboxAnNinh11);
            ListCheckBox.Add(CheckboxAnNinh12);
            ListCheckBox.Add(CheckboxAnNinh13);

            ListCheckBox.Add(CheckboxNoiQuy14);
            ListCheckBox.Add(CheckboxNoiQuy15);
            ListCheckBox.Add(CheckboxNoiQuy16);
            ListCheckBox.Add(CheckboxNoiQuy17);
            ListCheckBox.Add(CheckboxNoiQuy18);
            ListCheckBox.Add(CheckboxNoiQuy19);
            ListCheckBox.Add(CheckboxNoiQuy20);
            ListCheckBox.Add(CheckboxNoiQuy21);
            ListCheckBox.Add(CheckboxNoiQuy22);
            ListCheckBox.Add(CheckboxNoiQuy23);

            ListCheckBox.Add(CheckboxTaiXe24);
            ListCheckBox.Add(CheckboxTaiXe25);
            ListCheckBox.Add(CheckboxTaiXe26);
            ListCheckBox.Add(CheckboxTaiXe27);
            ListCheckBox.Add(CheckboxTaiXe28);
            ListCheckBox.Add(CheckboxTaiXe29);
            ListCheckBox.Add(CheckboxTaiXe30);
            ListCheckBox.Add(CheckboxTaiXe31);
            ListCheckBox.Add(CheckboxTaiXe32);
            ListCheckBox.Add(CheckboxTaiXe33);

            ListCheckBox.Add(CheckboxDoiTac34);
            ListCheckBox.Add(CheckboxDoiTac35);
            ListCheckBox.Add(CheckboxDoiTac36);
            ListCheckBox.Add(CheckboxDoiTac37);
            ListCheckBox.Add(CheckboxDoiTac38);
            ListCheckBox.Add(CheckboxDoiTac39);
        }

        private void DownLoadPosCallBack(IntPtr lPlayHandle, uint dwTotalSize, uint dwDownLoadSize, int index, NET_RECORDFILE_INFO recordfileinfo, IntPtr dwUser)
        {
            if (_freePort != 0)
            {
                int value = 0;
                if (DOWNLOAD_END == (int)dwDownLoadSize)
                {
                    value = DOWNLOAD_END;
                }
                else if (DOWNLOAD_FAILED == (int)dwDownLoadSize)
                {
                    value = DOWNLOAD_FAILED;
                }
                else
                {
                    if (dwDownLoadSize >= dwTotalSize)
                    {
                        value = 100;
                    }
                    else
                    {
                        value = (int)(dwDownLoadSize * 100 / dwTotalSize);
                    }
                }
                if (value == 100 || value == DOWNLOAD_END || value == DOWNLOAD_FAILED)
                {
                    if (value == 100 || value == DOWNLOAD_END)
                    {
                        this.Dispatcher.BeginInvoke((Action)(() =>
                        {
                            this.PlaybackVideo.Source = new Uri(_videoFileName);
                            this.InkToolbar.Visibility = Visibility.Collapsed;
                            this.PauseButton.Visibility = Visibility.Visible;
                            this.PlaybackVideo.Play();

                        }));
                    }
                    if (value == DOWNLOAD_FAILED)
                    {
                        this.Dispatcher.BeginInvoke((Action)(() =>
                        {
                            MessageBox.Show("Tải video thất bại.Vui lòng thử lại");
                        }));
                    }

                    NETPlayClient.PLAY_Stop(_freePort);
                    NETPlayClient.PLAY_CloseStream(_freePort);
                    _freePort = 0;
                }

            }
        }

        private int DownLoadDataCallBack(IntPtr lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr dwUser)
        {

            if (_freePort != 0)
            {
                var result = NETPlayClient.PLAY_InputData(_freePort, pBuffer, dwBufSize);

            }
            return 0;
        }

        public void SetData(BitmapSource image, int stationId, string channelId, string channelName)
        {
            this.CaptureImageInk.Visibility = Visibility.Visible;
            this.PlaybackContainer.Visibility = Visibility.Collapsed;
            CaptureImageInk.Background = new ImageBrush(image.Clone());
            //CaptureImage.Source = image;
            this.CaptureImageSource = image;
            this.StationId = stationId;
            this.ChannelId = channelId;
            this.ChannelName = channelName;
        }

        private bool QueryFile(DateTime startTime, DateTime endTime, ref NET_RECORDFILE_INFO[] infos, ref int fileCount, IntPtr m_LoginID, int channel)
        {
            //set stream type 设置码流类型
            EM_STREAM_TYPE streamType = (EM_STREAM_TYPE)1;
            IntPtr pStream = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)));
            Marshal.StructureToPtr((int)streamType, pStream, true);
            NETClient.SetDeviceMode(m_LoginID, EM_USEDEV_MODE.RECORD_STREAM_TYPE, pStream);
            //query record file 查询录像文件
            bool ret = NETClient.QueryRecordFile(m_LoginID, channel, EM_QUERY_RECORD_TYPE.ALL, startTime, endTime, null, ref infos, ref fileCount, 5000, false);
            if (false == ret)
            {
                return false;
            }
            return true;
        }

        public void SetVideoData(int stationId, IntPtr loginId, int channelNo, DateTime startTime, DateTime endTime, string channelId, string channelName)
        {
            isVideo = true;
            this.StationId = stationId;
            this.ChannelId = channelId;
            this.ChannelName = channelName;
            this.CaptureImageInk.Visibility = Visibility.Collapsed;
            this.PlaybackContainer.Visibility = Visibility.Visible;
            // Down load file
            if (loginId != IntPtr.Zero)
            {
                // Login thành công
                int fileCount = 0;
                NET_RECORDFILE_INFO[] recordFileArray = new NET_RECORDFILE_INFO[5000];

                var resultQueryFile = QueryFile(startTime, endTime, ref recordFileArray, ref fileCount, loginId, channelNo - 1);
                if (false == resultQueryFile)
                {
                    MessageBox.Show("Có lỗi khi tìm kiếm video. Vui lòng thử lại");
                    return;
                }
                if (0 == fileCount)
                {
                    System.Windows.MessageBox.Show("Không tìm thấy video. Vui lòng thử lại");
                    return;
                }
                _videoFileName = $"{Directory.GetCurrentDirectory()}\\videos\\5s.mp4";
                var isExistFile = File.Exists(_videoFileName);
                if (isExistFile)
                {
                    File.Delete(_videoFileName);
                }
                int freePort = 0;
                NETPlayClient.PLAY_GetFreePort(ref freePort);
                if (freePort != 0)
                {
                    _freePort = freePort;
                    NETPlayClient.PLAY_SetStreamOpenMode(freePort, 1);
                    NETPlayClient.PLAY_OpenStream(freePort, IntPtr.Zero, 0, 1024 * 1024 * 50);
                    //NETPlayClient.PLAY_RigisterDrawFun(freePort, fDrawCBFunEx, IntPtr.Zero);
                    NETPlayClient.PLAY_Play(freePort, IntPtr.Zero);
                    NETPlayClient.PLAY_StartDataRecordEx(freePort, _videoFileName, 5, null, IntPtr.Zero);
                    var m_DownloadID = NETClient.DownloadByTime(loginId, channelNo - 1, EM_QUERY_RECORD_TYPE.ALL, startTime, endTime, null, m_DownloadPosCallBack, IntPtr.Zero, fDataCallBack, IntPtr.Zero, IntPtr.Zero);
                    if (IntPtr.Zero == m_DownloadID)
                    {
                        System.Windows.MessageBox.Show("Có lỗi khi tải video : " + NETClient.GetLastError());
                    }
                }
            }

            
        }

        private void Grid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid { Tag: string typeProblem })
            {
                ProblemCollapse[typeProblem] = !ProblemCollapse[typeProblem];
                ProblemRowDef[typeProblem].Height = new GridLength(ProblemCollapse[typeProblem] ? 30 : ProblemRowDefHeight[typeProblem]);
                ProblemIcon[typeProblem].Kind = ProblemCollapse[typeProblem] ? PackIconFontAwesomeKind.CaretRightSolid : PackIconFontAwesomeKind.CaretDownSolid;
                var isCollapseAll = true;
                foreach (var ProblemCollapseItem in ProblemCollapse)
                {
                    if (ProblemCollapseItem.Value == false)
                    {
                        isCollapseAll = false;
                    }
                }
                if (isCollapseAll)
                {
                    this.Height = 720;
                }
                else
                {
                    this.Height = 900;
                }
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox { Tag : string content } cb) return;
            CurrentSelectedOptions.Add(ProblemContent[content]);
            CurrentSelectedCardType.Add(content);
            this.ConfirmButton.IsEnabled = true;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TurnDrawingModeBtn.Background = Helpers.HexToSolidColor("#069255");
            TurnDrawingModeBtn.Foreground = Helpers.HexToSolidColor("#ffffff");
            CaptureImageInk.EditingMode = InkCanvasEditingMode.Ink;
            CaptureImageInk.UseCustomCursor = true;
            CaptureImageInk.Cursor = Cursors.Arrow;
        }

        private void Checkbox_OnUnchecked(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox { Tag: string content } cb) return;
            var isHasChecked = false;
            CurrentSelectedOptions.Remove(ProblemContent[content]);
            CurrentSelectedCardType.Remove(content);
            
            ListCheckBox.ForEach(x =>
            {
                if (x.IsChecked == true)
                {
                    isHasChecked = true;
                }
            });
            if (isHasChecked == false)
            {
                CurrentSelectedOptions = new List<string>();
                CurrentSelectedCardType = new List<string>();
                this.ConfirmButton.IsEnabled = false;
            }
        }
        private ImageCodecInfo getEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec
            for (int i = 0; i < codecs.Length; i++)
                if (codecs[i].MimeType == mimeType)
                    return codecs[i];
            return null;
        }

        public void ExportToJpeg(String path, InkCanvas surface)
        {
            double
                    x1 = surface.Margin.Left,
                    x2 = surface.Margin.Top,
                    x3 = surface.Margin.Right,
                    x4 = surface.Margin.Bottom;

            if (path == null) return;

            surface.Margin = new Thickness(0, 0, 0, 0);

            Size size = new Size(surface.ActualWidth, surface.ActualHeight);
            surface.Measure(size);
            surface.Arrange(new Rect(size));

            RenderTargetBitmap renderBitmap =
             new RenderTargetBitmap(
               (int)size.Width,
               (int)size.Height,
               96,
               96,
               PixelFormats.Default);
            renderBitmap.Render(surface);
            using (FileStream fs = File.Open(path, FileMode.Create))
            {
                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(renderBitmap));
                encoder.Save(fs);
            }
            surface.Margin = new Thickness(x1, x2, x3, x4);
        }

        private byte[] ConvertInkCanvasToByteArray()
        {
            var rect = new Rect(CaptureImageInk.RenderSize);
            var visual = new DrawingVisual();

            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(new VisualBrush(CaptureImageInk), null, rect);
            }

            var rtb = new RenderTargetBitmap(
                (int)rect.Width, (int)rect.Height, 96d, 96d, PixelFormats.Default);
            rtb.Render(visual);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            using (var stream = new MemoryStream())
            {
                encoder.Save(stream);
                return stream.ToArray();
            }
        }

        private async void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (CurrentSelectedCardType.Count == 0) return;
            try
            {
                byte[] data = null;
                if (isVideo)
                {
                    var isExistFile = File.Exists(_videoFileName);
                    if (isExistFile)
                    {
                        data = System.IO.File.ReadAllBytes(_videoFileName);
                    }
                    else
                    {
                        MainWindow.NotificationModal.Close();
                        MainWindow.NotificationModal = new NotificationModal();
                        MainWindow.NotificationModal.SetMessage("Không có video để gán thẻ.Vui lòng thử lại");
                        MainWindow.NotificationModal.Show();
                        return;
                    }
                }
                else
                {
                    data = ConvertInkCanvasToByteArray();
                }

                await MainWindow.Instance.CheckExpiredToken();
                var client = new RestClient("https://inter.ghtk.vn/api/inspection/v2/rule-5s/report-5s-office")
                    {
                        Timeout = -1
                    };
                var request = new RestRequest(Method.POST);
                request.AddHeader("X-GHTK-TOKEN", $"Bearer {MainWindow.OAuth.access_token}");
                request.AddParameter("station_id", this.StationId);
                request.AddParameter("camera_id", this.ChannelId);
                request.AddParameter("camera_name", this.ChannelName);
                int i = 0;
                foreach (var reason in this.CurrentSelectedOptions)
                {
                    request.AddParameter($"errors[{i}][reason]", reason);
                    request.AddParameter($"errors[{i}][card_type]", this.CurrentSelectedCardType[i]);
                    ++i;
                }
               
                
                if (isVideo)
                {
                    request.AddFile("image", data, "report.mp4", "image/jpeg");
                }
                else
                {
                    request.AddFile("image", data, "report.mp4");
                }
                IRestResponse response = await client.ExecuteAsync(request);
                var result = JsonConvert.DeserializeObject<BaseResponse<object>>(response.Content);
                MainWindow.NotificationModal.Close();
                MainWindow.NotificationModal = new NotificationModal(false);
                if (result != null)
                {
                    MainWindow.NotificationModal.SetMessage(result.Message);
                    MainWindow.NotificationModal.Show();
                    if (result.Success)
                    {
                        SendAddTagCamera();
                        HcPage.instance.ChangeAddTagButton(this.ChannelId);


                        this.PlaybackVideo.Stop();
                        timerVideoTime.Stop();
                        this.Close();
                        var isExistFile = File.Exists(_videoFileName);
                        if (isExistFile)
                        {
                            File.Delete(_videoFileName);
                        }
                    }
                    else
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                MainWindow.NotificationModal.Close();
                MainWindow.NotificationModal = new NotificationModal();
                MainWindow.NotificationModal.SetMessage("Có lỗi xảy ra khi gán thẻ.Vui lòng thử lại");
                MainWindow.NotificationModal.Show();
            }

            
        }

        private async void SendAddTagCamera()
        {
            var result = await MainWindow.Instance.CameraService.AdminCheck(this.ChannelId, "1", "");
            if (result is { Success: true })
            {
                HcPage.instance.ChangeAddTagButton(this.ChannelId);
            }
        }

        /// <summary>
        /// Vẽ tự do
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TurnFreeDrawingModeBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DrawingMode = "FreeDrawing";
            TurnDrawingModeBtn.Background = Helpers.HexToSolidColor("#069255");
            TurnDrawingModeBtn.Foreground = Helpers.HexToSolidColor("#ffffff");

            TurnAddShapeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnAddShapeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            TurnTextModeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnTextModeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            CaptureImageInk.EditingMode = InkCanvasEditingMode.Ink;
            
        }


        /// <summary>
        /// Vẽ chữ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TurnAddTextBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DrawingMode = "TextDrawing";
            TurnTextModeBtn.Background = Helpers.HexToSolidColor("#069255");
            TurnTextModeBtn.Foreground = Helpers.HexToSolidColor("#ffffff");

            TurnAddShapeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnAddShapeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            TurnDrawingModeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnDrawingModeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            CaptureImageInk.EditingMode = InkCanvasEditingMode.None;
        }

        /// <summary>
        /// Vẽ hình
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TurnAddShapeBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DrawingMode = "ShapeDrawing";
            TurnAddShapeBtn.Background = Helpers.HexToSolidColor("#069255");
            TurnAddShapeBtn.Foreground = Helpers.HexToSolidColor("#ffffff");

            TurnDrawingModeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnDrawingModeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            TurnTextModeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnTextModeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            CaptureImageInk.EditingMode = InkCanvasEditingMode.None;
            // Lưu lại những gì đã vẽ trước đó
            _freeDrawingStrokeCollection = CaptureImageInk.Strokes.Clone();
        }

        /// <summary>
        /// Xoá tất cả hình đã vẽ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RemoveAllDrawBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DrawingMode = "FreeDrawing";
            TurnDrawingModeBtn.Background = Helpers.HexToSolidColor("#069255");
            TurnDrawingModeBtn.Foreground = Helpers.HexToSolidColor("#ffffff");

            TurnTextModeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnTextModeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            TurnAddShapeBtn.Background = Helpers.HexToSolidColor("#EAEAEA");
            TurnAddShapeBtn.Foreground = Helpers.HexToSolidColor("#069255");
            CaptureImageInk.EditingMode = InkCanvasEditingMode.Ink;
            CaptureImageInk.Strokes.Clear();
            CaptureImageInk.Children.Clear();
        }

        private void CaptureImageInk_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if(this.DrawingMode == "ShapeDrawing")
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    iniP = e.GetPosition(CaptureImageInk);
                }
            }

            else if(DrawingMode == "TextDrawing")
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    iniPText = e.GetPosition(CaptureImageInk);
                    var tb = new TextBox()
                    {
                        Text = "Enter your text",
                        FontSize = 16,
                        FontWeight = FontWeights.DemiBold,
                        Foreground = Brushes.White,
                        Background = Brushes.Transparent,
                        MinLines = 1,
                        AcceptsReturn = true,
                        MaxLines = 4
                        
                    };
                    MahApps.Metro.Controls.TextBoxHelper.SetSelectAllOnFocus(tb, true);
                    
                    // Định vị vị trí trên InkCanvas (ví dụ, 100, 100)
                    InkCanvas.SetLeft(tb, iniPText.X);
                    InkCanvas.SetTop(tb, iniPText.Y);
                    
                    // Thêm TextBlock vào InkCanvas
                    CaptureImageInk.Children.Add(tb);

                }
            }
            
        }



        private void CaptureImageInk_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            if (this.DrawingMode == "ShapeDrawing")
            {
                System.Windows.Point endP = e.GetPosition(CaptureImageInk);
                List<System.Windows.Point> pointList = new List<System.Windows.Point>
                {
                    new System.Windows.Point(iniP.X, iniP.Y),
                    new System.Windows.Point(iniP.X, endP.Y),
                    new System.Windows.Point(endP.X, endP.Y),
                    new System.Windows.Point(endP.X, iniP.Y),
                    new System.Windows.Point(iniP.X, iniP.Y),
                };
                StylusPointCollection point = new StylusPointCollection(pointList);
                Stroke stroke = new Stroke(point)
                {
                    DrawingAttributes = CaptureImageInk.DefaultDrawingAttributes.Clone(),
                };
                CaptureImageInk.Strokes.Clear();
                CaptureImageInk.Strokes.Add(stroke);
                foreach (var item in _freeDrawingStrokeCollection)
                {
                    CaptureImageInk.Strokes.Add(item);
                }
            }
            else
            {

            }
        }

        private void playBackProgressBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //var selectedDate = SelectedDateTime;
            //var isToday = IsToday(selectedDate);
            //if (isToday)
            //{
            //    var now = DateTime.Now;
            //    var timeOffset = ((((now.Hour * 60) + now.Minute) * 60) + now.Second);
            //    if (e.NewValue >= timeOffset)
            //    {
            //        playBackProgressBar.Value = timeOffset - 1;
            //    }
            //}

            //if (currentSelectedPlaybackBox != null && !string.IsNullOrEmpty(currentSelectedPlaybackBox.info.ProcessId) && currentSelectedPlaybackBox.m_IsPause)
            //{
            //    currentSelectedPlaybackBox.HandleStop();
            //}
        }

        private void playBackProgressBar_DragStarted(object sender, DragStartedEventArgs e)
        {
            this.PlaybackVideo.Pause();
            timerVideoTime.Stop();
        }

        private void playBackProgressBar_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            PauseButton.Visibility = Visibility.Visible;
            PlayButton.Visibility = Visibility.Collapsed;
            var seekTime = playBackProgressBar.Value;
            TimeSpan seekTimeSpan = TimeSpan.FromSeconds(seekTime);
            this.PlaybackVideo.Position = seekTimeSpan;
            timerVideoTime.Start();
            this.PlaybackVideo.Play();
        }

        private DispatcherTimer timerVideoTime = new DispatcherTimer();
        private TimeSpan TotalTime;
        private void PlaybackVideo_MediaOpened(object sender, RoutedEventArgs e)
        {
            TotalTime = this.PlaybackVideo.NaturalDuration.TimeSpan;

            // Create a timer that will update the counters and the time slider
            timerVideoTime = new DispatcherTimer();
            timerVideoTime.Interval = TimeSpan.FromMilliseconds(100);
            timerVideoTime.Tick += new EventHandler(timer_Tick);
            timerVideoTime.Start();
        }
        void timer_Tick(object sender, EventArgs e)
        {
            // Check if the movie finished calculate it's total time
            if (this.PlaybackVideo.NaturalDuration.TimeSpan.TotalSeconds > 0)
            {
                if (TotalTime.TotalSeconds > 0)
                {
                    this.playBackProgressBar.Value = this.PlaybackVideo.Position.TotalSeconds;
                    var tickValue = (int)this.playBackProgressBar.Value;
                    var tickValueStr = tickValue < 10 ? ("0" + tickValue) : tickValue.ToString();
                    this.PlaybackVideoInfo.Text = $"0:{tickValueStr}";
                }
            }
        }

        private void PlayButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.PlayButton.Visibility = Visibility.Collapsed;
            this.PauseButton.Visibility = Visibility.Visible;
            this.PlaybackVideo.Play();
            timerVideoTime.Start();
        }

        private void PauseButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.PlayButton.Visibility = Visibility.Visible;
            this.PauseButton.Visibility = Visibility.Collapsed;
            this.PlaybackVideo.Pause();
            timerVideoTime.Stop();
        }

        private void PlaybackVideo_MediaEnded(object sender, RoutedEventArgs e)
        {
            this.PlayButton.Visibility = Visibility.Visible;
            this.PauseButton.Visibility = Visibility.Collapsed;
            this.PlaybackVideoInfo.Text = $"0:00";
            this.playBackProgressBar.Value = this.PlaybackVideo.NaturalDuration.TimeSpan.TotalSeconds;
            this.PlaybackVideo.Stop();
            timerVideoTime.Stop();
        }

        private void MetroWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            timerVideoTime?.Stop();
            this.PlaybackVideo.Stop();
        }
    }

}
