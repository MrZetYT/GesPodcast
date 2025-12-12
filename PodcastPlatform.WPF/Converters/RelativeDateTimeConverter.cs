using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PodcastPlatform.WPF.Converters
{
    [ValueConversion(typeof(DateTime), typeof(string))]
    public class RelativeDateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                var timeSpan = DateTime.Now - dateTime;

                if (timeSpan.TotalDays >= 365)
                {
                    int years = (int)(timeSpan.TotalDays / 365);
                    return $"{years} {GetPluralForm(years, "год", "года", "лет")} назад";
                }

                if (timeSpan.TotalDays >= 30)
                {
                    int months = (int)(timeSpan.TotalDays / 30);
                    return $"{months} {GetPluralForm(months, "месяц", "месяца", "месяцев")} назад";
                }

                if (timeSpan.TotalDays >= 1)
                {
                    int days = (int)timeSpan.TotalDays;
                    return $"{days} {GetPluralForm(days, "день", "дня", "дней")} назад";
                }

                if (timeSpan.TotalHours >= 1)
                {
                    int hours = (int)timeSpan.TotalHours;
                    return $"{hours} {GetPluralForm(hours, "час", "часа", "часов")} назад";
                }

                if (timeSpan.TotalMinutes >= 1)
                {
                    int minutes = (int)timeSpan.TotalMinutes;
                    return $"{minutes} {GetPluralForm(minutes, "минуту", "минуты", "минут")} назад";
                }

                return "только что";
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private string GetPluralForm(int number, string form1, string form2, string form5)
        {
            int n = Math.Abs(number) % 100;
            int n1 = n % 10;

            if (n > 10 && n < 20) return form5;
            if (n1 > 1 && n1 < 5) return form2;
            if (n1 == 1) return form1;
            return form5;
        }
    }
}
