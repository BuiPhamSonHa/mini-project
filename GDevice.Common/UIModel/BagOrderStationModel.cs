using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class BagOrderStationModel : INotifyPropertyChanged
    {
        [JsonProperty("station_id")]
        public int StationId { get; set; }
        [JsonProperty("station_name")]
        public string StationName { get; set; }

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
        [JsonProperty("bag_logs")]
        public ObservableCollection<BagOrderPackageModel> Orders { get; set; }
        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;

        public BagOrderStationModel GetClone()
        {
            return new BagOrderStationModel
            {
                StationId = this.StationId,
                StationName = this.StationName,
            };
        }
    }
}
