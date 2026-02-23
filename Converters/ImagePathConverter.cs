using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace OOO_Posuda.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                string fileName = value as string;

                // Путь к папке с программой
                string programPath = AppDomain.CurrentDomain.BaseDirectory;

                // Путь к папке проекта (для отладки)
                string projectPath = @"C:\Users\Артемий\Desktop\3 задание\OOO_Posuda\";

                // Сначала ищем изображение товара
                if (!string.IsNullOrEmpty(fileName))
                {
                    // В папке с программой
                    string productImagePath1 = Path.Combine(programPath, "ProductImages", fileName);
                    if (File.Exists(productImagePath1))
                    {
                        return LoadImage(productImagePath1);
                    }

                    // В папке проекта
                    string productImagePath2 = Path.Combine(projectPath, "ProductImages", fileName);
                    if (File.Exists(productImagePath2))
                    {
                        return LoadImage(productImagePath2);
                    }
                }

                // Ищем заглушку в разных местах

                // 1. В папке Assets программы
                string defaultImage1 = Path.Combine(programPath, "Assets", "picture.png");
                if (File.Exists(defaultImage1))
                {
                    return LoadImage(defaultImage1);
                }

                // 2. В папке Assets проекта
                string defaultImage2 = Path.Combine(projectPath, "Assets", "picture.png");
                if (File.Exists(defaultImage2))
                {
                    return LoadImage(defaultImage2);
                }

                // 3. Просто в папке программы
                string defaultImage3 = Path.Combine(programPath, "picture.png");
                if (File.Exists(defaultImage3))
                {
                    return LoadImage(defaultImage3);
                }

                // 4. Просто в папке проекта
                string defaultImage4 = Path.Combine(projectPath, "picture.png");
                if (File.Exists(defaultImage4))
                {
                    return LoadImage(defaultImage4);
                }

                // Если ничего не нашли - возвращаем null (будет пустое место)
                System.Diagnostics.Debug.WriteLine("No default image found!");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ImagePathConverter error: {ex.Message}");
                return null;
            }
        }

        private BitmapImage LoadImage(string path)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}