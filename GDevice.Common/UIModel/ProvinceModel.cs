using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDevice.Common.Utils;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class ProvinceModel : INotifyPropertyChanged
    {
        public string ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public string Region { get; set; }
        public List<StationModel> Stations { get; set; }
        public int NoOfStation { get; set; }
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
        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class ProvinceTreeModel : INotifyPropertyChanged
    {
        public string ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public string Region { get; set; }
        private ObservableCollectionEx<StationTreeModel> _stations;

        public ObservableCollectionEx<StationTreeModel> Stations
        {
            get => _stations;
            set
            {
                if (value == _stations) return;
                _stations = value;
                NotifyPropertyChanged("Stations");
            }
        }

        public int NoOfStation { get; set; }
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
        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
