using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GDevice.Common.Utils.Constants;

namespace GDevice.Common.Dto
{
    [Serializable]
    public class CreateIncidentDto : INotifyPropertyChanged
    {
        public DeviceType deviceType { get; set; }
        public string deviceId { get; set; }
        public long stationId { get; set; }
        public string description { get; set; }
        public List<string> proofs { get; set; }

        event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }
    }
}
