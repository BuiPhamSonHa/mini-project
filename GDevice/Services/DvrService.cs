using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using Newtonsoft.Json;
using RestSharp;

namespace GDevice.Services
{
    public class DvrService : BaseService, IDvrService
    {
        public DvrService() : base(App.MyEnv["BaseDvrUrl"],"")
        {
            
        }

        // protected override void AddAuthorizationHeader(RestRequest request)
        // {
        //     AddDefaultHeader(request);
        //     request.AddHeader("Content-Type", "application/json");
        //     request.AddHeader("x-access-token", "krxiDww7rw7Do0dZzMvU56gCQC1mrEHK");
        //     request.AddHeader("version", MainWindow.AppVersion);
        //     request.AddHeader("platform", $"{MainWindow.Platform}");
        // }

        public async Task<CheckSn> CheckSn(string sn)
        {
            var request = new RestRequest(Method.GET);
            string path = $"camera/check?sn={sn}";
            var response = await this.DoGet<CheckSn>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<Channel>> ChangeChannelName(string sn, int channelNo, string channelName)
        {
            var request = new RestRequest(Method.PUT);
            string path = $"sn/{sn}/channels/{channelNo}/rename";
            var body = JsonConvert.SerializeObject(new
            {
                channel_name = channelName
            });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var response = await this.DoPut<BaseResponse<Channel>>(path, request);
            return response.Data;
        }
    }
}
