using AdornoHub.Models;
using System.Globalization;
using System.Windows.Data;

namespace AdornoHub.Converters
{
    internal class ProjectPriorityToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ProjectPriority priority)
            {
                return priority switch
                {
                    ProjectPriority.Low => "Baja",
                    ProjectPriority.Medium => "Media",
                    ProjectPriority.High => "Alta",
                    _ => string.Empty
                };
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}