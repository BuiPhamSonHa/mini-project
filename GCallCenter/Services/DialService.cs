using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GCallCenter.Dto;

namespace GCallCenter.Services
{
    public class DialService : BaseService, IDialService
    {
        private const string _historyFilePath = "dial_history.json";
        public DialService() : base(App.MyEnv["BaseUrl"], "/smsc")
        {

        }

        public List<ContactDto> GetDialHistories()
        {
            if (File.Exists(_historyFilePath) == false) return new List<ContactDto>();
            var fileContent = File.ReadAllText(_historyFilePath);
            if(string.IsNullOrEmpty(fileContent)) return new List<ContactDto>();
            return JsonConvert.DeserializeObject<List<ContactDto>>(fileContent);
        }

        public void SaveDialHistories(List<ContactDto> dials)
        {
            var fileContent = JsonConvert.SerializeObject(dials);
            File.WriteAllText(_historyFilePath, fileContent);
        }

        public async Task<BaseResponse<AppSettingKey>> CheckAppVersion()
        {
            var request = new RestRequest("config", Method.Get);
            request.AddQueryParameter("key", "APP_CALLCENTER_RELEASE");
            return await this.DoGet<AppSettingKey>("config", request);
        }

        public async Task<BaseResponse<CallAuthDto>> GetCallAccount(string source, string user)
        {
            var request = new RestRequest("call/app/auth", Method.Get);
            request.AddQueryParameter("source", source);
            var data = await this.DoGet<CallAuthDto>("call/app/auth", request);
            return data;
        }
    }
}
