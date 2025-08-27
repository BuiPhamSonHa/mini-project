using GBarrier.Model;
using GBarrier.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.GlobalShare
{
    public sealed class TruckComingShare
    {
        private TruckComingShare()
        {
            this.truckInfos = RestHelper.GetTruckComing();
            this.licenseInfos = RestHelper.GetLicense();
            this.latestSync = DateTime.Now;
        }

        public static TruckComingShare Instance { get { return Nested.instance; } }
        private List<TruckInfo> truckInfos;
        private List<License> licenseInfos;
        private DateTime latestSync;
        private class Nested
        {
            static Nested()
            {
            }

            internal static readonly TruckComingShare instance = new TruckComingShare();
        }

        public bool TruckAvaiable(TruckInfo truck)
        {
            if (DateTime.Now.Subtract(latestSync).TotalSeconds > 600)
            {
                this.truckInfos = RestHelper.GetTruckComing();
                latestSync = DateTime.Now;
            }

            if (truckInfos != null)
            {
                return truckInfos.Exists(k => StringUtil.RemoveSpecialCharacters(k.TruckCode) == truck.TruckCode);
            }
            else
            {
                return false;
            }
        }

        public bool LicenseAvaiable(License license)
        {
            if (DateTime.Now.Subtract(latestSync).TotalSeconds > 600)
            {
                this.licenseInfos = RestHelper.GetLicense();
                latestSync = DateTime.Now;
            }

            if (licenseInfos != null)
            {
                return licenseInfos.Exists(k => k.LicensePlate == license.LicensePlate);
            }
            else
            {
                return false;
            }
        }
    }
}
