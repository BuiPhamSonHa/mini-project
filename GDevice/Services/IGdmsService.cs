using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using RestSharp;

namespace GDevice.Services
{
    public interface IGdmsService
    {
        /// <summary>
        /// Report station incident
        /// </summary>
        /// <param name="incidentDto">Thông tin incident kho</param>
        /// <returns></returns>
        public Task<BaseResponse<bool>> ReportStationIncident(IncidentStationDto incidentDto);

        /// <summary>
        /// Report station incident
        /// </summary>
        /// <param name="incidentDto">Thông tin incident xe tải</param>
        /// <returns></returns>
        public Task<BaseResponse<bool>> ReportTruckIncident(IncidentTruckDto incidentDto);

    }
}
