// Title: Load a BMP image from a file path string
// Description: Load a BMP image from a file path string and convert to EPS using default PsSaveOptions.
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
            0x42, 0x4D,                         // Signature "BM"
            0x3A, 0x00, 0x00, 0x00,             // File size = 58 bytes
            0x00, 0x00,                         // Reserved1
            0x00, 0x00,                         // Reserved2
            0x36, 0x00, 0x00, 0x00,             // Offset to pixel data = 54

            0x28, 0x00, 0x00, 0x00,             // DIB header size = 40
            0x01, 0x00, 0x00, 0x00,             // Width = 1
            0x01, 0x00, 0x00, 0x00,             // Height = 1
            0x01, 0x00,                         // Planes = 1
            0x18, 0x00,                         // Bits per pixel = 24
            0x00, 0x00, 0x00, 0x00,             // Compression = 0 (BI_RGB)
            0x04, 0x00, 0x00, 0x00,             // Image size = 4 bytes (including padding)
            0x00, 0x00, 0x00, 0x00,             // X pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Y pixels per meter
            0x00, 0x00, 0x00, 0x00,             // Colors used
            0x00, 0x00, 0x00, 0x00,             // Important colors

            0xFF, 0xFF, 0xFF, 0x00              // Pixel data: white (B,G,R) + padding
        };

        try
        {
            File.WriteAllBytes(bmpPath, bmpBytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write BMP file: {ex.Message}");
            throw;
        }

        try
        {
            PsDocument.SaveImageAsEps(bmpPath, epsPath, new PsSaveOptions());
            Console.WriteLine($"Saved {epsPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed: {ex.Message}");
            throw;
        }
    }
}
