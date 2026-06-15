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
    public class NoteTypeToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string noteType = value?.ToString() ?? "Personal";

            if (noteType == "Public")
                return new SolidColorBrush(Color.FromRgb(76, 175, 80)); // Зеленый (#4CAF50)
            else
                return new SolidColorBrush(Color.FromRgb(33, 150, 243)); // Синий (#2196F3)
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}