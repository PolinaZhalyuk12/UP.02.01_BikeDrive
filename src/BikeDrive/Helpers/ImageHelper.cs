using System.IO;
using System.Windows.Media.Imaging;

namespace BikeDrive.Helpers;

public static class ImageHelper
{
    public const string PlaceholderPath = "Images/picture.png";
    public const string ProductsFolder = "Images/products";

    private const double MaxWidth = 300;
    private const double MaxHeight = 200;

    public static string GetFullPath(string relativePath)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
    }

    public static BitmapImage LoadImage(string relativePath)
    {
        string fullPath = GetFullPath(PlaceholderPath);
        if (!string.IsNullOrWhiteSpace(relativePath) && File.Exists(GetFullPath(relativePath)))
        {
            fullPath = GetFullPath(relativePath);
        }

        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.UriSource = new Uri(fullPath);
        image.EndInit();
        image.Freeze();
        return image;
    }

    public static string SaveProductPhoto(string sourceFile)
    {
        var source = new BitmapImage();
        source.BeginInit();
        source.CacheOption = BitmapCacheOption.OnLoad;
        source.UriSource = new Uri(sourceFile);
        source.EndInit();

        double scale = Math.Min(MaxWidth / source.PixelWidth, MaxHeight / source.PixelHeight);
        BitmapSource result = source;
        if (scale < 1)
        {
            result = new TransformedBitmap(source, new System.Windows.Media.ScaleTransform(scale, scale));
        }

        string folder = GetFullPath(ProductsFolder);
        Directory.CreateDirectory(folder);

        string fileName = Guid.NewGuid().ToString("N") + ".jpg";
        var encoder = new JpegBitmapEncoder();
        encoder.QualityLevel = 90;
        encoder.Frames.Add(BitmapFrame.Create(result));
        using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
        {
            encoder.Save(stream);
        }

        return ProductsFolder + "/" + fileName;
    }

    public static void DeletePhoto(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        try
        {
            string fullPath = GetFullPath(relativePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (IOException)
        {

        }
    }
}
