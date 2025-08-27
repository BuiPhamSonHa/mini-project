using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.UIModel
{
    [Serializable]
    public class AreaModel : INotifyPropertyChanged
    {
        [JsonProperty("id")]
        public string AreaId { get; set; }
        [JsonProperty("name")]
        public string AreaName { get; set; }
        public void NotifyPropertyChanged(string propName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
