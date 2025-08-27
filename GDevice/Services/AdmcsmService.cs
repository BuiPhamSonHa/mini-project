using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using RestSharp;

namespace GDevice.Services
{
    public class AdmcsmService : BaseService, IAdmcsmService
    {
        public async Task<BaseResponse<bool>> CheckUserInGroup(string groupName)
        {
            var request = new RestRequest(Method.GET);
            const string path = "group/check-user-in-group";
            request.AddQueryParameter("group_name", groupName);
            var response = await this.DoGet<BaseResponse<bool>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<bool>> CheckUserIsAdministration()
        {
            var request = new RestRequest(Method.GET);
            const string path = "group/check-user-administration";
            var response = await DoGet<BaseResponse<bool>>(path, request);
            return response.Data;
        }
        public async Task<BaseResponse<bool>> CheckUserIsInspector()
        {
            var request = new RestRequest(Method.GET);
            const string path = "group/check-user-inspector";
            var response = await DoGet<BaseResponse<bool>>(path, request);
            return response.Data;
        }

        public AdmcsmService() : base(App.MyEnv["BaseUrl"], "admcsm")
        {
        }
    }
}
