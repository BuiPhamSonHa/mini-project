using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media;
using GDevice.Common.Dto;
using GDevice.Common.Utils;
using MahApps.Metro.IconPacks;

namespace GDevice.Common.UIModel
{
    public class StationModel : INotifyPropertyChanged
    {
        public string station_id { get; set; }
        public string station_name { get; set; }
        public List<ChannelModel> Channels { get; set; }
        public List<DvrModel> Dvrs { get; set; }
        public List<TruckCameraModel> TruckCameras { get; set; }
        private bool _isExpanded;
        public bool IsExpanded
        {
            get => this._isExpanded;
            set
            {
                if (value != this._isExpanded)
                {
                    this._isExpanded = value; 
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

        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class StationTreeModel : INotifyPropertyChanged
    {
        private string _stationId;
        public string StationId
        {
            get => this._stationId;
            set
            {
                if (value == this._stationId) return;
                this._stationId = value;
                NotifyPropertyChanged("StationId");
            }
        }

        private string _stationName;
        public string StationName
        {
            get => this._stationName;
            set
            {
                if (value == this._stationName) return;
                this._stationName = value;
                NotifyPropertyChanged("StationName");
            }
        }

        private ObservableCollectionEx<DvrTreeModel> _dvrs;
        public ObservableCollectionEx<DvrTreeModel> Dvrs
        {
            get => this._dvrs;
            set
            {
                if (value == this._dvrs) return;
                this._dvrs = value;
                NotifyPropertyChanged("Dvrs");
            }
        }


        private int _noOfDvr;
        public int NoOfDvr
        {
            get => this._noOfDvr;
            set
            {
                if (value == this._noOfDvr) return;
                this._noOfDvr = value;
                NotifyPropertyChanged("NoOfDvr");
            }
        }

        private bool _isExpanded;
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

        public StationDto Tag { get; set; }
        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
