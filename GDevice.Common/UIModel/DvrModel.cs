using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using GDevice.Common.Dto;
using GDevice.Common.Utils;
using MahApps.Metro.IconPacks;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class DvrModel : INotifyPropertyChanged
    {
        public string key { get; set; }
        public string _id { get; set; }
        public string dvr_name { get; set; }
        public string dvr_no { get; set; }
        public string _dvrNameDisplay { get; set; }
        public string DvrNameDisplay
        {
            get { return this._dvrNameDisplay; }
            set
            {
                if (value != this._dvrNameDisplay)
                {
                    this._dvrNameDisplay = value;
                    NotifyPropertyChanged(nameof(DvrNameDisplay));
                }
            }
        }
        public string username { get; set; }
        public int? public_port_rtsp { get; set; }
        public int? public_port_tcp { get; set; }
        public int? public_port_http { get; set; }
        public int? local_port_http { get; set; }
        public int? local_port_tcp { get; set; }
        public int? no_of_channel { get; set; }
        public int? station_id { get; set; }
        public string public_ip { get; set; }
        public string local_ip { get; set; }
        public string station_name { get; set; }
        public string password { get; set; }
        public string real_password { get; set; }
        public int status { get; set; }
        public int lock_flg { get; set; }
        public string sn { get; set; }
        public DateTime? latest_online { get; set; }
        public DateTime? earliest_storage_date { get; set; }
        public List<ChannelModel> Channels { get; set; }

        private bool isExpanded = false;
        public bool IsExpanded
        {
            get { return this.isExpanded; }
            set
            {
                if (value != this.isExpanded)
                {
                    this.isExpanded = value;
                    NotifyPropertyChanged("IsExpanded");
                }
            }
        }
        private bool _isTabStop = false;
        /// <summary>
        /// Camera thanh tra
        /// </summary>
        public bool IsTabStop
        {
            get => this._isTabStop;
            set
            {
                if (value != this._isTabStop)
                {
                    this._isTabStop = value;
                    NotifyPropertyChanged("IsTabStop");
                }
            }
        }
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

        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }
        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class DvrTreeModel : INotifyPropertyChanged
    {
        public ObservableCollectionEx<ChannelTreeModel> Channels { get; set; }

        private string _dvrId;
        public string DvrId
        {
            get => this._dvrId;
            set
            {
                if (value == this._dvrId) return;
                this._dvrId = value;
                NotifyPropertyChanged("DvrId");
            }
        }

        private string _dvrName;
        public string DvrName
        {
            get => this._dvrName;
            set
            {
                if (value == this._dvrName) return;
                this._dvrName = value;
                NotifyPropertyChanged("DvrName");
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

        private string _status;
        public string Status
        {
            get => this._status;
            set
            {
                if (value == this._status) return;
                this._status = value;
                NotifyPropertyChanged("Status");
            }
        }

        private bool _isExpanded = false;
        public bool IsExpanded
        {
            get => this._isExpanded;
            set
            {
                if (value == this._isExpanded) return;
                this._isExpanded = value;
                NotifyPropertyChanged("IsExpanded");
            }
        }

        private bool _isVisible = true;
        public bool IsVisible
        {
            get => this._isVisible;
            set
            {
                if (value != this._isVisible)
                {
                    this._isVisible = value;
                    NotifyPropertyChanged("IsVisible");
                }
            }
        }

        private int _noOfChannel;
        public int NoOfChannel
        {
            get => this._noOfChannel;
            set
            {
                if (value == this._noOfChannel) return;
                this._noOfChannel = value;
                NotifyPropertyChanged("NoOfChannel");
            }
        }

        private bool _isTabStop;
        /// <summary>
        /// Camera thanh tra
        /// </summary>
        public bool IsTabStop
        {
            get => this._isTabStop;
            set
            {
                if (value != this._isTabStop)
                {
                    this._isTabStop = value;
                    NotifyPropertyChanged("IsTabStop");
                }
            }
        }
        private bool _isEnable = true;
        public bool IsEnable
        {
            get => this._isEnable;
            set
            {
                if (value != this._isEnable)
                {
                    this._isEnable = value;
                    NotifyPropertyChanged("IsEnable");
                }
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
        public DvrDto Tag { get; set; }

        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }
        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
