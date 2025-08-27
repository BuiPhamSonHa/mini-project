using GCallCenter.Dto;
using Org.BouncyCastle.Asn1.Ocsp;
using RestSharp;
using RestSharp.Serializers.NewtonsoftJson;

namespace GCallCenter.Services
{
    public class BaseService
    {
        private readonly string _baseUrl;
        protected readonly RestClient Client;

        public BaseService(string baseUrl, string endPoint)
        {
            _baseUrl = !string.IsNullOrEmpty(endPoint) ? $"{baseUrl}{endPoint}/" : baseUrl;
            Client = GetClient(_baseUrl);
        }

        public async Task<BaseResponse<T>> DoGet<T>(string path, RestRequest request)
        {
            AddAuthorizationHeader(request);
            var a=  await Client.ExecuteAsync<BaseResponse<T>>(request);
            var b = GenerateCurlFromRestRequest(request, _baseUrl);
            return await Client.GetAsync<BaseResponse<T>>(request);
        }

        public virtual async Task<BaseResponse<T>> DoPost<T>(string path, RestRequest request)
        {
            AddAuthorizationHeader(request);
            return await Client.PostAsync<BaseResponse<T>>(request);
        }

        public async Task<RestResponse<T>> DoPut<T>(string path, RestRequest request)
        {
            request.Method = Method.Put;
            return await Client.ExecuteAsync<T>(request);
        }

        public async Task<RestResponse<T>> DoDelete<T>(string path, RestRequest request)
        {
            var clientPath = $"{this._baseUrl}{path}";
            request.Method = Method.Delete;
            return await Client.ExecuteAsync<T>(request);
        }

        protected virtual void AddAuthorizationHeader(RestRequest request)
        {
            var auth = App.GetAuth();
            if (auth == null) return;
            request.AddHeader("Authorization", $"Bearer {auth.AccessToken}");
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

        protected RestClient GetClient(string path)
        {
            var options = new RestClientOptions(path)
            {
                Timeout = TimeSpan.FromSeconds(60),
                UserAgent = App.UserAgent,
            };
            var client = new RestClient(options, headers =>
            {
                headers.Add("User-Agent", App.UserAgent);
                headers.Add("version", App.AppVersion);
                headers.Add("platform", App.Platform);
                headers.Add("uniqDevice", App.DeviceId);
                var auth = App.GetAuth();
            }, config =>
            {
                config.UseSerializer(() => new JsonNetSerializer());
            });
            return client;
        }


        public BaseResponse<T> GetDefaultResponse<T>()
        {
            return new BaseResponse<T> { Success = false };
        }
    }
}
