using System.Globalization;
using System.Windows.Data;

namespace AdornoHub.Converters
{
    internal class ProjectCountToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                return count switch
                {
                    1 => "1 proyecto",
                    _ => $"{count} proyectos"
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