using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using GalaSoft.MvvmLight;
using GEntrance.Dto;
using GEntrance.Utils;
using MahApps.Metro.IconPacks;
using WG3000_COMM.Core;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace GEntrance.ViewModel
{
    /// <summary>
    /// Mỗi class tương ứng với 1 đầu đọc thẻ
    /// </summary>
    public class Readertem : ViewModelBase
    {

        public delegate void EventOnCardTrigger(Readertem item);
        
        public event EventOnCardTrigger OnCardTrigger;


        public LineItem LineItem { get; set; }

        /// <summary>
        /// Mã của cổng
        /// </summary>
        public int GateId { get; set; }

        /// <summary>
        /// Mã của đầu đọc thẻ 1 -> 4
        /// </summary>
        public int ReaderNo { get; set; }

        /// <summary>
        /// True nếu đây là đầu đọc thẻ cho line vào
        /// </summary>
        public bool IsEnterIn { get; set; }

        public void Configure(int readerNo, string gateId, bool isEnterIn)
        {
            ReaderNo = readerNo;
            GateId = Convert.ToInt16(gateId);
            IsEnterIn = isEnterIn;
        }

        public Readertem(LineItem lineItem)
        {
            this.LineItem = lineItem;
        }

        /// <summary>
        /// Data của đầu đọc khi có tín  hiệu quẹt thẻ
        /// </summary>

        public wgMjControllerSwipeRecord WgMjControllerSwipeRecord { get; set; }




        /// <summary>
        /// Thông tin detect của vision gửi về
        /// </summary>
        public GateInfoDto VisionDetectDto { get; set; }


       

        private CheckInItem _checkInItem;
        /// <summary>
        /// Log Check-In
        /// In/Out
        /// </summary>
        public CheckInItem CheckInItem
        {
            get => _checkInItem;
            set
            {
                _checkInItem = value;
                RaisePropertyChanged();
            }
        }
        
        private BitmapImage _detectOverviewImage;
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public BitmapImage DetectOverviewImage
        {
            get => _detectOverviewImage;
            set
            {
                _detectOverviewImage = value;
                RaisePropertyChanged();
            }
        }

        private BitmapImage _detectLicenseImage;
        /// <summary>
        /// Ảnh biển số
        /// </summary>
        public BitmapImage DetectLicenseImage
        {
            get => _detectLicenseImage;
            set
            {
                _detectLicenseImage = value;
                RaisePropertyChanged();
            }
        }

        private string _detectLicenseText;
        /// <summary>
        /// Text biển số
        /// </summary>
        public string DetectLicenseText
        {
            get => _detectLicenseText;
            set
            {
                _detectLicenseText = value;
                RaisePropertyChanged();
            }
        }

        public void UpdateDetectInfo(GateInfoDto gateInfoDto)
        {
            VisionDetectDto = gateInfoDto;
            if (VisionDetectDto == null) return;
            if (VisionDetectDto.DetectPlates is { Count: > 0 })
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    DetectOverviewImage = Functions.Base64ToBitmap(VisionDetectDto.DetectPlates.First().Image);
                    DetectLicenseImage = Functions.Base64ToBitmap(VisionDetectDto.DetectPlates.First().LicensePlateImage);
                    DetectLicenseText = VisionDetectDto.DetectPlates.First().DetectedLicensePlate;

                    if (DetectLicenseImage != null)
                    {
                        LineItem.DetectLicenseMessage = string.Empty;
                    }
                    if (DetectOverviewImage != null)
                    {
                        LineItem.DetectOverviewMessage = string.Empty;
                    }

                });
                
                
            }
        }
        /// <summary>
        /// Hạn thời gian chờ vision detect ảnh
        /// </summary>
        public long CardTriggerTimeStamp { get; set; }
        public void UpdateTriggerInfo(wgMjControllerSwipeRecord record)
        {
            WgMjControllerSwipeRecord = record;
            if (WgMjControllerSwipeRecord == null) return;
            CardTriggerDateTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            CardTriggerTimeStamp = App.CTimer.ElapsedMilliseconds + App.WaitingVisionDetect;
            OnCardTrigger?.Invoke(this);
        }


        private string _cardTriggerDateTime;
        /// <summary>
        /// Thời gian quẹt thẻ
        /// </summary>
        public string CardTriggerDateTime
        {
            get => _cardTriggerDateTime;
            set
            {
                _cardTriggerDateTime = value;
                RaisePropertyChanged();
            }
        }

        private string _cardTriggerOwner;
        /// <summary>
        /// Chủ xe quẹt thẻ
        /// </summary>
        public string CardTriggerOwner
        {
            get => _cardTriggerOwner;
            set
            {
                _cardTriggerOwner = value;
                RaisePropertyChanged();
            }
        }

        private string _cardTriggerDepartment;
        /// <summary>
        /// Bộ phận quẹt thẻ
        /// </summary>
        public string CardTriggerDepartment
        {
            get => _cardTriggerDepartment;
            set
            {
                _cardTriggerDepartment = value;
                RaisePropertyChanged();
            }
        }

        public bool CardTriggerIsRegistered { get; set; }


        private string _cardTriggerIsRegisteredText;
        /// <summary>
        /// Thẻ này đã được đăng ký hay chưa
        /// </summary>
        public string CardTriggerIsRegisteredText
        {
            get => _cardTriggerIsRegisteredText;
            set
            {
                _cardTriggerIsRegisteredText = value;
                var isRegister = value == "Đã đăng ký";
                CardTriggerIsRegisteredTextForeground = isRegister ? App.AppResources.PrimaryColor : App.AppResources.DangerColor;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _cardTriggerIsRegisteredTextForeground;
        /// <summary>
        /// Thẻ này đã được đăng ký hay chưa
        /// </summary>
        public SolidColorBrush CardTriggerIsRegisteredTextForeground
        {
            get => _cardTriggerIsRegisteredTextForeground;
            set
            {
                _cardTriggerIsRegisteredTextForeground = value;
                RaisePropertyChanged();
            }
        }


        public SolidColorBrush ReaderDirectionForeground =>
            IsEnterIn ? App.AppResources.PrimaryColor : App.AppResources.DangerColor;
        public string ReaderDirectionText =>
            IsEnterIn ? "Xe vào" : "Xe ra";

        public PackIconFontAwesomeKind ReaderDirectionIconKind =>
            IsEnterIn ? PackIconFontAwesomeKind.ArrowDownSolid : PackIconFontAwesomeKind.ArrowUpSolid;

        public void SeIsRegistered(bool isRegister)
        {
            if (isRegister == false)
            {
                CardTriggerIsRegisteredText = "Chưa đăng ký";
                CardTriggerOwner = "Không có thông tin";
                CardTriggerDepartment = "Không có thông tin";
            }
            else
            {
                CardTriggerIsRegisteredText = "Đã đăng ký";
            }
        }

    }

    public class CheckInItem : ViewModelBase
    {
        private string _cardTriggerDateTime;
        /// <summary>
        /// Thời gian quẹt thẻ
        /// </summary>
        public string CardTriggerDateTime
        {
            get => _cardTriggerDateTime;
            set
            {
                _cardTriggerDateTime = value;
                RaisePropertyChanged();
            }
        }

        private BitmapImage _detectOverviewImage;
        /// <summary>
        /// Ảnh toàn cảnh
        /// In/Out
        /// </summary>
        public BitmapImage DetectOverviewImage
        {
            get => _detectOverviewImage;
            set
            {
                _detectOverviewImage = value;
                RaisePropertyChanged();
            }
        }

        private BitmapImage _detectLicenseImage;
        /// <summary>
        /// Ảnh biển số
        /// </summary>
        public BitmapImage DetectLicenseImage
        {
            get => _detectLicenseImage;
            set
            {
                _detectLicenseImage = value;
                RaisePropertyChanged();
            }
        }

        private string _detectLicenseText;
        /// <summary>
        /// Text biển số
        /// </summary>
        public string DetectLicenseText
        {
            get => _detectLicenseText;
            set
            {
                _detectLicenseText = value;
                RaisePropertyChanged();
            }
        }
    }
}
