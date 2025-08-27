using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;
using GEntrance.Dto;

namespace GEntrance.Services
{
    public interface IBarrierService
    {
        public Task<BaseResponse<CheckingDto>> Log(string stationId, int gateId, string licensePlate, string direction, DateTime logTime, string overviewImage, string licenseImage, string openType);
        public Task<BaseResponse<CheckingDto>> LogMoto(string stationId, int gateId, int cardNumber, string licensePlate, string direction, DateTime logTime, string overviewImage, string licenseImage, string openType);
        public Task<BaseResponse<Channel>> GetLogMoto(string stationId, int gateId, string licensePlate, string direction, DateTime logTime);
        public Task<BaseResponse<List<CartDto>>> GetRegisterPlate(string type, bool isCardNumber, string stationId);
        /// <summary>
        /// Lấy thông tin thẻ
        /// </summary>
        /// <param name="cardId"></param>
        /// <returns></returns>
        public Task<BaseResponse<CartDto>> GetCardInfo(uint cardId);
        public Task<BaseResponse<List<CartDto>>> SaveCardInfo(List<CartDto> registerLicensePlateDtos);
        public Task<BaseResponse<CartDto>> DeleteCardInfo(uint cardNumber);
    }
}
