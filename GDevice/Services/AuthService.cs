using GDevice.Common.BusinessModel;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Services
{
    public class AuthService : BaseService, IAuthService
    {
        public AuthService() : base(App.MyEnv["AuthBaseUrl"], "api/v1")
        {
        }


        protected override void AddAuthorizationHeader(RestRequest request)
        {
            AddDefaultHeader(request);
            request.AddHeader("gAppID", App.DeviceId);
            request.AddHeader("isMobileApp", "1");
            request.AddHeader("appType", "App-Desktop");
            request.AddHeader("Appversion", App.AppVersion);
        }
        public override async Task<IRestResponse<T>> DoPost<T>(string path, RestRequest request)
        {
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            return await Client.ExecutePostAsync<T>(request);
        }



        public async Task<BaseResponse<OAuthModel>> GetToken(string account, string password)
        {
            var payload = new Dictionary<string, string>
                {
                    { "grant_type", "password" },
                    { "client_id", App.MyEnv["ClientId"] },
                    { "scope", "offline_access openid inter:read inter:write" },
                    { "username", account },
                    { "password", password }
                };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes("01F32NNR1DH43GK7PYH89514AH"))}");
            const string path = "oauth2/token";
            var body = JsonConvert.SerializeObject(payload);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<BaseResponse<OAuthModel>>(path, request);
            return result.Data;
        }

        public async Task<BaseResponse<OAuthModel>> RefreshToken(string refreshToken)
        {
            var payload = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", App.MyEnv["ClientId"]},
                    { "scope", "offline_access openid offline_access openid inter:read inter:write" },
                    { "refresh_token", refreshToken },
                    { "redirect_uri", "http://localhost:3000/oauth/callback" }
                };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes("01F32NNR1DH43GK7PYH89514AH:eqL4W5648Pv3KSHvXwBTewLBhL8tHR5j"))}");
            const string path = "oauth2/token";
            var body = JsonConvert.SerializeObject(payload);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<BaseResponse<OAuthModel>>(path, request);
            return result.Data;
        }

        public async Task<BaseResponse<UserAuthVersion>> CheckUserAuthVersion(string username)
        {
            var request = new RestRequest(Method.GET);
            const string path = "check-user-auth-ver";
            request.AddQueryParameter("username", username);
            request.AddQueryParameter("client_id", App.MyEnv["ClientId"]);
            var response = await this.DoGet<BaseResponse<UserAuthVersion>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<UserModel>> RequestOtp(OAuthModel authModel, string factorId, string payload)
        {
            var request = new RestRequest(Method.POST);
            string path = "authn/factors/"+ factorId + "/challenge";
            var body = JsonConvert.SerializeObject(new { token = authModel.state.token });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<BaseResponse<UserModel>>(path, request);
            return result.Data;
        }

        public async Task<BaseResponse<OAuthModel>> ConfirmOtp(OAuthModel authModel, string passCode, string factorId, bool saveDevice)
        {
            var request = new RestRequest(Method.POST);
            string path = $"authn/factors/{factorId}/verify";
            
            string body = JsonConvert.SerializeObject(new { authModel.state.token, passcode = passCode, remember = saveDevice });

            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<BaseResponse<OAuthModel>>(path, request);
            return result.Data;
        }

        public async Task<BaseResponse<OAuthModel>> CheckQrScanStatus(string factorId, string token, long expiredAt)
        {
            var request = new RestRequest(Method.POST);
            string path = $"authn/secondary-device/{factorId}/complete";

            string body = JsonConvert.SerializeObject(new { token });

            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<BaseResponse<OAuthModel>>(path, request);
            return result.Data;
        }
    }
}
