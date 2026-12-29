// Title: Initialize default PsSaveOptions
// Description: Initialize default PsSaveOptions and apply them to convert a BMP image to EPS with standard settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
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
        string bmpPath = "input.bmp";
        string epsPath = "output.eps";

        // Create a minimal 1x1 white BMP file
        byte[] bmpBytes = new byte[]
        {
            0x42, 0x4D,                         // Signature 'BM'
            0x3A, 0x00, 0x00, 0x00,             // File size = 58 bytes
            0x00, 0x00,                         // Reserved1
            0x00, 0x00,                         // Reserved2
            0x36, 0x00, 0x00, 0x00,             // Offset to pixel data = 54
            0x28, 0x00, 0x00, 0x00,             // DIB header size = 40
            0x01, 0x00, 0x00, 0x00,             // Width = 1
            0x01, 0x00, 0x00, 0x00,             // Height = 1
            0x01, 0x00,                         // Planes = 1
            0x18, 0x00,                         // Bits per pixel = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = BI_RGB
            0x00, 0x00, 0x00, 0x00,             // Image size (can be 0 for BI_RGB)
            0x00, 0x00, 0x00, 0x00,             // X pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Y pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Colors used
            0x00, 0x00, 0x00, 0x00,             // Important colors
            0xFF, 0xFF, 0xFF,                   // Pixel data (B, G, R) = white
            0x00                                // Padding to 4-byte boundary
        };

        File.WriteAllBytes(bmpPath, bmpBytes);

        // Initialize default PsSaveOptions
        PsSaveOptions options = new PsSaveOptions();

        // Convert BMP to EPS
        try
        {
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
