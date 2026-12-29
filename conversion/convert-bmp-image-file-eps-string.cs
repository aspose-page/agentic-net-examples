// Title: Convert a BMP image file to EPS using string paths for input
// Description: Convert a BMP image file to EPS using string paths for input and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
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

        // Create a minimal 1x1 red BMP if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] bmpBytes = new byte[]
            {
                // BITMAPFILEHEADER
                0x42, 0x4D,                         // bfType 'BM'
                0x3A, 0x00, 0x00, 0x00,             // bfSize = 58 bytes
                0x00, 0x00,                         // bfReserved1
                0x00, 0x00,                         // bfReserved2
                0x36, 0x00, 0x00, 0x00,             // bfOffBits = 54

                // BITMAPINFOHEADER
                0x28, 0x00, 0x00, 0x00,             // biSize = 40
                0x01, 0x00, 0x00, 0x00,             // biWidth = 1
                0x01, 0x00, 0x00, 0x00,             // biHeight = 1
                0x01, 0x00,                         // biPlanes = 1
                0x18, 0x00,                         // biBitCount = 24
                0x00, 0x00, 0x00, 0x00,             // biCompression = BI_RGB
                0x04, 0x00, 0x00, 0x00,             // biSizeImage = 4
                0x13, 0x0B, 0x00, 0x00,             // biXPelsPerMeter = 2835
                0x13, 0x0B, 0x00, 0x00,             // biYPelsPerMeter = 2835
                0x00, 0x00, 0x00, 0x00,             // biClrUsed = 0
                0x00, 0x00, 0x00, 0x00,             // biClrImportant = 0

                // Pixel data (B, G, R, padding)
                0x00, 0x00, 0xFF, 0x00              // Red pixel
            };

            File.WriteAllBytes(inputPath, bmpBytes);
        }

        try
        {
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
