using System;
using System.Globalization;
using System.Windows.Data;

namespace WeatherApp.Converters
{
    public class UnixTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is long unixTime && unixTime > 0)
            {
                try
                {
                    DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds(unixTime).LocalDateTime;
                    return dateTime.ToString("HH:mm");
                }
                catch
                {
                    return "--:--";
                }
            }
            return "--:--";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}