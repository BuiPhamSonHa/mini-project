using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GDevice.Converter
{
    public class DvrStatusConverter : IValueConverter
    {
        public Brush Online { get; set; }
        public Brush Offline { get; set; }
        public Brush InActive { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return InActive;
            var status = value.ToString();
            if (status == "1") return Online;
            if (status == "-9") return Offline;

            return InActive;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "any thing";
        }

    }
}
