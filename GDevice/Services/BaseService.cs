using System.Linq;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using NetSDKCS;
using RestSharp;
using RestSharp.Serializers.Newtonsoft.Json;
using RestRequest = RestSharp.RestRequest;

namespace GDevice.Services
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
        public async Task<IRestResponse<T>> DoDelete<T>(string path, RestRequest request)
        {
            await CheckExpiredToken();
            AddAuthorizationHeader(request);
            var clientPath = $"{this.BaseUrl}{path}";
            Client = GetClient(clientPath);
            request.Method = Method.DELETE;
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
            if (MainWindow.Instance != null)
            {
               return  await MainWindow.Instance.CheckExpiredToken();
            }

            return false;
        }

        protected virtual void AddAuthorizationHeader(RestRequest request)
        {
            AddDefaultHeader(request);
            request.AddHeader("Authorization", $"Bearer {MainWindow.OAuth.access_token}");
            request.AddHeader("version", MainWindow.AppVersion);
            request.AddHeader("platform", $"{MainWindow.Platform}");
        }

        protected void AddDefaultHeader(RestRequest request)
        {
            request.AddHeader("User-Agent", App.UserAgent);
        }

        public BaseResponse<T> GetDefaultResponse<T>()
        {
            return new BaseResponse<T> { Success = false};
        }

        public string GenerateCurlFromRestRequest(RestRequest request, string baseUrl)
        {
            var curl = $"curl -X {request.Method} \"{baseUrl}{request.Resource}\"";

            // Thêm headers
            foreach (var header in request.Parameters.Where(p => p.Type == ParameterType.HttpHeader))
            {
                curl += $" -H \"{header.Name}: {header.Value}\"";
            }

            // Thêm body nếu có
            var bodyParameter = request.Parameters.FirstOrDefault(p => p.Type == ParameterType.RequestBody);
            if (bodyParameter != null)
            {
                curl += $" -d '{bodyParameter.Value}'";
            }

            return curl;
        }

    }
}
