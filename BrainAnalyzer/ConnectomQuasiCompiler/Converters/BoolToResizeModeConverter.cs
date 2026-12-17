using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ConnectomQuasiCompiler.Converters
{
    public class BoolToResizeModeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return value is bool b && b
                ? ResizeMode.CanResize
                : ResizeMode.NoResize;
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return value is ResizeMode resizeMode &&
                   resizeMode == ResizeMode.CanResize;
        }
    }
}
