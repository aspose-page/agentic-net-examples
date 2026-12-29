// Title: Save EPS output using file path strings after converting a BMP image with default settings
// Description: Save EPS output using file path strings after converting a BMP image with default settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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

        // Minimal 1x1 red BMP image bytes
        byte[] bmpBytes = new byte[]
        {
            0x42,0x4D,0x3A,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x36,0x00,0x00,0x00,
            0x28,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,0x00,0x18,0x00,
            0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x13,0x0B,0x00,0x00,0x13,0x0B,0x00,0x00,
            0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,
            0x00,0x00,0xFF,0x00 // B,G,R, padding
        };

        // Write BMP file
        File.WriteAllBytes(inputPath, bmpBytes);

        try
        {
            // Convert BMP to EPS using default options
            PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
