using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ConnectomQuasiCompiler.Converters
{
    public class InvertedBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return value is bool b && b
                ? false
                : true;
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return value is bool b && b
                ? false
                : true;
        }
    }
}
