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
    public class GreenBoxModel : INotifyPropertyChanged
    {
        [JsonProperty("pkg_order")]
        public string PackageOrderId { get; set; }
        [JsonProperty("created_username")]
        public string CreatedUsername { get; set; }
        [JsonProperty("created")]
        public DateTime Created { get; set; }
        [JsonProperty("desc")]
        public string Description { get; set; }

        [JsonProperty("route_info")]
        public string RouteInfo { get; set; }

        public string DisplayLabel { get; set; }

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
        [JsonProperty("videos")]
        public ObservableCollection<OrderVideoModel> Videos { get; set; }
        [JsonIgnore]
        public GreenBoxStationModel Parent { get; set; }

        public void NotifyPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        [field: NonSerializedAttribute]
        public event PropertyChangedEventHandler PropertyChanged;
        public GreenBoxModel GetClone()
        {
            return new GreenBoxModel
            {
                PackageOrderId = this.PackageOrderId,
                CreatedUsername = this.CreatedUsername,
                Created = this.Created,
                Description = this.Description,
                Parent = this.Parent.GetClone(),
            };
        }
    }
}
