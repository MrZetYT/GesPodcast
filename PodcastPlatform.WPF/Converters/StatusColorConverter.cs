using PodcastPlatform.Core.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace PodcastPlatform.WPF.Converters
{
    [ValueConversion(typeof(EpisodeStatus), typeof(Brush))]
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is EpisodeStatus status)
            {
                return status switch
                {
                    EpisodeStatus.Draft => new SolidColorBrush(Color.FromRgb(156, 163, 175)),      // Серый
                    EpisodeStatus.InReview => new SolidColorBrush(Color.FromRgb(251, 191, 36)),    // Жёлтый
                    EpisodeStatus.Published => new SolidColorBrush(Color.FromRgb(34, 197, 94)),    // Зелёный
                    EpisodeStatus.Archived => new SolidColorBrush(Color.FromRgb(239, 68, 68)),     // Красный
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
