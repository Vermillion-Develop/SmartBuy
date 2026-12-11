using System;
using System.IO;
using Avalonia.Media.Imaging;

namespace SmartBuy.Services.HelpMethods;

public class DecodeImage
{
    public static Bitmap? BytesToBitmap(byte[]? imageBytes)
    {
        if (imageBytes == null || imageBytes.Length == 0)
            return null;

        using var stream = new MemoryStream(imageBytes);
        return new Bitmap(stream);
    }
    
    public static byte[]? BitmapToBytes(Bitmap? bitmap)
    {
        if (bitmap == null)
            return null;

        using var stream = new MemoryStream();
        bitmap.Save(stream); 
        return stream.ToArray();
    }
}
