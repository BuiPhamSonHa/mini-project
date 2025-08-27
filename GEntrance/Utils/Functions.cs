using log4net.Appender;
using log4net;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GEntrance.Utils
{
    public static class Functions
    {

        public static BitmapImage Base64ToBitmap(string base64String)
        {
            // Convert base 64 string to byte[]
            byte[] binaryData = Convert.FromBase64String(base64String);

            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.StreamSource = new MemoryStream(binaryData);
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.EndInit();
            return bi;
        }

        public static void Save(string base64String, string filePath)
        {
            byte[] binaryData = Convert.FromBase64String(base64String);
            File.WriteAllBytes(filePath, binaryData);
        }

        public static SolidColorBrush HexToSolidColor(string colorInHex)
        {
            if (colorInHex != null)
                return (SolidColorBrush)new BrushConverter().ConvertFrom(colorInHex);

            return new SolidColorBrush(Colors.Yellow);
        }

        public static IAppender CreateFileAppender(string fileName)
        {
            RollingFileAppender roller = new();
            roller.Name = fileName;
            roller.File = "logs/";
            roller.AppendToFile = true;
            roller.DatePattern = $"dd.MM.yyyy'.{fileName}.log'";
            roller.AppendToFile = true;
            roller.RollingStyle = RollingFileAppender.RollingMode.Date;
            roller.LockingModel = new FileAppender.MinimalLock();
            roller.MaxSizeRollBackups = 5;
            roller.MaximumFileSize = "5MB";
            roller.StaticLogFileName = false;

            log4net.Layout.PatternLayout layout = new();
            layout.ConversionPattern = "%date [%thread] %level %logger - %message%newline";
            layout.ActivateOptions();

            roller.Layout = layout;
            roller.ActivateOptions();

            return roller;
        }

        public static void AddAppender(string loggerName, IAppender appender)
        {
            ILog log = LogManager.GetLogger(loggerName);
            log4net.Repository.Hierarchy.Logger l = (log4net.Repository.Hierarchy.Logger)log.Logger;
            l.Level = l.Hierarchy.LevelMap["ALL"];
            l.Repository.Configured = true;
            l.AddAppender(appender);
        }

        public static IAppender FindAppender(string loggerName)
        {
            IAppender findedAppender = null;
            foreach (IAppender appender in LogManager.GetRepository().GetAppenders())
            {
                if (appender.Name == loggerName)
                {
                    findedAppender = appender;
                }
            }
            if (findedAppender == null)
            {
                findedAppender = CreateFileAppender(loggerName);
                AddAppender(loggerName, findedAppender);
            }
            return findedAppender;
        }

        public static ILog GetLogger(string fileName)
        {
            FindAppender(fileName);
            var logger = LogManager.GetLogger(fileName);
            return logger;
        }

    }
}
