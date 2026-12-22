using System.Globalization;
using System.Windows;
using System.Windows.Data;
namespace AdornoHub.Converters
{
    internal class InverseBoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool Istrue)
            {
                return Istrue switch
                {
                    true => Visibility.Collapsed,
                    false => Visibility.Visible

                };

            }
            else
            {
                return Visibility.Visible;
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
