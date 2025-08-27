using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEntrance.Utils
{
    public static class Constants
    {
        /// <summary>
        /// Chiều detect In/Out của xe
        /// </summary>
        public static class GateDirectionDetect
        {
            public const string In = "IN";
            public const string Out = "OUT";
        }

        public static class VehicleType
        {
            public const string CAR = "CAR";
            public const string Moto = "MOTO";
        }
        public static class ReasonNo
        {
            public const int SwipeNoPassNoPrivilege = 6;
            public const int SwipePass = 1;
            public const int MoCong = 44;
        }

        public static class OpenDoorBy
        {
            public const string Manual = "By Bao Ve";
            public const string Auto = "By App";
        }

        public static string Ddmmyyyyhhmmss = "dd/MM/yyyy HH:mm:ss";
        public static string NoImage = "Không có hình ảnh";

        public enum OpenType
        {
            REMOTE,
            AUTO,
            AUTO_WHITELIST,
            MANUAL,
            ERROR
        }
    }
}
