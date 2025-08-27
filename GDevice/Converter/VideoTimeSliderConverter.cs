using GDevice.Common.Utils;
using System;
using System.Globalization;
using System.Windows.Data;

namespace GDevice.Converter
{
    public class VideoTimeSliderConverter : IMultiValueConverter
    {

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            //var startTime = (double)values[1];
            var seekTime = (double)values[0];
            return Helpers.SecondToTime(seekTime);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
