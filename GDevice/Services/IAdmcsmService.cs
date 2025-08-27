using System.Threading.Tasks;
using GDevice.Common.BusinessModel;

namespace GDevice.Services
{
    public interface IAdmcsmService
    {
        /// <summary>
        /// Kiểm tra user có nằm trong group hay không
        /// </summary>
        /// <param name="groupName">Tên group</param>
        /// <returns></returns>
        public Task<BaseResponse<bool>> CheckUserInGroup(string groupName);
        /// <summary>
        /// Kiểm tra user có phải là admin hay không
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<bool>> CheckUserIsAdministration();
        /// <summary>
        /// Kiểm tra user có phải là thanh tra hay không
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<bool>> CheckUserIsInspector();
    }
}
