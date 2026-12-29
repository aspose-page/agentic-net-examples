// Title: Convert BMP to EPS using only string parameters while applying default PsSaveOptions
// Description: Convert BMP to EPS using only string parameters while applying default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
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

        // Minimal 1x1 pixel 24-bit BMP (red pixel)
        byte[] bmpData = new byte[]
        {
            // BITMAPFILEHEADER (14 bytes)
            0x42, 0x4D,                         // Signature 'BM'
            0x3A, 0x00, 0x00, 0x00,             // File size = 58 bytes
            0x00, 0x00,                         // Reserved1
            0x00, 0x00,                         // Reserved2
            0x36, 0x00, 0x00, 0x00,             // Offset to pixel data = 54

            // BITMAPINFOHEADER (40 bytes)
            0x28, 0x00, 0x00, 0x00,             // Header size = 40
            0x01, 0x00, 0x00, 0x00,             // Width = 1
            0x01, 0x00, 0x00, 0x00,             // Height = 1
            0x01, 0x00,                         // Planes = 1
            0x18, 0x00,                         // BitCount = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = BI_RGB
            0x04, 0x00, 0x00, 0x00,             // ImageSize = 4 (including padding)
            0x00, 0x00, 0x00, 0x00,             // X pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Y pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Colors used
            0x00, 0x00, 0x00, 0x00,             // Important colors

            // Pixel data (BGR) + padding to 4-byte boundary
            0x00, 0x00, 0xFF, 0x00              // Red pixel (B=0,G=0,R=255) + 1 byte padding
        };

        // Write BMP file
        File.WriteAllBytes(inputPath, bmpData);

        try
        {
            // Convert BMP to EPS using default PsSaveOptions
            PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
