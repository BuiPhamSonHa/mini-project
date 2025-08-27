using GDevice.Common.UIModel;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Windows;
using GDevice.Common.Dto;
using static GDevice.Common.Utils.Constants;

namespace GDevice.Component
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class AddTagTruckIncident
    {
        private TruckCameraModel _truckCameraModel { get; set; }

        public AddTagTruckIncident(TruckCameraModel truckCameraModel)
        {
            InitializeComponent();
        }

        public void SetDataSource(TruckCameraModel truckCameraModel)
        {
            _truckCameraModel = truckCameraModel;
            Dispatcher.Invoke(() =>
            {
                PlateTxt.Text = truckCameraModel.LicensePlate;
                CamTxt.Text = truckCameraModel.CameraName;
            });
        }

        private void SendIncidentClick_Click(object sender, RoutedEventArgs e)
        {
            CreateIncidentDto createIncidentDto = new CreateIncidentDto
            {
                deviceType = DeviceType.CAMERA_TRUCK,
                stationId = Convert.ToInt64(Convert.ToDecimal(_truckCameraModel.StationId)),
                deviceId = _truckCameraModel.Id,
                description = Incident.Text,
                proofs = null
            };
        }
    }
}
