using NetSDKCS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    public class DeviceInfo
    {
        public NET_DEVICEINFO_Ex info { get; set; }
        public IntPtr loginId { get; set; } = IntPtr.Zero;
    }
}
