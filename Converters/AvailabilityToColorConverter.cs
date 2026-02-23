using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace OOO_Posuda.Converters
{
    /// <summary>
    /// Конвертер для изменения цвета фона в зависимости от наличия товара
    /// </summary>
    public class AvailabilityToColorConverter : IValueConverter
    {
        /// <summary>
        /// Конвертирует количество товара в цвет фона
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // value - это количество товара на складе (ProductQuantityInStock)
            if (value is int quantity && quantity > 0)
            {
                // Товар есть в наличии - белый фон
                return new SolidColorBrush(Colors.White);
            }
            else
            {
                // Товара нет в наличии - серый фон (RGB 240,240,240)
                return new SolidColorBrush(Color.FromRgb(240, 240, 240));
            }
        }

        /// <summary>
        /// Обратная конвертация не нужна
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}