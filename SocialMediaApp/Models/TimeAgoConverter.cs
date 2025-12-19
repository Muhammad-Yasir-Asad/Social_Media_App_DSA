using System;
using System.Globalization;
using System.Windows.Data;

namespace SocialMediaApp.Converters
{
    public class TimeAgoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                var timeSpan = DateTime.Now - dateTime;

                if (timeSpan.TotalSeconds < 60)
                    return "Just now";
                if (timeSpan.TotalMinutes < 60)
                    return $"{(int)timeSpan.TotalMinutes}m";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours}h";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays}d";
                if (timeSpan.TotalDays < 30)
                    return $"{(int)(timeSpan.TotalDays / 7)}w";
                if (timeSpan.TotalDays < 365)
                    return $"{(int)(timeSpan.TotalDays / 30)}mo";

                return $"{(int)(timeSpan.TotalDays / 365)}y";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}