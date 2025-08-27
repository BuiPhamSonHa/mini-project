using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GCallCenter.Dto;

namespace GCallCenter.Services
{
    public class AuthService : BaseService, IAuthService
    {
        public AuthService() : base(App.MyEnv["AuthBaseUrl"], "api/v1")
        {

        }

        protected override void AddAuthorizationHeader(RestRequest request)
        {
            request.AddHeader("User-Agent", App.UserAgent.Replace("GCallCenter" , "GDevice"));
            request.AddHeader("gAppID", App.DeviceId);
            request.AddHeader("isMobileApp", "1");
            request.AddHeader("appType", "App-Desktop");
            request.AddHeader("Appversion", App.AppVersion);
        }

        public override async Task<BaseResponse<T>> DoPost<T>(string path, RestRequest request)
        {
            AddAuthorizationHeader(request);
            return await Client.PostAsync<BaseResponse<T>>(request);
        }

        public async Task<BaseResponse<OAuthDto>> GetToken(string account, string password)
        {
            var payload = new Dictionary<string, string>
                {
                    { "grant_type", "password" },
                    { "client_id", App.GetEnv("ClientId") },
                    { "scope", "offline_access openid inter:read inter:write" },
                    { "username", account },
                    { "password", password }
                };
            const string path = "oauth2/token";
            var request = new RestRequest(path,Method.Post);
            request.AddHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes(App.GetEnv("ClientId")))}");
            var body = JsonConvert.SerializeObject(payload);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<OAuthDto>(path, request);
            return result;
        }

        public async Task<BaseResponse<OAuthDto>> RefreshToken(string refreshToken)
        {
            var payload = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", App.GetEnv("ClientId")},
                    { "scope", "offline_access openid offline_access openid inter:read inter:write" },
                    { "refresh_token", refreshToken },
                    { "redirect_uri", "http://localhost:3000/oauth/callback" }
                };
            const string path = "oauth2/token";
            var request = new RestRequest(path, Method.Post);
            request.AddHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes($"{App.GetEnv("ClientId")}:{App.GetEnv("ClientKey")}"))}");
            var body = JsonConvert.SerializeObject(payload);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<OAuthDto>(path, request);
            return result;
        }

        public async Task<BaseResponse<UserAuthVersion>> CheckUserAuthVersion(string username)
        {
            const string path = "check-user-auth-ver";
            var request = new RestRequest(path , Method.Get);
            request.AddQueryParameter("username", username);
            request.AddQueryParameter("client_id", App.MyEnv["ClientId"]);
            var response = await this.DoGet<BaseResponse<UserAuthVersion>>(path, request);
            return response.Data;
        }

        public async Task<BaseResponse<UserDto>> RequestOtp(OAuthDto authModel, string factorId, string payload)
        {
            string path = "authn/factors/" + factorId + "/challenge";
            var request = new RestRequest(path, Method.Post);
            var body = JsonConvert.SerializeObject(new { token = authModel.State.Token });
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<UserDto>(path, request);
            return result;
        }

        public async Task<BaseResponse<OAuthDto>> ConfirmOtp(OAuthDto authModel, string passCode, string factorId, bool saveDevice)
        {
            string path = $"authn/factors/{factorId}/verify";
            var request = new RestRequest(path, Method.Post);

            string body = JsonConvert.SerializeObject(new { authModel.State.Token, passcode = passCode, remember = saveDevice });
            request.AddHeader("uniqDevice", App.DeviceId);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<OAuthDto>(path, request);
            return result;
        }

        public async Task<BaseResponse<OAuthDto>> CheckQrScanStatus(string factorId, string token, long expiredAt)
        {
            string path = $"authn/secondary-device/{factorId}/complete";
            var request = new RestRequest(path , Method.Post);

            string body = JsonConvert.SerializeObject(new { token });

            request.AddParameter("application/json", body, ParameterType.RequestBody);
            var result = await this.DoPost<OAuthDto>(path, request);
            return result;
        }

        public bool IsAuthenticated()
        {
            throw new NotImplementedException();
        }
    }
}
