using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BuildStore
{
    /// <summary>Загрузка, уменьшение и удаление фотографий товаров.</summary>
    public static class ImageHelper
    {
        public const int MaxWidth = 300;
        public const int MaxHeight = 200;
        private const string PlaceholderUri = "pack://application:,,,/Resources/picture.png";

        public static string ImagesFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"); }
        }

        public static string GetFullPath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        /// <summary>Фото по относительному пути из БД; если его нет — картинка-заглушка.</summary>
        public static BitmapImage Load(string relativePath)
        {
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                string fullPath = GetFullPath(relativePath);
                if (File.Exists(fullPath))
                {
                    try { return LoadFile(fullPath); }
                    catch (Exception) { /* повреждённый файл — покажем заглушку */ }
                }
            }
            var placeholder = new BitmapImage(new Uri(PlaceholderUri));
            placeholder.Freeze();
            return placeholder;
        }

        public static BitmapImage LoadFile(string fullPath)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            image.UriSource = new Uri(fullPath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }

        /// <summary>
        /// Уменьшает фото до размера не более 300x200 (пропорции сохраняются), сохраняет в папку Images
        /// и возвращает относительный путь для записи в БД.
        /// </summary>
        public static string SaveResized(string sourceFile)
        {
            BitmapImage source = LoadFile(sourceFile);
            double scale = Math.Min(1.0, Math.Min((double)MaxWidth / source.PixelWidth, (double)MaxHeight / source.PixelHeight));

            BitmapSource result = source;
            if (scale < 1.0)
            {
                result = new TransformedBitmap(source, new ScaleTransform(scale, scale));
            }

            bool isPng = string.Equals(Path.GetExtension(sourceFile), ".png", StringComparison.OrdinalIgnoreCase);
            BitmapEncoder encoder = isPng ? (BitmapEncoder)new PngBitmapEncoder() : new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(result));

            Directory.CreateDirectory(ImagesFolder);
            string fileName = Guid.NewGuid().ToString("N") + (isPng ? ".png" : ".jpg");
            using (var stream = new FileStream(Path.Combine(ImagesFolder, fileName), FileMode.Create))
            {
                encoder.Save(stream);
            }
            return "Images\\" + fileName;
        }

        /// <summary>Удаляет файл фото из папки приложения (если он есть).</summary>
        public static void Delete(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;
            try
            {
                string fullPath = GetFullPath(relativePath);
                if (File.Exists(fullPath)) File.Delete(fullPath);
            }
            catch (Exception) { /* не критично: запись в БД уже актуальна */ }
        }
    }
}
