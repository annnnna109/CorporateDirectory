using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CorporateDirectory.Converters
{
    public class ImportantToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isImportant && isImportant)
                return new SolidColorBrush(Color.FromRgb(255, 235, 238)); // Светло-красный
            return new SolidColorBrush(Color.FromRgb(255, 255, 255)); // Белый
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}