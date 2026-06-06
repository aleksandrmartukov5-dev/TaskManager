using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TaskManager.Converters
{
    public class CompletedForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCompleted && isCompleted)
                return new SolidColorBrush(Colors.Gray);
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}