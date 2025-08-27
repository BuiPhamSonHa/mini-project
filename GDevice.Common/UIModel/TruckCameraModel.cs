using GDevice.Common.Utils;
using MahApps.Metro.IconPacks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class TruckCameraModel : INotifyPropertyChanged
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }
        [JsonProperty("station_id")]
        public string StationId { get; set; }
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        [JsonProperty("name")]
        public string CameraName { get; set; }
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("setup_position")]
        public int SetupPosition { get; set; }
        [JsonProperty("live_status")]
        public int LiveStatus { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("latest_online")]
        public string LatestOnline { get; set; }
        [JsonProperty("is_auto_register")]
        public bool IsAutoRegister { get; set; }
        [JsonProperty("truck")]
        public Truck Truck { get; set; }
        public string vitri { get; set; }
        public string trangthai { get; set; }
        public string trangThaiLive { get; set; }

        [JsonProperty("supplier")]
        public string Supplier { get; set; }

        [JsonIgnore]
        public string LatestOnlineStr { get; set; }
        [JsonIgnore]
        public Brush CameraStatusColor { get; set; }
        [JsonIgnore]
        public string CameraStatusKind { get; set; }
        [JsonIgnore]
        public string CameraTooltip { get; set; }

        [JsonIgnore]
        public string CameraStatusName { get; set; }

        private bool isChecked;

        [JsonIgnore]
        public bool IsChecked
        {
            get =>
                this.isChecked;
            set
            {
                if (value != this.isChecked)
                {
                    this.isChecked = value;
                    this.NotifyPropertyChanged("IsChecked");
                }
            }
        }

        private bool isExpanded;

        [JsonIgnore]
        public bool IsExpanded
        {
            get =>
                this.isExpanded;
            set
            {
                if (value != this.isExpanded)
                {
                    this.isExpanded = value;
                    this.NotifyPropertyChanged("IsExpanded");
                }
            }
        }

        private bool _isEnableCheckbox = true;

        [JsonIgnore]
        public bool IsEnableCheckbox
        {
            get =>
                this._isEnableCheckbox;
            set
            {
                if (value != this._isEnableCheckbox)
                {
                    this._isEnableCheckbox = value;
                    this.NotifyPropertyChanged("IsEnableCheckbox");
                }
            }
        }
        public int lock_flg { get; set; }

        private string _lockTooltip;
        public string LockTooltip
        {
            get => this._lockTooltip;
            set
            {
                if (value == this._lockTooltip) return;
                this._lockTooltip = value;
                NotifyPropertyChanged("LockTooltip");
            }
        }


        private Brush _isLockForeground = Helpers.HexToSolidColor("#c00");
        public Brush IsLockForeground
        {
            get => this._isLockForeground;
            set
            {
                if (value == this._isLockForeground) return;
                this._isLockForeground = value;
                NotifyPropertyChanged("IsLockForeground");
            }
        }

        private Brush _channelNameForeGround = Helpers.HexToSolidColor("#000000");
        public Brush ChannelNameForeGround
        {
            get => this._channelNameForeGround;
            set
            {
                if (value != this._channelNameForeGround)
                {
                    this._channelNameForeGround = value;
                    NotifyPropertyChanged("ChannelNameForeGround");
                }
            }
        }

        private PackIconMaterialDesignKind _isLockKind = PackIconMaterialDesignKind.Lock;
        public PackIconMaterialDesignKind IsLockKind
        {
            get => this._isLockKind;
            set
            {
                if (value == this._isLockKind) return;
                this._isLockKind = value;
                if (this._isLockKind == PackIconMaterialDesignKind.Lock)
                {
                    IsLockForeground = Helpers.HexToSolidColor("#c00");
                    LockTooltip = "Nhấn để mở khóa";
                }
                else
                {
                    IsLockForeground = Helpers.HexToSolidColor("#069255");
                    LockTooltip = "Nhấn để khóa";
                }
                NotifyPropertyChanged("IsLockKind");
            }
        }

        private bool _isAdmin;
        public bool IsAdmin
        {
            get => this._isAdmin;
            set
            {
                if (value == this._isAdmin) return;
                this._isAdmin = value;
                if (this._isAdmin) IsLockKind = PackIconMaterialDesignKind.LockOpen;
                else IsLockKind = PackIconMaterialDesignKind.Lock;
                NotifyPropertyChanged("IsLock");
            }
        }

        private bool _isLock;
        public bool IsLock
        {
            get => this._isLock;
            set
            {
                if (value == this._isLock) return;
                this._isLock = value;
                NotifyPropertyChanged("IsLock");
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;

        // Methods
        public void NotifyPropertyChanged(string propName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }

        }
        public string getInfor()
        {
            return "Id" + this.Id + "Station id: " + this.StationId + "SN: " + this.Sn + "license_plate: " + this.LicensePlate +"Status" + this.trangthai + "Vi tri Cam: "+this.vitri + "Lastest online" + this.LatestOnlineStr ;
        }
    }

    public class TruckCameraProvinceModel : INotifyPropertyChanged
    {
        public string StationName { get; set; }
        public string StationId { get; set; }
        public int NoCam { get; set; }
        public int NoLicensePlate { get; set; }
        private bool isExpanded;

        [JsonIgnore]
        public bool IsExpanded
        {
            get =>
                this.isExpanded;
            set
            {
                if (value != this.isExpanded)
                {
                    this.isExpanded = value;
                    this.NotifyPropertyChanged("IsExpanded");
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        // Methods
        public void NotifyPropertyChanged(string propName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }

        }

        public ObservableCollection<TruckCameraModel> ListCamera { get; set; }

    }
}
