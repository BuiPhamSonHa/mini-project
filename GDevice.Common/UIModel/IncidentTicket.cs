using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GDevice.Common.Utils.Constants;

namespace GDevice.Common.UIModel
{
    public class IncidentTicket : INotifyPropertyChanged
    {
        public string id { get; set; }
        public string deviceId { get; set; }
        public DeviceType deviceType { get; set; }
        public long stationId { get; set; }
        public int status { get; set; }
        public string description { get; set; }
        public List<string> proofs { get; set; }
        public TruckTrackerExtendData truckTrackerCameraExtendData { get; set; }
        public int priorityLevel { get; set; }
        public string errorCode { get; set; }
        public string errorName { get; set; }
        public string createdUsername { get; set; }
        public string receivedUsername { get; set; }
        public string processUsername { get; set; }
        public string closeUsername { get; set; }
        public DateTime createdDate { get; set; }
        public List<TicketLog> ticketLogs { get; set; }
        public List<StationManagerInfo> stationManagerInfos { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
    public class TruckTrackerExtendData
    {
        public string licensePlate { get; set; }
        public string cameraType { get; set; }
        public string cameraStatus { get; set; }
        public string sn { get; set; }
    }
    public class TicketLog
    {
        public string createdUsername { get; set; }
        public UpdateAction action { get; set; }
        public string note { get; set; }
        public int status { get; set; }
        public DateTime etc { get; set; }
        public int priorityLevel { get; set; }
        public string errorCode { get; set; }
        public string errorName { get; set; }
        public string description { get; set; }
        public DateTime updatedDate { get; set; }
    }
    public class StationManagerInfo
    {
        private string username;

        private string fullname;

    }
}
