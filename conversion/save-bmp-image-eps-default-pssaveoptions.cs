// Title: Save a BMP image as EPS using default PsSaveOptions with standard settings
// Description: Save a BMP image as EPS using default PsSaveOptions with standard settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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

        // Create a minimal 1x1 red BMP image
        byte[] bmpBytes = new byte[]
        {
            // BITMAPFILEHEADER (14 bytes)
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
            0x18, 0x00,                         // BitCount = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = BI_RGB
            0x04, 0x00, 0x00, 0x00,             // ImageSize = 4 bytes (including padding)
            0x00, 0x00, 0x00, 0x00,             // X pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Y pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Colors used
            0x00, 0x00, 0x00, 0x00,             // Important colors

            // Pixel data (B, G, R) + padding
            0x00, 0x00, 0xFF, 0x00              // Blue=0, Green=0, Red=255, padding=0
        };

        File.WriteAllBytes(bmpPath, bmpBytes);

        try
        {
            PsSaveOptions options = new PsSaveOptions(); // default options
            PsDocument.SaveImageAsEps(bmpPath, epsPath, options);
            Console.WriteLine($"Saved {epsPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
