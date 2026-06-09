using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using BIKESHOP.Model;

namespace BIKESHOP.Converters
{
    public class RowBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var product = value as Products;
            if (product == null) return Brushes.White;

            // Товара нет на складе — серый
            if (product.StockQuantity == 0)
                return Brushes.LightGray;

            // Скидка > 15% — цвет #483D8B (по ТЗ)
            if (product.ActiveDiscount > 15)
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
