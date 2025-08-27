using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GBarrier.Utils
{
    public static class Constants
    {
        public static String BARRIER_TOKEN = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJHQkFSUklFUiIsInJvbGVzIjpbIlJPTEVfVVNFUiJdLCJpc3MiOiIvYXBpL2xvZ2luIn0.2OviYd6fMRnCOnyHru3-pv_v86JlTGvwyu_leVywGD8";
        public static String BARRIER_BASE_URL = ConfigurationManager.AppSettings["BARRIER_BASE_URL"];
        public static String TYPE_CAR = "CAR";
        public static int STATION_ID = Int32.Parse(ConfigurationManager.AppSettings["STATION_ID"]);
        public static int GATE_ID = Int32.Parse(ConfigurationManager.AppSettings["GATE_ID"]);
        public static String DIRECTION = ConfigurationManager.AppSettings["DIRECTION"];
        public static int PAGE = Int32.Parse(ConfigurationManager.AppSettings["PAGE"]);
        public static int SIZE = Int32.Parse(ConfigurationManager.AppSettings["SIZE"]);
        public static bool TRIGGER_AUTO_OPEN = Boolean.Parse(ConfigurationManager.AppSettings["TRIGGER_AUTO_OPEN"]);
        public static bool VERIFY_LICENSE = Boolean.Parse(ConfigurationManager.AppSettings["VERIFY_LICENSE"]);
        public static bool SHOW_MESSAGE_NOT_CONNECT_COMPORT = Boolean.Parse(ConfigurationManager.AppSettings["SHOW_MESSAGE_NOT_CONNECT_COMPORT"]);
        public static bool CREATE_LOG_WHEN_NOT_CONNECT_COMPORT = Boolean.Parse(ConfigurationManager.AppSettings["CREATE_LOG_WHEN_NOT_CONNECT_COMPORT"]);
        public static int BARRIER_OPEN_DURATION = Int32.Parse(ConfigurationManager.AppSettings["BARRIER_OPEN_DURATION"]);
        public static String MQTT_IP = ConfigurationManager.AppSettings["MQTT_IP"];
        public static int MQTT_PORT = Int32.Parse(ConfigurationManager.AppSettings["MQTT_PORT"]);
        public static String MQTT_TOPIC = "BARRIER_LOG/" + STATION_ID + "/" + GATE_ID;
        public static bool MAIN_APP = Boolean.Parse(ConfigurationManager.AppSettings["MAIN_APP"]);
        public static bool PUSH2MQTT = Boolean.Parse(ConfigurationManager.AppSettings["PUSH2MQTT"]);
        public static bool CAPTURE = Boolean.Parse(ConfigurationManager.AppSettings["CAPTURE"]);
        public static String COM = ConfigurationManager.AppSettings["COM"];
        public static String VERSION = ConfigurationManager.AppSettings["VERSION"];
        public static String APPVERSION = ConfigurationManager.AppSettings["APPVERSION"];
        public static String MAC = ConfigurationManager.AppSettings["MAC"];

        public static Dictionary<string, string> DIRECTIONS = new Dictionary<string, string>
        {
            { "IN", "Vào" },
            { "OUT", "Ra" }
        };

        public static String LOG_FILE_NAME = "log.txt";

        public static String AUTO_OPEN_MESSAGE = "logs_open\n";

        public enum OpenType
        {
            REMOTE,
            AUTO,
            AUTO_WHITELIST,
            MANUAL,
            ERROR
        }

        public static Dictionary<string, string> OPEN_TYPES = new Dictionary<string, string>
        {
            { "REMOTE", "Remote" },
            { "AUTO", "Tự động" },
            { "MANUAL", "Bằng app" },
            { "AUTO_WHITELIST", "Tự động white list" },
            { "ERROR", "Lỗi mở barrier" }
        };

        public static string PLACEHOLDER = "Biển số";
    }
}
