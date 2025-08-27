using System.Collections.Generic;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using RestSharp;

namespace GDevice.Services
{
    public class TrackerService : BaseService, ITrackerService
    {
        public TrackerService() : base(App.MyEnv["BaseUrl"] , "tracker")
        {
            
        }

        public async Task<BaseResponse<List<string>>> GetListLicensePlate()
        {
            var request = new RestRequest(Method.GET);
            const string path = "truck-management/trucks/license-plates";
            var response = await this.DoGet<BaseResponse<List<string>>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<List<TruckStation>>> GetStations()
        {
            var request = new RestRequest(Method.GET);
            const string path = "stations";
            var response = await this.DoGet<BaseResponse<List<TruckStation>>>(path, request);
            return response.Data;
        }
    }
}
