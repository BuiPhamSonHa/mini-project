using GDevice.Common.Dto;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace GDevice.Converter
{
    public class ChannelAreaTagConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return string.Empty;
            if (value is StationAreaTagChannelDto areaTagChannelDto)
            {
                if (areaTagChannelDto.AreaTagIds == null || areaTagChannelDto.AreaTagIds.Count == 0)
                    return string.Empty;
                if (areaTagChannelDto.AreaTagIds.Count == 1) return areaTagChannelDto.AreaTagIds[0].Name;
                if (areaTagChannelDto.AreaTagIds.Count <= 2)
                    return $"{string.Join(" | ", areaTagChannelDto.AreaTagIds.OrderBy(x=>x.Name).Select(x=>x.Name))}";
                return $"{string.Join(" | ", areaTagChannelDto.AreaTagIds.OrderBy(x => x.Name).Take(2).Select(x=>x.Name))}...";
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "any thing";
        }

    }
    public class ChannelAreaTagVisibilityConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Collapsed;
            if (value is StationAreaTagChannelDto channelDto)
            {
                if(channelDto.AreaTagIds == null || channelDto.AreaTagIds.Count == 0) return Visibility.Collapsed;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "any thing";
        }

    }
}
