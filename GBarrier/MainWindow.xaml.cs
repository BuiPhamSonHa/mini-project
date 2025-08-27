using GBarrier.Components;
using GBarrier.Connection;
using GBarrier.GlobalShare;
using GBarrier.Model;
using GBarrier.Utils;
using GDevice.Common.BusinessModel;
using log4net;
using NetSDKCS;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using static GBarrier.Model.RecognitionData;
using System.Linq;
using System.Windows.Threading;
using System.Windows.Input;
using static GBarrier.Utils.Constants;
using System.Threading;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;
using System.Text;
using System.Globalization;
using System.Data;
using MahApps.Metro.Controls;
using System.Runtime.InteropServices;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Net;
using System.IO.Compression;
using System.ComponentModel;
using License = GBarrier.Model.License;

namespace GBarrier
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow Instance;
        private int currentNumberOfLiveBox = 0;
        private List<LiveBox> AllLiveBox = new List<LiveBox>();
        private LiveBox currentLiveBox;
        private List<CameraInfo> cameraInfos = new List<CameraInfo>();
        private List<byte[]> licensePlateImages = new List<byte[]>();
        private List<byte[]> overViewImages = new List<byte[]>();
        private string licensePlate = "";
        private List<LogInfo> logs = new List<LogInfo>();
        private Grid LivePanel = new Grid();
        private Server server;
        private ComPort comPort;
        private SerialPort serialPort;
        private MqttClient client;
        private List<Image> ListOverviewImage = new List<Image>();
        public static Dictionary<string, DeviceInfo> SessionHolder = new();

        private static fDisConnectCallBack m_DisConnectCallBack;
        private static fHaveReConnectCallBack m_ReConnectCallBack;
        private static fSnapRevCallBack m_SnapRevCallBack;

        private static ILog Log = LogManager.GetLogger(typeof(MainWindow));
        public static List<string> plates = new List<string>();
        private IntPtr _LoginID = IntPtr.Zero;
        private IntPtr _PlayID = IntPtr.Zero;
        private NET_DEVICEINFO_Ex _DeviceInfo = new NET_DEVICEINFO_Ex();
        private uint _chanelID ;
        private fSnapRevCallBack _SnapRevCallBack;
        private byte[] overviewImageByManual;
        private byte[] licenseImageByManual;
        public bool status;
        public String pcMac = "";
        public String ip = "";
        public string AppTempPath = "";
        public string AppCurrentTempPath = "";
        public string StationName = "";
        public string GateName = "";

        public static List<String> listCamOnl = new List<String>();


        public static Process CheckUpdateProcess;
/*        public static HandleUpdate handleUpdate;
*/




        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            AppTempPath = $"{Path.GetTempPath()}GBarrier";
            if (Directory.Exists(AppTempPath) == false)
                Directory.CreateDirectory(AppTempPath);
            AppCurrentTempPath = $"{AppTempPath}\\Current";
            if (Directory.Exists(AppCurrentTempPath) == false)
                Directory.CreateDirectory(AppCurrentTempPath);
        }


        /// <summary>
        /// this method will read the excel file and copy its data into a datatable
        /// </summary>
        /// <param name="fileName">name of the file</param>
        /// <returns>DataTable</returns>

        private void ClearOverviewImages()
        {
            OverviewImagePanel.Children.Clear();
            OverviewImagePanel.RowDefinitions.Clear();
            OverviewImagePanel.ColumnDefinitions.Clear();
            OverviewImagePanel.Children.Clear();
            overViewImages.Clear();
        }

        private void ClearLicensePlateImages()
        {
            LicensePlateImage.Children.Clear();
            LicensePlateImage.RowDefinitions.Clear();
            LicensePlateImage.ColumnDefinitions.Clear();
            LicensePlateImage.Children.Clear();
            licensePlateImages.Clear();
        }

        private void ClearOverviewImage()
        {
            Dispatcher.Invoke(() =>
            {
                OverviewImage.Source = null;
            });
        }

        public static DeviceInfo LoginDevice(string ip, ushort port, string username, string password)
        {
            var key = $"{ip}_{port}";
            DeviceInfo deviceInfo;
            var m_LoginID = IntPtr.Zero;
            var isExist = SessionHolder.ContainsKey(key);
            if (isExist)
            {
                deviceInfo = SessionHolder[key];
                return deviceInfo;
            }
            var m_DeviceInfo = new NET_DEVICEINFO_Ex();
            m_LoginID = NETClient.LoginWithHighLevelSecurity(ip, port, username, password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref m_DeviceInfo);
            if (IntPtr.Zero == m_LoginID)
            {
                return new DeviceInfo();
            }
            else
            {
                RestHelper.SendCameraStatus(ip);
                listCamOnl.Add(ip);
            }
            deviceInfo = new DeviceInfo { info = m_DeviceInfo, loginId = m_LoginID };
            isExist = SessionHolder.ContainsKey(key);
            if (isExist)
            {
                SessionHolder[key] = deviceInfo;
            }
            else
            {
                if (deviceInfo != null && key != null)
                {
                    SessionHolder.Add(key, deviceInfo);
                }
                else
                {
                    System.Windows.MessageBox.Show("Đăng nhập camera không thành công.");
                }

            }
            return deviceInfo;
        }

        private void InitializeNetClient()
        {
            m_DisConnectCallBack = DisConnectCallBack;
            m_ReConnectCallBack = ReConnectCallBack;
            m_SnapRevCallBack = new fSnapRevCallBack(SnapRevCallBack);
            try
            {
                NETClient.Init(m_DisConnectCallBack, IntPtr.Zero, null);
                NETClient.SetAutoReconnect(m_ReConnectCallBack, IntPtr.Zero);
                NETClient.SetSnapRevCallBack(m_SnapRevCallBack, IntPtr.Zero);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                System.Windows.MessageBox.Show(ex.Message);
                Process.GetCurrentProcess().Kill();
            }
        }

        #region CallBack 回调
        private void DisConnectCallBack(IntPtr lLoginID, IntPtr pchDVRIP, int nDVRPort, IntPtr dwUser)
        {
            UpdateDisConnectUI();
        }

        private void UpdateDisConnectUI()
        {
        }

        private void ReConnectCallBack(IntPtr lLoginID, IntPtr pchDVRIP, int nDVRPort, IntPtr dwUser)
        {
            UpdateReConnectUI();
        }
        private void UpdateReConnectUI()
        {
        }

        private void SnapRevCallBack(IntPtr lLoginID, IntPtr pBuf, uint RevLen, uint EncodeType, uint CmdSerial, IntPtr dwUser)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "image";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            if (EncodeType == 10) //.jpg
            {
                DateTime now = DateTime.Now;
                string fileName = string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + ".jpg";
                string filePath = path + "\\" + fileName;
                byte[] data = new byte[RevLen];
                Marshal.Copy(pBuf, data, 0, (int)RevLen);
                overviewImageByManual = new byte[RevLen];
                overviewImageByManual = data;
                ExcuteOpenBarrier(OpenType.MANUAL, false);
                try
                {
                    //when the file is operate by local capture will throw expection.
                    using (FileStream stream = new FileStream(filePath, FileMode.OpenOrCreate))
                    {
                        stream.Write(data, 0, (int)RevLen);
                        stream.Flush();
                        stream.Dispose();
                    }
                }
                catch
                {
                    return;
                }
            }
        }
        #endregion

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeNetClient();
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            AllLiveBox.ForEach(x => { x.Run(); });
        }

        private void InitializeComport()
        {
            comPort = null;
            serialPort = ComPort.ScanPort();
            if (serialPort != null)
            {
                comPort = new ComPort(serialPort);
                comPort.Received += new EventHandler(Comport_Received);
                Log.Info("InitializeComport done");
            }
            if (comPort == null)
            {
                Log.Error("Cannot connect to COM port.");
                if (Constants.SHOW_MESSAGE_NOT_CONNECT_COMPORT)
                {
                    System.Windows.MessageBox.Show("Không kết nối được cổng COM.");
                }
            }
        }
        //public static List<string> ReadTruckWhiteList()
        //{
        //    using (var reader = new StreamReader("PlateWhiteList.csv"))
        //    {
        //        while (!reader.EndOfStream)
        //        {
        //            var line = reader.ReadLine();
        //            var values = line.Split(' ');
        //            plates.Add(values[0]);
        //        }
        //    }
        //    foreach (string p in plates)
        //    {
        //        Log.Info(p);

        //    }

        //    return plates;
        //}

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            RestHelper.SendStatus(pcMac);
        }

        private void dispatcherCameraTimer_Tick(object sender, EventArgs e)
        {
            foreach (String ip in listCamOnl)
            {
                RestHelper.SendCameraStatus(ip);
            }
        }

        private void InitializeServer()
        {
            try
            {
                server = new Server();
                server.Received += new EventHandler(Server_Received);
                Log.Info("InitializeServer done");
            }
            catch (Exception ex)
            {
                Log.Error("Cannot initialize TCP server.");
                Log.Error(ex.Message);
                MessageBox.Show("Không khởi tạo được server TCP.");
            }

        }

        /*private void InitializeMqtt()
        {
            client = new MqttClient(MQTT_IP, MQTT_PORT, false, null, null, MqttSslProtocols.None);
            string clientId = Guid.NewGuid().ToString();
            client.Connect(clientId);
            if (!MAIN_APP)
            {
                // register to message received 
                client.MqttMsgPublishReceived += Client_MqttMsgPublishReceived;
                // subscribe to the topic
                client.Subscribe(new string[] { MQTT_TOPIC }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
            }
        }*/

        private void Client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            try
            {
                LogInfo logInfo = JsonConvert.DeserializeObject<LogInfo>(Encoding.ASCII.GetString(e.Message));
                ClearOverviewImage();
                ShowImageFromMqtt(logInfo);
                logInfo.IsGsImage = true;
                logInfo.Direction = DIRECTIONS[logInfo.Direction.ToUpper()];
                logInfo.LicensePlate = StringUtil.RemoveSpecialCharacters(logInfo.LicensePlate);
                logInfo.LogTime = DateTime.Parse(logInfo.LogTime).ToString("HH:mm:ss dd-MM-yyyy");
                logInfo.OpenType = OPEN_TYPES[logInfo.OpenType.ToString()];
                AppendLocalLog(logInfo);
                RefreshUi(false);
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        private void Comport_Received(object sender, EventArgs e)
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    ComData comData = (ComData)sender;
                    Console.WriteLine("message" + comData.message);
                    if (comData.message.Equals(AUTO_OPEN_MESSAGE))
                    {
                        CreateLog(OpenType.REMOTE, false);
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        private void Server_Received(object sender, EventArgs e)
        {
            Log.Info("Server Data" + server.Rx_Data);
            try
            {
                RecognitionData recognitionData = JsonConvert.DeserializeObject<RecognitionData>(server.Rx_Data);
                ShowLicencePlate(recognitionData);
                List<string> licensePlates = new List<string>();
                for (int i = 0; i < recognitionData.Results.Count; i++)
                {
                    licensePlates.Add(recognitionData.Results[i].LicensePlateStr);
                }
                string licensePlateStr = StringUtil.RemoveSpecialCharacters(licensePlates.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First());
                Log.Info("License Plate: " + licensePlateStr);
                if (TRIGGER_AUTO_OPEN && STATION_ID == 4558)
                {
                    if (!String.IsNullOrEmpty(licensePlateStr))
                    {
                        if (TruckComingShare.Instance.LicenseAvaiable(new License { LicensePlate = licensePlateStr }))
                        {
                            ExcuteOpenBarrier(OpenType.AUTO_WHITELIST, false);
                        }
                        else
                        {
                            CreateLog(OpenType.AUTO, false);
                        }
                    }
                }
                else if (TRIGGER_AUTO_OPEN)
                {
                    if (!String.IsNullOrEmpty(licensePlateStr))
                    {
                        if (TruckComingShare.Instance.TruckAvaiable(new TruckInfo { TruckCode = licensePlateStr }))
                        {
                            ExcuteOpenBarrier(OpenType.AUTO_WHITELIST, false);
                        }
                        else
                        {
                            CreateLog(OpenType.AUTO, false);
                        }
                    }
                }
                else
                {
                    if (!String.IsNullOrEmpty(licensePlateStr))
                    {
                        if (TruckComingShare.Instance.TruckAvaiable(new TruckInfo { TruckCode = licensePlateStr }))
                        {
                            ExcuteOpenBarrier(OpenType.AUTO_WHITELIST, false);
                        }
                        if (!Constants.VERIFY_LICENSE)
                        {
                            ExcuteOpenBarrier(OpenType.AUTO, false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("License Plate is empty");
                Log.Error(ex.ToString());
            }

        }

        #region Show images functions
        private void AddOverviewImageToPanel(byte[] binaryImage, int index)
        {
            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = new MemoryStream(binaryImage);
            bitmapImage.EndInit();

            if (index == 0)
            {
                OverviewImage.Source = bitmapImage;
            }
            Image image = new Image();
            image.Source = bitmapImage;

            ListOverviewImage.Add(image);
            var imageWrapper = new StackPanel();
            var imageWrapperBorder = new Border();
            imageWrapperBorder.BorderBrush = Brushes.White;
            imageWrapperBorder.HorizontalAlignment = HorizontalAlignment.Stretch;
            imageWrapperBorder.BorderThickness = new Thickness(1);

            var imageTitle = new Label();
            imageTitle.Height = 20;
            string cameraName = "Camera " + (index + 1);
            imageTitle.Content = cameraName;
            imageTitle.Padding = new Thickness(0);
            imageTitle.Foreground = Brushes.Black;
            imageTitle.HorizontalAlignment = HorizontalAlignment.Stretch;
            imageTitle.HorizontalContentAlignment = HorizontalAlignment.Center;
            imageTitle.VerticalAlignment = VerticalAlignment.Center;
            imageTitle.VerticalContentAlignment = VerticalAlignment.Center;
            imageTitle.FontSize = 11;

            imageWrapper.Children.Add(imageTitle);
            imageWrapper.Children.Add(image);

            imageWrapperBorder.Child = imageWrapper;
            imageWrapperBorder.Margin = new Thickness(0, 0, 0, 5);
            image.Cursor = Cursors.Hand;
            image.Tag = imageTitle;
            image.MouseDown += Image_MouseDown;

            Grid.SetRow(imageWrapperBorder, index);
            OverviewImagePanel.Children.Add(imageWrapperBorder);
            OverviewImagePanel.VerticalAlignment = VerticalAlignment.Top;
            image.Width = OverviewImagePanel.ActualWidth - 2;
        }

        private void ShowOverviewImages(List<string> overviewImageUrls)
        {
            int numberOfOverviewImages = overviewImageUrls.Count;

            // Add row
            var gridRow = new RowDefinition();
            OverviewImagePanel.RowDefinitions.Add(gridRow);
            List<string> licensePlates = new List<string>();
            for (int i = 0; i < numberOfOverviewImages; i++)
            {
                var row = new RowDefinition();
                OverviewImagePanel.RowDefinitions.Add(row);
            }

            for (int i = 0; i < numberOfOverviewImages; i++)
            {
                byte[] binaryImage = Helpers.GetImageFromUrl(overviewImageUrls[i]);
                AddOverviewImageToPanel(binaryImage, i);
            }
        }

        private void ShowOverviewByteImages(List<byte[]> overviewImages)
        {
            int numberOfOverviewImages = overviewImages.Count;

            // Add row
            var gridRow = new RowDefinition();
            OverviewImagePanel.RowDefinitions.Add(gridRow);
            List<string> licensePlates = new List<string>();
            for (int i = 0; i < numberOfOverviewImages; i++)
            {
                var row = new RowDefinition();
                OverviewImagePanel.RowDefinitions.Add(row);
            }

            for (int i = 0; i < numberOfOverviewImages; i++)
            {
                byte[] binaryImage = overviewImages[i];
                AddOverviewImageToPanel(binaryImage, i);
            }
        }

        private void AddLicensePlateToPanel(byte[] binaryImage, int rowIndex, int columnIndex)
        {
            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = new MemoryStream(binaryImage);
            bitmapImage.EndInit();

            Image image = new Image();
            image.Source = bitmapImage;
            image.Height = 100;
            image.Width = 200;
            image.Stretch = Stretch.Uniform;

            var imageWrapper = new StackPanel();
            var imageWrapperBorder = new Border();
            imageWrapperBorder.BorderBrush = Brushes.White;
            imageWrapperBorder.BorderThickness = new Thickness(1);

            imageWrapper.Children.Add(image);

            imageWrapperBorder.Child = imageWrapper;

            Grid.SetRow(imageWrapperBorder, rowIndex);
            Grid.SetColumn(imageWrapperBorder, columnIndex);

            LicensePlateImage.Children.Add(imageWrapperBorder);
        }

        private void ShowLicensePlateByteImages(List<byte[]> licensePlateImages)
        {
            // Set up grid rows, columns
            int numberOfColumn = 2;
            for (int i = 0; i < numberOfColumn; i++)
            {
                var columnRow = new ColumnDefinition();
                columnRow.Width = new GridLength(1, GridUnitType.Star);
                LicensePlateImage.ColumnDefinitions.Add(columnRow);
            }

            int numberOfLicensePlateImages = licensePlateImages.Count;
            int totalRow = 0;
            if (numberOfLicensePlateImages % 2 == 0)
            {
                totalRow = numberOfLicensePlateImages / 2;
            }
            else
            {
                totalRow = numberOfLicensePlateImages / 2 + 1;
            }
            for (int i = 0; i < totalRow; i++)
            {
                var rowDefinition = new RowDefinition();
                rowDefinition.Height = new GridLength(1, GridUnitType.Star);
                LicensePlateImage.RowDefinitions.Add(rowDefinition);
            }

            int columnIndex = 0;
            int rowIndex = 0;
            for (int i = 0; i < numberOfLicensePlateImages; i++)
            {
                byte[] binaryImage = licensePlateImages[i];

                // Add to panel
                AddLicensePlateToPanel(binaryImage, rowIndex, columnIndex);
                if (columnIndex % 2 != 0)
                {
                    columnIndex = 0;
                    rowIndex++;
                }
                else
                {
                    columnIndex++;
                }
            }
        }

        private void ShowLicensePlateImages(List<string> licensePlateImageUrls)
        {
            // Set up grid rows, columns
            int numberOfColumn = 2;
            for (int i = 0; i < numberOfColumn; i++)
            {
                var columnRow = new ColumnDefinition();
                columnRow.Width = new GridLength(1, GridUnitType.Star);
                LicensePlateImage.ColumnDefinitions.Add(columnRow);
            }

            int numberOfLicensePlateImages = licensePlateImageUrls.Count;
            int totalRow = 0;
            if (numberOfLicensePlateImages % 2 == 0)
            {
                totalRow = numberOfLicensePlateImages / 2;
            }
            else
            {
                totalRow = numberOfLicensePlateImages / 2 + 1;
            }
            for (int i = 0; i < totalRow; i++)
            {
                var rowDefinition = new RowDefinition();
                rowDefinition.Height = new GridLength(1, GridUnitType.Star);
                LicensePlateImage.RowDefinitions.Add(rowDefinition);
            }

            int columnIndex = 0;
            int rowIndex = 0;
            for (int i = 0; i < numberOfLicensePlateImages; i++)
            {
                byte[] binaryImage = Helpers.GetImageFromUrl(licensePlateImageUrls[i]);

                // Add to panel
                AddLicensePlateToPanel(binaryImage, rowIndex, columnIndex);
                if (columnIndex % 2 != 0)
                {
                    columnIndex = 0;
                    rowIndex++;
                }
                else
                {
                    columnIndex++;
                }
            }
        }
        #endregion

        private void ShowLicencePlate(RecognitionData recognitionData)
        {
            Dispatcher.Invoke(() =>
            {
                ClearOverviewImages();
                ListOverviewImage.Clear();
                ClearLicensePlateImages();
                if (recognitionData.Results != null && recognitionData.Results.Count > 0)
                {
                    List<string> licensePlates = new List<string>();
                    for (int i = 0; i < recognitionData.Results.Count; i++)
                    {
                        LicensePlate licensePlate = recognitionData.Results[i];
                        licensePlates.Add(licensePlate.LicensePlateStr);

                        if (!string.IsNullOrWhiteSpace(licensePlate.Image))
                        {
                            overViewImages.Add(Convert.FromBase64String(licensePlate.Image));
                        }

                        if (!string.IsNullOrWhiteSpace(licensePlate.LicensePlateImage))
                        {
                            licensePlateImages.Add(Convert.FromBase64String(licensePlate.LicensePlateImage));
                        }
                    }

                    string licensePlateStr = licensePlates.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();
                    txtLicensePlate.Text = licensePlateStr;

                    ShowOverviewByteImages(overViewImages);

                    ShowLicensePlateByteImages(licensePlateImages);
                }
            });
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            OverviewImage.Source = ((Image)sender).Source;
            if (sender is Image selectedImage)
            {
                if (selectedImage.Tag is Label selectedImageText)
                {
                    selectedImageText.Background = HexToSolidColor("#069255");
                    selectedImageText.Foreground = HexToSolidColor("#fff");
                    ListOverviewImage.ForEach(x =>
                    {
                        if (x != selectedImage)
                        {
                            if (x.Tag is Label xText)
                            {
                                xText.Background = HexToSolidColor("#fff");
                                xText.Foreground = HexToSolidColor("#000");
                            }
                        }
                    });
                }
            }
        }

        private Brush HexToSolidColor(string colorInHex)
        {
            return (Brush)new BrushConverter().ConvertFrom(colorInHex);
        }

        private void CloseBarrierButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (comPort != null)
                {
                    comPort.CloseBarrier(serialPort);
                    if (!Constants.VERSION.Equals("1"))
                    {
                        Task.Run(() =>
                        {
                            Task.Delay(500).Wait();
                            comPort.CloseRelayCloseBarrier();
                        });
                    }
                }
                else
                {
                    InitializeComport();
                    if (comPort != null)
                    {
                        if (serialPort != null)
                        {
                            comPort.CloseBarrier(serialPort);
                            if (!Constants.VERSION.Equals("1"))
                            {
                                Task.Run(() =>
                                {
                                    Task.Delay(500).Wait();
                                    comPort.CloseRelayCloseBarrier();
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                InitializeComport();
                if (comPort != null)
                {
                    comPort.CloseBarrier(serialPort);
                    if (!Constants.VERSION.Equals("1"))
                    {
                        Task.Run(() =>
                        {
                            Task.Delay(500).Wait();
                            comPort.CloseRelayCloseBarrier();
                        });
                    }
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void OpenBarrierButton_Click(object sender, RoutedEventArgs e)
        {
            if (CAPTURE){
                try
                {
                    NET_SNAP_PARAMS asyncSnap = new NET_SNAP_PARAMS();
                    asyncSnap.Channel = _chanelID;
                    asyncSnap.Quality = 6;
                    asyncSnap.ImageSize = 2;
                    asyncSnap.mode = 0;
                    asyncSnap.InterSnap = 0;
                    bool ret = NETClient.SnapPictureEx(_LoginID, asyncSnap, IntPtr.Zero);
                    if (!ret)
                    {
                        MessageBox.Show(this, NETClient.GetLastError());
                        Log.Error("Snap picture" + NETClient.GetLastError());
                        return;
                    }
                    Log.Info("result: " + ret);

                }
                catch (Exception ex)
                {
                    Log.Error(ex.ToString());
                }
            }
            else
            {
                ExcuteOpenBarrier(OpenType.MANUAL, false);
            }


        }
        private void ExcuteOpenBarrier(OpenType openType, bool isMainThread)
        {
            bool openSuccess = false;
            try
            {
                if (comPort != null)
                {
                    if (comPort.OpenBarrier())
                    {
                        openSuccess = true;
                    }
                    if (!Constants.VERSION.Equals("1"))
                    {
                        Task.Run(() =>
                        {
                            Task.Delay(500).Wait();
                            comPort.CloseRelayOpenBarrier();
                        });
                    }
                }
                else
                {
                    InitializeComport();
                    if (comPort != null)
                    {
                        if (comPort.OpenBarrier())
                        {
                            openSuccess = true;
                        }
                        if (!Constants.VERSION.Equals("1"))
                        {
                            Task.Run(() =>
                            {
                                Task.Delay(500).Wait();
                                comPort.CloseRelayOpenBarrier();
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                InitializeComport();
                if (comPort != null)
                {
                    if (comPort.OpenBarrier())
                    {
                        openSuccess = true;
                    }
                    if (!Constants.VERSION.Equals("1"))
                    {
                        Task.Run(() =>
                        {
                            Task.Delay(500).Wait();
                            comPort.CloseRelayOpenBarrier();
                        });
                    }
                }
                else
                {
                    if (Constants.SHOW_MESSAGE_NOT_CONNECT_COMPORT)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            if (!openSuccess && Constants.CREATE_LOG_WHEN_NOT_CONNECT_COMPORT)
            {
                Log.Info("Create Log: " + OpenType.ERROR);
                CreateLog(openType, isMainThread);
            }
            else if (openSuccess)
            {
                Log.Info("Create Log: " + openType);
                CreateLog(openType, isMainThread);
            }
        }

        private void CreateLog(OpenType openType, bool isMainThread)
        {
            try
            {
                int stationId = STATION_ID;
                int gateId = GATE_ID;
                string direction = DIRECTION;
                string logTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (isMainThread)
                {
                    licensePlate = "";
                    if (!txtLicensePlate.Text.Equals(PLACEHOLDER))
                    {
                        licensePlate = txtLicensePlate.Text;
                    }
                }
                else
                {
                    Dispatcher.Invoke(() =>
                    {
                        licensePlate = "";
                        if (!txtLicensePlate.Text.Equals(PLACEHOLDER))
                        {
                            licensePlate = txtLicensePlate.Text;
                        }
                    });
                }
                if (openType.ToString().Equals("MANUAL") && (overViewImages.Count == 0) && overviewImageByManual != null)
                {
                    overViewImages.Add(overviewImageByManual);
                }
                int count = overViewImages.Count;
                for (int i = 1; i < overViewImages.Count; i++)
                {
                    Log.Info("i " + i);

                }
                List<byte[]> currentOverViewImages = overViewImages.ToList();
                List<byte[]> currentLicensePlateImages = licensePlateImages.ToList();
                LogInfoJson logInfoJson = new LogInfoJson()
                {
                    StationId = stationId,
                    GateId = gateId,
                    Direction = direction.ToUpper(),
                    LicensePlate = StringUtil.RemoveSpecialCharacters(licensePlate),
                    LogTime = logTime,
                    OverviewImages = currentOverViewImages,
                    LicensePlateImages = currentLicensePlateImages,
                    OpenType = openType.ToString(),
                };

                AppendLocalLog(new LogInfo()
                {
                    StationId = stationId,
                    GateId = gateId,
                    Direction = DIRECTIONS[direction.ToUpper()],
                    LicensePlate = StringUtil.RemoveSpecialCharacters(licensePlate),
                    LogTime = DateTime.Parse(logTime).ToString("HH:mm:ss dd-MM-yyyy"),
                    OpenType = OPEN_TYPES[openType.ToString()],
                    IsGsImage = false,
                    OverviewByteImages = currentOverViewImages,
                    LicensePlateByteImages = currentLicensePlateImages,
                });

                overViewImages.Clear();
                licensePlateImages.Clear();
                licensePlate = "";
                int count1 = overViewImages.Count;

                var thread = new Thread(() =>
                {
                    logInfoJson.Late = false;
                    LogInfo logInfo = RestHelper.CreateLog(logInfoJson);
                    if (logInfo == null)
                    {
                        logInfoJson.Late = true;
                        WriteLogAsync(logInfoJson);
                        Log.Info("Late when log null" + logInfoJson.Late);
                    }
                    /*else
                    {
                        if (PUSH2MQTT)
                        {
                            if (!client.IsConnected)
                            {
                                Log.Info("Re-InitializeMqtt");
    *//*                            InitializeMqtt();
    *//*                        }
                            client.Publish(MQTT_TOPIC, Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(logInfo)), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
                        }
                    }*/
                });
                thread.Start();

                RefreshUi(isMainThread);
            }
            catch (Exception ex)
            {
                Log.Error("Lỗi khi tạo log", ex);
            }
            
        }

        private void InitializeLiveBox()
        {
            ListScreenPanel.Children.Remove(LivePanel);
            LivePanel.RowDefinitions.Clear();
            LivePanel.ColumnDefinitions.Clear();
            LivePanel.Children.Clear();
            try
            {
/*                RestHelper.SendStatus();
*/              cameraInfos = RestHelper.GetCamera();

                TruckComingShare.Instance.TruckAvaiable(new TruckInfo());

                currentNumberOfLiveBox = cameraInfos.Count;
                int numberOfLiveBox = 0;
                int numberOfColumn = 0;
                if (currentNumberOfLiveBox <= 4)
                {
                    numberOfLiveBox = 4;
                    numberOfColumn = 2;
                }
                else if (currentNumberOfLiveBox > 4 && currentNumberOfLiveBox <= 6)
                {
                    numberOfLiveBox = 6;
                    numberOfColumn = 3;
                }
                else
                {
                    numberOfLiveBox = 9;
                    numberOfColumn = 3;
                }

                var index = 0;
                var row_index = 0;
                var column_index = 0;
                for (int i = 0; i < numberOfColumn; i++)
                {
                    var columnRow = new ColumnDefinition();
                    LivePanel.ColumnDefinitions.Add(columnRow);
                }

                for (int i = 0; i < numberOfLiveBox / numberOfColumn; i++)
                {
                    var gridRow = new RowDefinition();
                    LivePanel.RowDefinitions.Add(gridRow);
                }

                AllLiveBox.Clear();
                for (int i = 0; i < currentNumberOfLiveBox; i++)
                {
                    var liveBox = new LiveBox
                    {
                        info = new LiveBoxData()
                        {
                            PublicIp = cameraInfos[i].Ip,
                            Port = cameraInfos[i].Port,
                            Username = cameraInfos[i].Username,
                            Password = cameraInfos[i].Password,
                            ChannelNo = cameraInfos[i].Channel,
                            Name = cameraInfos[i].Name
                        },
                        column_index = column_index,
                        row_index = row_index
                    };
                    if (cameraInfos[i].Pc_mac != null)
                    {
                        pcMac = cameraInfos[i].Pc_mac;
                        ip = cameraInfos[i].Ip;
                            }
                    if (i == 0) { liveBox.info.ChannelNo = 0; }
                    Log.Info("Ip " + cameraInfos[i].Ip);
                    Log.Info("Port " + cameraInfos[i].Port);
                    Log.Info("Username " + cameraInfos[i].Username);
                    Log.Info("Password " + cameraInfos[i].Password);
                    Log.Info("Name " + cameraInfos[i].Name);
                    Log.Info("Dvr_id " + cameraInfos[i].Dvr_id);
                    Log.Info("Channel " + cameraInfos[i].Channel);
                    Log.Info("Pc_mac " + cameraInfos[i].Pc_mac);
                    StationName = cameraInfos[i].StationName;
                    GateName = cameraInfos[i].GateName;
                    if(i == 2 && IntPtr.Zero == _LoginID)
                    {
                        string ip = cameraInfos[i].Ip;
                        string userName = cameraInfos[i].Username;
                        string password = cameraInfos[i].Password;
                        int port = cameraInfos[i].Port;
                        ushort uport = Convert.ToUInt16(port);
                        int chanelID = cameraInfos[i].Channel;
                        _chanelID = Convert.ToUInt32(chanelID);
                        //set param to remote capture
                        _LoginID = NETClient.LoginWithHighLevelSecurity(ip, uport, userName, password, EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref _DeviceInfo);
                        if (IntPtr.Zero == _LoginID)
                        {
                            MessageBox.Show(NETClient.GetLastError());
                            return;
                        }
                    }

                    liveBox.row_index = row_index;
                    liveBox.column_index = column_index;
                    liveBox.box_index = LivePanel.Children.Add(liveBox);
                    liveBox.refParentWindow = this;

                    if (i == 0)
                    {
                        currentLiveBox = new LiveBox
                        {
                            info = new LiveBoxData()
                            {
                                PublicIp = cameraInfos[i].Ip,
                                Port = cameraInfos[i].Port,
                                Username = cameraInfos[i].Username,
                                Password = cameraInfos[i].Password,
                                ChannelNo = 0,
                                Name = cameraInfos[i].Name
                            },
                            column_index = column_index,
                            row_index = row_index
                        };
                        HandleSelectLiveBox(liveBox);

                        ScreenPanel.Children.Add(currentLiveBox);
                    }

                    Grid.SetRow(liveBox, row_index);
                    Grid.SetColumn(liveBox, column_index);
                    AllLiveBox.Add(liveBox);
                    ++index;
                    ++column_index;
                    if (index % numberOfColumn == 0)
                    {
                        column_index = 0;
                        ++row_index;
                    }
                }

                ListScreenPanel.Children.Add(LivePanel);
                Log.Info("InitializeLiveBox done");
                RestHelper.SendStatus(pcMac);
                System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
                dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
                dispatcherTimer.Interval = new TimeSpan(0, 15, 0);
                dispatcherTimer.Start();
                System.Windows.Threading.DispatcherTimer dispatcherCameraTimer = new System.Windows.Threading.DispatcherTimer();
                dispatcherCameraTimer.Tick += new EventHandler(dispatcherCameraTimer_Tick);
                dispatcherCameraTimer.Interval = new TimeSpan(0, 1, 0);
                dispatcherCameraTimer.Start();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                if (string.IsNullOrEmpty(ex.Message))
                {
                    MessageBox.Show("Không lấy được thông tin camera.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void HandleSelectLiveBox(LiveBox liveBox)
        {
            liveBox.IsSelect = Helpers.HexToSolidColor("#069255");
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            try
            {
                CheckVersionApp();
                if (MAIN_APP)
                {
                    //ReadLogFile();
                    InitializeServer();
                    InitializeComport();
                }
                InitializeLiveBox();
                /*if (PUSH2MQTT)
                {
                    InitializeMqtt();
                }*/
                InitializeHistoryGrid();
                AllLiveBox.ForEach(x => { x.Run(); });
                if (currentLiveBox != null)
                {
                    currentLiveBox.Run();
                }
                if (!VERSION.Equals("1"))
                {
                    this.CheckRemote();
                }
               
                this.Title = "GHTK BARRIER v" + APPVERSION + " - " + StationName + " - " + GateName;
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        private void InitializeHistoryGrid()
        {
            try
            {
                List<LogInfo> data = RestHelper.GetLogs();

                if (data.Count > 0)
                {
                    logs = data.ToList();
                    foreach (LogInfo log in logs)
                    {
                        log.IsGsImage = true;
                        string logTime = log.LogTime;
                        string formatlogTime = logTime.Split('[').First();
                        log.LogTime = DateTime.Parse(formatlogTime).ToString("HH:mm:ss dd-MM-yyyy");
                        log.OpenType = OPEN_TYPES[log.OpenType];
                        log.Direction = DIRECTIONS[log.Direction];
                    }
                    HistoryGrid.ItemsSource = logs;
                }
                Log.Info("InitializeHistoryGrid done");
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                HistoryGrid.ItemsSource = null;
            }
        }

        private void RefreshUi(bool isMainThread)
        {
            if (isMainThread)
            {
                HistoryGrid.ItemsSource = null;
                HistoryGrid.ItemsSource = logs;
                txtLicensePlate.Text = PLACEHOLDER;
                Log.Info("Thread" + isMainThread);
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    HistoryGrid.ItemsSource = null;
                    HistoryGrid.ItemsSource = logs;
                    txtLicensePlate.Text = PLACEHOLDER;
                    Log.Info("Thread" + isMainThread);
                });
            }

        }

        static async void WriteLogAsync(LogInfoJson logInfoJson)
        {
            string jsonLog = JsonConvert.SerializeObject(logInfoJson);
            try
            {
                using (StreamWriter writer = new(LOG_FILE_NAME, append: true))
                {
                    await writer.WriteLineAsync(jsonLog);
                }
            }
            catch
            {
                return;
            }
        }

        static async void OverwriteLogsAsync(List<LogInfoJson> logInfoJsons)
        {
            File.Delete(LOG_FILE_NAME);
            foreach (LogInfoJson logInfoJson in logInfoJsons)
            {
                string jsonLog = JsonConvert.SerializeObject(logInfoJson);
                try
                {
                    using (StreamWriter writer = new(LOG_FILE_NAME, append: true))
                    {
                        await writer.WriteLineAsync(jsonLog);
                    }
                }
                catch
                {
                    return;
                }
            }
        }

        private void AppendLocalLog(LogInfo logInfo)
        {
            if (logs.Count >= 30)
            {
                logs.RemoveAt(logs.Count - 1);
            }
            logs.Insert(0, logInfo);
        }

        private void MetroWindow_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    e.Handled = true;
                    ExcuteOpenBarrier(OpenType.MANUAL, true);
                    break;
                case Key.F2:
                    e.Handled = true;
                    txtLicensePlate.Focus();
                    break;
                default:
                    break;
            }
        }

        private void txtLicensePlate_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    e.Handled = true;
                    ExcuteOpenBarrier(OpenType.MANUAL, true);
                    break;
                default:
                    break;
            }
        }

        private void txtLicensePlate_GotFocus(object sender, EventArgs e)
        {
            txtLicensePlate.Foreground = Brushes.Black;
            if (txtLicensePlate.Text.Equals(PLACEHOLDER))
            {
                txtLicensePlate.Text = "";
            }
        }

        private void txtLicensePlate_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicensePlate.Text))
            {
                txtLicensePlate.Text = PLACEHOLDER;
                txtLicensePlate.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#808080")); ;
            }
        }

        private void ReadLogFile()
        {
            if (!File.Exists(LOG_FILE_NAME)) return;

            int counter = 0;
            List<LogInfoJson> logInfoJsons = new List<LogInfoJson>();
            // Đọc file log.txt và đẩy log lên server
            foreach (string line in File.ReadLines(LOG_FILE_NAME))
            {
                LogInfoJson logInfoJson = JsonConvert.DeserializeObject<LogInfoJson>(line);
                LogInfo result = RestHelper.CreateLog(logInfoJson);
                if (result == null)
                {
                    logInfoJsons.Add(logInfoJson);
                    counter++;
                }
            }
            OverwriteLogsAsync(logInfoJsons);
            Log.Info("ReadLogFile number of logs cannot push to server: " + counter);
        }

        private void OverviewImagePanel_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            var newWidth = e.NewSize.Width;
            ListOverviewImage.ForEach(x =>
            {
                x.Width = newWidth - 2;
            });
        }

        public void ChangeLiveBox(int columnIndex, int rowIndex, int boxIndex)
        {
            for (int i = 0; i < AllLiveBox.Count; i++)
            {
                LiveBox liveBox = AllLiveBox[i];
                liveBox.LiveActionBar.Background = HexToSolidColor("#2E313A");
                if (liveBox.column_index == columnIndex &&
                    liveBox.row_index == rowIndex &&
                    liveBox.box_index == boxIndex)
                {
                    liveBox.LiveActionBar.Background = HexToSolidColor("#069255");
                    currentLiveBox.Dispose();
                    ScreenPanel.RowDefinitions.Clear();
                    ScreenPanel.ColumnDefinitions.Clear();
                    ScreenPanel.Children.Clear();
                    currentLiveBox = new LiveBox
                    {
                        info = new LiveBoxData()
                        {
                            PublicIp = liveBox.info.PublicIp,
                            Port = liveBox.info.Port,
                            Username = liveBox.info.Username,
                            Password = liveBox.info.Password,
                            ChannelNo = liveBox.info.ChannelNo,
                            Name = liveBox.info.Name
                        },
                        column_index = 0,
                        row_index = 0
                    };
                    currentLiveBox.Run();
                    ScreenPanel.Children.Add(currentLiveBox);
                }
            }
        }

        private void HistoryGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Ensure row was clicked and not empty space
            var row = ItemsControl.ContainerFromElement((DataGrid)sender,
                                                e.OriginalSource as DependencyObject) as DataGridRow;
            if (row == null) return;

            ShowImageHistory((LogInfo)row.Item);
        }

        private void ShowImageFromMqtt(LogInfo logInfo)
        {
            Dispatcher.Invoke(() =>
            {
                ClearOverviewImages();
                ListOverviewImage.Clear();
                if (logInfo.OverviewImages != null)
                {
                    ShowOverviewImages(logInfo.OverviewImages);
                }

                ClearLicensePlateImages();
                if (logInfo.LicensePlateImages != null)
                {
                    ShowLicensePlateImages(logInfo.LicensePlateImages);
                }
            });
        }

        private void ShowImageHistory(LogInfo logInfo)
        {
            ClearOverviewImage();
            ClearOverviewImages();
            ListOverviewImage.Clear();
            ClearLicensePlateImages();
            if (logInfo.IsGsImage)
            {
                if (logInfo.OverviewImages != null)
                {
                    ShowOverviewImages(logInfo.OverviewImages);
                }

                if (logInfo.LicensePlateImages != null)
                {
                    ShowLicensePlateImages(logInfo.LicensePlateImages);
                }
            }
            else
            {
                if (logInfo.OverviewByteImages != null)
                {
                    ShowOverviewByteImages(logInfo.OverviewByteImages);
                }

                if (logInfo.LicensePlateByteImages != null)
                {
                    ShowLicensePlateByteImages(logInfo.LicensePlateByteImages);
                }
            }
        }

        public void CheckRemote()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        bool result = false;
                        Task.Delay(8000).Wait();
                        result = comPort.RemoteOpenBarrier(VERSION);
                        Log.Info(result);
                        Log.Info(status);
                        Log.Info("");
                        if (result)
                        {
                            if(status)
                            {
                                CreateLog(OpenType.REMOTE, false);
                            }
                            status = false;
                        }
                        else
                        {
                            status = true;
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Error("Lỗi check remote", e);
                    }
                }
            });
        }
        private void UpdateApplicationNowBtn_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: AppVersionDto appVersionDto })
            {
                // Tải file mới về
                var pid = Process.GetCurrentProcess();
                var GBarriers = Process.GetProcessesByName("GBarrier");
                foreach (var process in GBarriers)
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
                DeleteInFolder(folderName);
            }
            var webClient = new WebClient();
            webClient.DownloadFileCompleted += delegate (object sender, AsyncCompletedEventArgs args)
            {

                if (File.Exists(filename))
                {
                    ZipFile.ExtractToDirectory(filename, folderName);
                    var folders = Directory.GetDirectories(folderName, "GBarrier_v*");
                    if (folders.Length > 0)
                    {
                        DeleteInFolder(AppCurrentTempPath);
                        var folder = folders[0];
                        CopyFilesRecursively(folder, AppCurrentTempPath);
                        // Tắt app 
                        Task.Delay(2000).ContinueWith(t =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                UpdateBtnIcon.Visibility = Visibility.Collapsed;
                                UpdateBtnIcon.Spin = false;
                                UpdateBtnIcon.IsEnabled = true;
                                this.Close();
                            });
                            string sAppPath = $"{AppCurrentTempPath}\\GBarrier\\GBarrier.exe";
                            var processInfo = new ProcessStartInfo(sAppPath);
                            var format = string.Format(
                                "CheckingUpdate \" {0} \" {1}",
                                AppDomain.CurrentDomain.BaseDirectory, appVersion);
                            processInfo.Arguments = format;
                            CheckUpdateProcess = CreateProcess(processInfo);
                        });
                    }
                }
            };
            await webClient.DownloadFileTaskAsync(new Uri(url), filename);
        }

        public static void DeleteInFolder(string path)
        {
            var di = new DirectoryInfo(path);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                if (dir.Name == "videos" || dir.Name == "image" || dir.Name == "data" || dir.Name == "logs")
                    continue;
                dir.Delete(true);
            }
        }

        public static void CopyFilesRecursively(string sourcePath, string targetPath)
        {

            //Now Create all of the directories
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }

            //Copy all the files & Replaces any files with the same name
            foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
            }
        }

        public Process CreateProcess(ProcessStartInfo startInfo)
        {
            var newProcess = Process.Start(startInfo);
            return newProcess;
        }


        private void CheckVersionApp()
        {
            SettingData version = RestHelper.GetSetting("VERSION_APP");

            string currentVersion = Constants.APPVERSION;
            var newVersion = new Version(version.value);
            var appVersion = new Version(currentVersion);
            if (appVersion.CompareTo(newVersion) < 0)
            {
                if (MessageBox.Show("Bạn có muốn cập nhật phiên bản mới nhất?", "Question", (MessageBoxButton)MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    SettingData name = RestHelper.GetSetting("NAME");

                    SettingData downloadLink = RestHelper.GetSetting("DOWNLOAD_LINK");


                    AppVersionDto appVersionDto = new AppVersionDto()   
                    {
                        Version = version.value,
                        Name = name.value,
                        DownloadLink = downloadLink.value
                    };
                    CheckUpdateContainer.Visibility = Visibility.Visible;
                    UpdateApplicationNowBtn.Tag = appVersionDto;
                    UpdateInfoTxt.Text =
                        $"Ứng dụng GHTK Barrier đã có phiên bản {newVersion}.Vui lòng xác nhận để sử dụng tính năng mới nhất";

                }
            }

        }
    }
}
