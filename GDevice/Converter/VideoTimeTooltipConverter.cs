using GDevice.Component;
using GDevice.Page;
using System;
using System.Globalization;
using System.Windows.Data;

namespace GDevice.Converter
{
    public class VideoTimeTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(PlaybackPage.Instance != null && PlaybackPage.Instance.playBackProgressBar != null)
            {
                var actualWidth = PlaybackPage.Instance.playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                var db_value = (double)value;
                var offset = db_value / valuePerPixel;
                if (offset < 25)
                {
                    return 0;
                }
                else if (offset > 25 && (offset + 25) < actualWidth)
                {
                    return offset - 25;
                }
                return actualWidth - 50;
            }
            return 0;
           
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 50;
        }

    }

    public class TruckVideoTimeTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (TruckPlaybackPage.instance != null && TruckPlaybackPage.instance.playBackProgressBar != null)
            {
                var actualWidth = TruckPlaybackPage.instance.playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                var db_value = (double)value;
                var offset = db_value / valuePerPixel;
                if (offset < 25)
                {
                    return 0;
                }
                else if (offset > 25 && (offset + 25) < actualWidth)
                {
                    return offset - 25;
                }
                return actualWidth - 50;
            }
            return 0;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 50;
        }

    }
    public class FiveVideoTimeTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (FiveSPage.instance != null && FiveSPage.instance.playBackProgressBar != null)
            {
                var actualWidth = FiveSPage.instance.playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                var db_value = (double)value;
                var offset = db_value / valuePerPixel;
                if (offset < 25)
                {
                    return 0;
                }
                else if (offset > 25 && (offset + 25) < actualWidth)
                {
                    return offset - 25;
                }
                return actualWidth - 50;
            }
            return 0;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 50;
        }

    }
    public class HcVideoTimeTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (HcPage.instance != null && HcPage.instance.playBackProgressBar != null)
            {
                var actualWidth = HcPage.instance.playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                var db_value = (double)value;
                var offset = db_value / valuePerPixel;
                if (offset < 25)
                {
                    return 0;
                }
                else if (offset > 25 && (offset + 25) < actualWidth)
                {
                    return offset - 25;
                }
                return actualWidth - 50;
            }
            return 0;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 50;
        }

    }
    public class AddTagVideoTimeTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (AddTagModal.instance != null && AddTagModal.instance.playBackProgressBar != null)
            {
                var actualWidth = AddTagModal.instance.playBackProgressBar.ActualWidth;
                var valuePerPixel = actualWidth > 0 ? 86400 / actualWidth : 0;
                var db_value = (double)value;
                var offset = db_value / valuePerPixel;
                if (offset < 25)
                {
                    return 0;
                }
                else if (offset > 25 && (offset + 25) < actualWidth)
                {
                    return offset - 25;
                }
                return actualWidth - 50;
            }
            return 0;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 50;
        }

    }
}
