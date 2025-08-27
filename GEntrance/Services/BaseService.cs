using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using RestSharp;
using RestSharp.Serializers.Newtonsoft.Json;
using RestRequest = RestSharp.RestRequest;

namespace GEntrance.Services
{
    public class BaseService
    {
        protected readonly string BaseUrl;
        protected RestClient Client;

        public BaseService(string baseUrl, string endPoint)
        {
            if (string.IsNullOrEmpty(endPoint) == false)
            {
                BaseUrl = $"{baseUrl}{endPoint}/";
            }
            else
            {
                BaseUrl = baseUrl;
            }
            Client = new RestClient(BaseUrl);
            Client.AddHandler("application/json", () => new NewtonsoftJsonSerializer());
        }

        public async Task<IRestResponse<T>> DoGet<T>(string path, RestRequest request)
        {
            await CheckExpiredToken();
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            return await Client.ExecuteGetAsync<T>(request);
        }

        public virtual async Task<IRestResponse<T>> DoPost<T>(string path, RestRequest request)
        {
            await CheckExpiredToken();
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            return await Client.ExecutePostAsync<T>(request);
        }

        public async Task<IRestResponse<T>> DoPut<T>(string path, RestRequest request)
        {
            await CheckExpiredToken();
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            request.Method = Method.PUT;
            return await Client.ExecuteAsync<T>(request);
        }

        protected RestClient GetClient(string path)
        {
            var client = new RestClient(path)
            {
                Timeout = -1,
                UserAgent = App.UserAgent

            };
            client.AddHandler("application/json", () => new NewtonsoftJsonSerializer());
            return client;
        }

        private async Task<bool> CheckExpiredToken()
        {
            // if (MainWindow.Instance != null)
            // {
            //    return  await MainWindow.Instance.CheckExpiredToken();
            // }

            return false;
        }

        protected virtual void AddAuthorizationHeader(RestRequest request)
        {
            AddDefaultHeader(request);
            request.AddHeader("Authorization", $"Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJHQkFSUklFUiIsInJvbGVzIjpbIlJPTEVfVVNFUiJdLCJpc3MiOiIvYXBpL2xvZ2luIn0.2OviYd6fMRnCOnyHru3-pv_v86JlTGvwyu_leVywGD8");
            // request.AddHeader("version", App.AppVersion);
            // request.AddHeader("platform", $"{App.Platform}");
        }

        protected void AddDefaultHeader(RestRequest request)
        {
            request.AddHeader("User-Agent", App.UserAgent);
        }

        public BaseResponse<T> GetDefaultResponse<T>()
        {
            return new BaseResponse<T> { Success = false};
        }
    }
}
