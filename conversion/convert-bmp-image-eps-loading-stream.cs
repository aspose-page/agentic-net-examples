// Title: Convert a BMP image to EPS by loading from a stream
// Description: Convert a BMP image to EPS by loading from a stream and saving to a stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string bmpPath = "input.bmp";
        string epsPath = "output.eps";

        // Minimal 1x1 pixel 24-bit BMP (red pixel)
        byte[] bmpBytes = new byte[]
        {
            0x42, 0x4D,                         // Signature 'BM'
            0x3A, 0x00, 0x00, 0x00,             // File size = 58 bytes
            0x00, 0x00,                         // Reserved1
            0x00, 0x00,                         // Reserved2
            0x36, 0x00, 0x00, 0x00,             // Pixel data offset = 54
            // BITMAPINFOHEADER (40 bytes)
            0x28, 0x00, 0x00, 0x00,             // Header size = 40
            0x01, 0x00, 0x00, 0x00,             // Width = 1
            0x01, 0x00, 0x00, 0x00,             // Height = 1
            0x01, 0x00,                         // Planes = 1
            0x18, 0x00,                         // Bits per pixel = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = 0 (BI_RGB)
            0x04, 0x00, 0x00, 0x00,             // Image size = 4 (including padding)
            0x13, 0x0B, 0x00, 0x00,             // X pixels per meter (2835)
            0x13, 0x0B, 0x00, 0x00,             // Y pixels per meter (2835)
            0x00, 0x00, 0x00, 0x00,             // Colors used = 0
            0x00, 0x00, 0x00, 0x00,             // Important colors = 0
            // Pixel data (B, G, R) + padding
            0x00, 0x00, 0xFF, 0x00              // Red pixel with 1 byte padding
        };

        // Write BMP to disk
        File.WriteAllBytes(bmpPath, bmpBytes);

        // Convert BMP to EPS using streams
        using (FileStream inputStream = new FileStream(bmpPath, FileMode.Open, FileAccess.Read))
        using (MemoryStream outputStream = new MemoryStream())
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());

            // Write EPS to file
            using (FileStream epsFile = new FileStream(epsPath, FileMode.Create, FileAccess.Write))
            {
                outputStream.Position = 0;
                outputStream.CopyTo(epsFile);
            }
        }

        Console.WriteLine($"Saved {epsPath}");
    }
}
