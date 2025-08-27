using MahApps.Metro.IconPacks;
using System;
using System.Globalization;
using System.Windows.Data;

namespace GBarrier.Converter
{
    public class BooleanToIconKindConverter : IValueConverter
    {
        public PackIconFontAwesomeKind On { get; set; }
        public PackIconFontAwesomeKind Off { get; set; }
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
