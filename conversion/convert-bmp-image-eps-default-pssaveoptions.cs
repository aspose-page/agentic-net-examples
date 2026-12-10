// Title: Convert a BMP image to EPS using default PsSaveOptions with Bitmap input
// Description: Convert a BMP image to EPS using default PsSaveOptions with Bitmap input and string output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.bmp";
        string outputPath = "output.eps";

        if (!File.Exists(inputPath))
        {
            File.WriteAllBytes(inputPath, GetBmpBytes());
        }

        PsSaveOptions options = new PsSaveOptions();
        PsDocument.SaveImageAsEps(inputPath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }

    static byte[] GetBmpBytes()
    {
        return new byte[]
        {
            // BMP Header
            0x42,0x4D,                         // Signature 'BM'
            0x3E,0x00,0x00,0x00,               // File size = 62 bytes
            0x00,0x00,                         // Reserved1
            0x00,0x00,                         // Reserved2
            0x36,0x00,0x00,0x00,               // Offset to pixel data = 54
            // DIB Header (BITMAPINFOHEADER)
            0x28,0x00,0x00,0x00,               // Header size = 40
            0x02,0x00,0x00,0x00,               // Width = 2
            0x02,0x00,0x00,0x00,               // Height = 2
            0x01,0x00,                         // Planes = 1
            0x18,0x00,                         // Bits per pixel = 24
            0x00,0x00,0x00,0x00,               // Compression = 0
            0x08,0x00,0x00,0x00,               // Image size = 8 bytes
            0x13,0x0B,0x00,0x00,               // X pixels per meter
            0x13,0x0B,0x00,0x00,               // Y pixels per meter
            0x00,0x00,0x00,0x00,               // Colors used
            0x00,0x00,0x00,0x00,               // Important colors
            // Pixel data (bottom-up, each row padded to 4 bytes)
            // Row 1 (bottom): blue, green, padding
            0xFF,0x00,0x00,                    // Blue pixel (B,G,R)
            0x00,0xFF,0x00,                    // Green pixel
            0x00,0x00,                         // Padding
            // Row 2 (top): red, white, padding
            0x00,0x00,0xFF,                    // Red pixel
            0xFF,0xFF,0xFF,                    // White pixel
            0x00,0x00                          // Padding
        };
    }
}
