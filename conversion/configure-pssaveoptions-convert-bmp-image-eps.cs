// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a BMP image to EPS, saving via Bitmap and string path.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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

        // Create a minimal 1x1 pixel 24-bit BMP file
        byte[] bmpBytes = new byte[]
        {
            0x42, 0x4D,                         // Signature 'BM'
            0x3A, 0x00, 0x00, 0x00,             // File size = 58 bytes
            0x00, 0x00,                         // Reserved1
            0x00, 0x00,                         // Reserved2
            0x36, 0x00, 0x00, 0x00,             // Pixel data offset = 54
            0x28, 0x00, 0x00, 0x00,             // DIB header size = 40
            0x01, 0x00, 0x00, 0x00,             // Width = 1
            0x01, 0x00, 0x00, 0x00,             // Height = 1
            0x01, 0x00,                         // Planes = 1
            0x18, 0x00,                         // Bits per pixel = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = 0 (BI_RGB)
            0x04, 0x00, 0x00, 0x00,             // Image size = 4 bytes (including padding)
            0x13, 0x0B, 0x00, 0x00,             // X pixels per meter (2835)
            0x13, 0x0B, 0x00, 0x00,             // Y pixels per meter (2835)
            0x00, 0x00, 0x00, 0x00,             // Colors used = 0
            0x00, 0x00, 0x00, 0x00,             // Important colors = 0
            0xFF, 0x00, 0x00, 0x00              // Pixel data: blue=255, green=0, red=0, padding=0
        };

        File.WriteAllBytes(inputPath, bmpBytes);

        // Configure PsSaveOptions
        PsSaveOptions options = new PsSaveOptions();
        options.Transparent = true; // example setting

        // Convert BMP to EPS
        try
        {
            PsDocument.SaveImageAsEps(inputPath, outputPath, options);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
