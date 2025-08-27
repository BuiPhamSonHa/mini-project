using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using GCallCenter.ViewModels;

namespace GCallCenter.Utils
{
    public class DisplayByStringToVisibilityConverter : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is DialingModel selectedDialingModel)
            {
                var parameterValue = parameter as string;
                if (parameterValue.Contains(selectedDialingModel.State)) return Visibility.Visible;
                return Visibility.Collapsed;
            }
            else
            {
                if (value == null) return Visibility.Collapsed;
                var currentScreen = value.ToString();
                var parameterValue = parameter as string;
                if (parameterValue.Contains(currentScreen)) return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "Anything";
        }
    }

    public class InvertedBooleanToVisibilityConverter : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var boolValue = Convert.ToBoolean(value);
            if (boolValue == false) return Visibility.Visible;
            return Visibility.Collapsed;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "Anything";
        }
    }

    public class StringNullOrEmptyToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Hiển thị watermark nếu Tag là true (Password rỗng)
            if (value is null) return Visibility.Visible;
            if (string.IsNullOrEmpty(value.ToString())) return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class SelectedItemToColorBrushConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[1] == null) return Brushes.Transparent;
            if (values[0] == values[1])
            {
                var selected = values[1] as DialingModel;
                if (selected != null && selected.State == DialingModel.Incoming)
                {
                    return values[2];
                }
            }
            return Brushes.Gainsboro;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
