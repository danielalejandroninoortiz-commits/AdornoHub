using AdornoHub.Models;
using System.Globalization;
using System.Windows.Data;

namespace AdornoHub.Converters
{
    internal class ProjectStatusToTextConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ProjectStatus status)
            {
                return status switch
                {
                    ProjectStatus.Pending => "Pendiente",
                    ProjectStatus.InProgress => "En progreso",
                    ProjectStatus.Archived => "Archivado",
                    ProjectStatus.Completed => "Completado",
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