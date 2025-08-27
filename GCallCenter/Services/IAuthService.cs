using GCallCenter.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Gets an OAuth token using account credentials.
        /// </summary>
        /// <param name="account">The username or account identifier.</param>
        /// <param name="password">The password associated with the account.</param>
        /// <returns>A task that returns the OAuth token response.</returns>
        Task<BaseResponse<OAuthDto>> GetToken(string account, string password);

        /// <summary>
        /// Refreshes the OAuth token using a refresh token.
        /// </summary>
        /// <param name="refreshToken">The refresh token.</param>
        /// <returns>A task that returns the refreshed OAuth token response.</returns>
        Task<BaseResponse<OAuthDto>> RefreshToken(string refreshToken);

        /// <summary>
        /// Requests an OTP challenge for multi-factor authentication.
        /// </summary>
        /// <param name="authModel">The OAuth model containing the current state.</param>
        /// <param name="factorId">The factor identifier for OTP generation.</param>
        /// <param name="payload">Optional payload for the OTP request.</param>
        /// <returns>A task that returns the OTP request response.</returns>
        Task<BaseResponse<UserDto>> RequestOtp(OAuthDto authModel, string factorId, string payload);

        /// <summary>
        /// Confirms an OTP for multi-factor authentication.
        /// </summary>
        /// <param name="authModel">The OAuth model containing the current state.</param>
        /// <param name="passCode">The OTP passcode to verify.</param>
        /// <param name="factorId">The factor identifier associated with the OTP.</param>
        /// <param name="saveDevice">Indicates whether to remember the device for future logins.</param>
        /// <returns>A task that returns the OAuth token response after OTP verification.</returns>
        Task<BaseResponse<OAuthDto>> ConfirmOtp(OAuthDto authModel, string passCode, string factorId, bool saveDevice);
        Task<BaseResponse<UserAuthVersion>> CheckUserAuthVersion(string username);
        Task<BaseResponse<OAuthDto>> CheckQrScanStatus(string factorId, string token, long expiredAt);

        bool IsAuthenticated();
    }
}
