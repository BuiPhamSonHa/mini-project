using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GalaSoft.MvvmLight;
using GEntrance.Dto;
using GEntrance.Utils;

namespace GEntrance.ViewModel
{
    public class GateItem : ViewModelBase
    {


        public GateInfoDto GateInfo { get; set; }
        public RegisterLicensePlateDto RegisterLicensePlateDto { get; set; }


        private string _direction;
        /// <summary>
        /// Chiều capture của gate
        /// In/Out
        /// </summary>
        public string Direction
        {
            get => _direction;
            set
            {
                _direction = value;
                RaisePropertyChanged();
            }
        }


        private string _detectLicensePlate;
        /// <summary>
        /// Biển số nhận diện được
        /// In/Out
        /// </summary>
        public string DetectLicensePlate
        {
            get => _detectLicensePlate;
            set
            {
                _detectLicensePlate = value;
                RaisePropertyChanged();
            }
        }
        private BitmapImage _checkInLicensePlateImage;
        public BitmapImage CheckInLicensePlateImage
        {
            get => _checkInLicensePlateImage;
            set
            {
                _checkInLicensePlateImage = value;
                RaisePropertyChanged();
            }
        }

        private BitmapImage _checkInFrontImage;
        public BitmapImage CheckInFrontImage
        {
            get => _checkInFrontImage;
            set
            {
                _checkInFrontImage = value;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _detectLicensePlateColor;
        public SolidColorBrush DetectLicensePlateColor
        {
            get
            {
                return _detectLicensePlateColor;
            }
            set
            {
                _detectLicensePlateColor = value;
                RaisePropertyChanged();
            }
        }


        private DateTime _checkInTime;
        /// <summary>
        /// Thời gian
        /// In/Out
        /// </summary>
        public DateTime CheckInTime
        {
            get => _checkInTime;
            set
            {
                _checkInTime = value;
                RaisePropertyChanged();
            }
        }

        private string _checkInOwner;
        /// <summary>
        /// Thông tin chủ xe
        /// In/Out
        /// </summary>
        public string CheckInOwner
        {
            get => _checkInOwner;
            set
            {
                _checkInOwner = value;
                RaisePropertyChanged();
            }
        }
        private string _checkInDepartment;
        /// <summary>
        /// Thông tin bộ phận
        /// In/Out
        /// </summary>
        public string CheckInDepartment
        {
            get => _checkInDepartment;
            set
            {
                _checkInDepartment = value;
                RaisePropertyChanged();
            }
        }


        private string _lineInLicensePlate;
        /// <summary>
        /// Biển số xe khi vào
        /// </summary>
        public string LineInLicensePlate
        {
            get => _lineInLicensePlate;
            set
            {
                _lineInLicensePlate = value;
                RaisePropertyChanged();
            }
        }

        private string _lineOutLicensePlate;

        /// <summary>
        /// Biển số xe khi ra
        /// </summary>
        public string LineOutLicensePlate
        {
            get => _lineOutLicensePlate;
            set
            {
                _lineOutLicensePlate = value;
                RaisePropertyChanged();
            }
        }


        private bool _isShowRegistered;
        /// <summary>
        /// Có hiển thị xe có đăng ký khi xe vào hay không
        /// </summary>
        public bool IsShowRegistered
        {
            get => _isShowRegistered;
            set
            {
                _isShowRegistered = value;
                RaisePropertyChanged();
            }
        }

        private string _detectLicenseRegistered;
        /// <summary>
        /// Xe này đã register hay chưa
        /// In/Out
        /// </summary>
        public string DetectLicenseRegistered
        {
            get => _detectLicenseRegistered;
            set
            {
                _detectLicenseRegistered = value;
                RaisePropertyChanged();
            }
        }

        private SolidColorBrush _detectLicenseRegisteredColor;
        /// <summary>
        /// Xe này đã register hay chưa
        /// In/Out
        /// </summary>
        public SolidColorBrush DetectLicenseRegisteredColor
        {
            get => _detectLicenseRegisteredColor;
            set
            {
                _detectLicenseRegisteredColor = value;
                RaisePropertyChanged();
            }
        }



        public void Update()
        {
            if (this.GateInfo != null)
            {
                this.Direction = this.GateInfo.Direction == Constants.GateDirectionDetect.In ? "Xe vào" : this.Direction == Constants.GateDirectionDetect.Out ? "Xe ra" : "Không xác định";
                if (this.GateInfo.DetectPlates is { Count: > 0 })
                {
                    var detectItem = GateInfo.DetectPlates.First();
                    this.DetectLicensePlate = detectItem.DetectedLicensePlate;
                    if (string.IsNullOrEmpty(detectItem.Image) == false)
                    {
                        this.CheckInLicensePlateImage = Functions.Base64ToBitmap(detectItem.Image);
                        this.DetectLicensePlateColor = this.GateInfo.Direction == Constants.GateDirectionDetect.In ? MainWindow.GreenColor : MainWindow.RedColor;
                    }
                }
                else
                {
                    this.DetectLicensePlate = "Không nhận diện";
                }

                IsShowRegistered = true;
                var owner = "Không có thông tin";
                var department = "Không có thông tin";
                if (this.RegisterLicensePlateDto == null)
                {
                    DetectLicenseRegisteredColor =  MainWindow.RedColor;
                    DetectLicenseRegistered = "Chưa đăng ký";
                }
                else
                {
                    DetectLicenseRegisteredColor = MainWindow.GreenColor;
                    DetectLicenseRegistered = "Đã đăng ký";
                    owner = $"{RegisterLicensePlateDto.Username} - {RegisterLicensePlateDto.Fullname}";
                    department = $"Bộ phận {RegisterLicensePlateDto.Department}";
                }

                this.CheckInOwner = owner;
                this.CheckInDepartment = department;
            }
            else
            {
                IsShowRegistered = false;
            }

            
        }
    }
}
