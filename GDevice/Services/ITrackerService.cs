using System.Collections.Generic;
using System.Threading.Tasks;
using GDevice.Common.BusinessModel;

namespace GDevice.Services
{
    public interface ITrackerService
    {
        /// <summary>
        /// Lấy danh sách biển số xe tải
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<List<string>>> GetListLicensePlate();
        /// <summary>
        /// Lấy danh sách kho
        /// </summary>
        /// <returns></returns>
        public Task<BaseResponse<List<TruckStation>>> GetStations();
    }
}
