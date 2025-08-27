using System.Threading.Tasks;
using GDevice.Common.BusinessModel;

namespace GDevice.Services
{
    public interface IDvrService
    {
        /// <summary>
        /// Kiểm tra trạng thái dvr theo sn
        /// </summary>
        /// <returns></returns>
        public Task<CheckSn> CheckSn(string sn);

        public Task<BaseResponse<Channel>> ChangeChannelName(string sn, int channelNo, string channelName);
    }
}
