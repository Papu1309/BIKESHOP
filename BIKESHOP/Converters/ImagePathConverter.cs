using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BIKESHOP.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string fileName = value as string;

            // Если нет фото - возвращаем заглушку
            if (string.IsNullOrWhiteSpace(fileName))
                return new BitmapImage(new Uri("/Resources/picture.png", UriKind.Relative));

            // Если уже содержит полный путь - пробуем как есть
            if (fileName.StartsWith("/Resources/") || fileName.StartsWith("pack://"))
                return new BitmapImage(new Uri(fileName, UriKind.RelativeOrAbsolute));

            // Иначе дописываем папку Resources
            return new BitmapImage(new Uri($"/Resources/{fileName}", UriKind.Relative));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}