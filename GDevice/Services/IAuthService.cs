using GDevice.Common.BusinessModel;
using System.Threading.Tasks;

namespace GDevice.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Lấy token từ MyId
        /// </summary>
        /// <param name="account"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// 
        public Task<BaseResponse<OAuthModel>> GetToken(string account, string password);

        /// <summary>
        /// Refresh Token
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="refreshToken"></param>
        /// <returns></returns>
        /// 
        public Task<BaseResponse<OAuthModel>> RefreshToken(string refreshToken);
        public Task<BaseResponse<UserAuthVersion>> CheckUserAuthVersion(string username);
        public Task<BaseResponse<UserModel>> RequestOtp(OAuthModel authModel, string factorId, string payload);
        public Task<BaseResponse<OAuthModel>> ConfirmOtp(OAuthModel authModel, string passCode, string factorId, bool SaveDevice);

        public Task<BaseResponse<OAuthModel>> CheckQrScanStatus(string factorId, string token, long expiredAt);
    }
}
