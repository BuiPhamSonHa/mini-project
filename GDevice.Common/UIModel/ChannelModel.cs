using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using GDevice.Common.Dto;
using GDevice.Common.Utils;
using MahApps.Metro.IconPacks;
using System.Windows.Media;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class ChannelModel : INotifyPropertyChanged
    {
        [JsonProperty("_id")]
        public string Id { get; set; }
        [JsonProperty("dvr_id")]
        public string Dvr_Id { get; set; }

        private string _channel_Name;
        [JsonProperty("channel_name")]
        public string Channel_Name {
            get { return this._channel_Name; }
            set
            {
                if (value != this._channel_Name)
                {
                    this._channel_Name = value;
                    NotifyPropertyChanged("Channel_Name");
                }
            }
        }
        [JsonProperty("channel_no")]
        public int Channel_No { get; set; }
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("lastest_online")]
        public string LastestOnline { get; set; }
        [JsonProperty("channel_types")]
        public List<int> ChannelTypes { get; set; } = new List<int>();

        public int IsOverview { get; set; }
        public int IsAccounting { get; set; }

        public string CameraStatus { get; set; }

        public string Description { get; set; }
        public string Sn { get; set; }
        public int LockFlag { get; set; }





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

        private ObservableCollection<DvrContextMenuModel> _dvrContextMenuDataSource = new ObservableCollection<DvrContextMenuModel>();
        public ObservableCollection<DvrContextMenuModel> DvrContextMenuDataSource
        {
            get { return _dvrContextMenuDataSource; }
            set
            {
                if (_dvrContextMenuDataSource != value)
                {
                    _dvrContextMenuDataSource = value;
                    NotifyPropertyChanged("DvrContextMenuDataSource");
                }
            }
        }

        public DvrModel Parent { get; set; }
        private bool isExpanded;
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
        private string liveStatus = "#b5b5c3";
        public string LiveStatus
        {
            get { return this.liveStatus; }
            set
            {
                if (value != this.liveStatus)
                {
                    this.liveStatus = value;
                    NotifyPropertyChanged("LiveStatus");
                }
            }
        }
        private bool isChecked = false;
        public bool IsChecked
        {
            get { return this.isChecked; }
            set
            {
                if (value != this.isChecked)
                {
                    this.isChecked = value;
                    NotifyPropertyChanged("IsChecked");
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

        private bool _isTabStop = true;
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

        [JsonProperty("admin_checked")]
        public AdminChecked AdminChecked { get; set; }

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        [field:NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
    }


    public class AdminChecked
    {
        public int Passed { get; set; }
        public int Tagged { get; set; }
    }

    public class ChannelTreeModel : INotifyPropertyChanged
    {

        private StationAreaTagChannelDto _stationAreaTagChannelDto;
        public StationAreaTagChannelDto StationAreaTagChannelDto
        {
            get => this._stationAreaTagChannelDto;
            set
            {
                if (value == this._stationAreaTagChannelDto) return;
                this._stationAreaTagChannelDto = value;
                NotifyPropertyChanged("StationAreaTagChannelDto");
            }
        }
        public string ChannelId { get; set; }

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
        private string _channelName;

        public string ChannelName
        {
            get => this._channelName;
            set
            {
                if (value != this._channelName)
                {
                    this._channelName = value;
                    NotifyPropertyChanged("ChannelName");
                }
            }
        }
        public int ChannelNo { get; set; }
        public int Status { get; set; }
        public string LastestOnline { get; set; }

        private bool _isAdmin;
        /// <summary>
        /// Camera hành chính
        /// </summary>
        public bool IsAdmin
        {
            get => this._isAdmin;
            set
            {
                if (value != this._isAdmin)
                {
                    this._isAdmin = value;
                    NotifyPropertyChanged("IsAdmin");
                }
            }
        }

        private bool _isInspector;
        /// <summary>
        /// Camera thanh tra
        /// </summary>
        public bool IsInspector
        {
            get => this._isInspector;
            set
            {
                if (value != this._isInspector)
                {
                    this._isInspector = value;
                    NotifyPropertyChanged("IsInspector");
                }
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

        public string CameraStatus { get; set; }

        public string Description { get; set; }
        public string Sn { get; set; }

        private string _liveStatus = "#b5b5c3";
        public string LiveStatus
        {
            get => this._liveStatus;
            set
            {
                if (value != this._liveStatus)
                {
                    this._liveStatus = value;
                    NotifyPropertyChanged("LiveStatus");
                }
            }
        }



        private bool _isChecked = false;
        public bool IsChecked
        {
            get => this._isChecked;
            set
            {
                if (value != this._isChecked)
                {
                    this._isChecked = value;
                    NotifyPropertyChanged("IsChecked");
                }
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

        public ChannelDto Tag { get; set; }
        public DvrTreeModel Dvr { get; set; }

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
    }
}
