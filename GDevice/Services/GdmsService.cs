using System.Collections.Generic;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using GDevice.Common.Dto;
using Newtonsoft.Json;
using RestSharp;

namespace GDevice.Services
{
    public class GdmsService : BaseService, IGdmsService
    {
        

        public GdmsService() : base(App.MyEnv["BaseUrl"], "gdms/v1")
        {
        }

        public async Task<BaseResponse<bool>> ReportStationIncident(IncidentStationDto incidentDto)
        {
            var request = new RestRequest(Method.POST);
            const string path = "incident";
            var body = JsonConvert.SerializeObject(incidentDto);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<bool>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<bool>> ReportTruckIncident(IncidentTruckDto incidentDto)
        {
            var request = new RestRequest(Method.POST);
            const string path = "incident";
            var body = JsonConvert.SerializeObject(incidentDto);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPost<BaseResponse<bool>>(path, request);
            return response.Data;
        }
    }
}
