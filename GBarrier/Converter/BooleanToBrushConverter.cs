using System;
using System.Windows.Data;
using System.Windows.Media;
using System.Globalization;

namespace GBarrier.Converter
{
    public class BooleanToBrushConverter : IValueConverter
    {
        public Brush On { get; set; }
        public Brush Off { get; set; }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var status = bool.Parse(value.ToString());
            if (status) return On;
            return Off;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "any thing";
        }

    }
}
