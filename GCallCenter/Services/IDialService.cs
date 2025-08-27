using GCallCenter.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Services
{
    public interface IDialService
    {
        List<ContactDto> GetDialHistories();
        void SaveDialHistories(List<ContactDto> dials);
        public Task<BaseResponse<AppSettingKey>> CheckAppVersion();
        public Task<BaseResponse<CallAuthDto>> GetCallAccount(string source, string user);
    }
}
