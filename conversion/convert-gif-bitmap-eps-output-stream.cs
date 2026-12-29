// Title: Convert a GIF Bitmap to EPS using an output stream together with a custom PsSaveOptions
// Description: Convert a GIF Bitmap to EPS using an output stream together with a custom PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Minimal 1x1 pixel GIF (black)
        byte[] gifBytes = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61,0x01,0x00,0x01,0x00,0x80,0x00,0x00,
            0x00,0x00,0x00,0xFF,0xFF,0xFF,0x21,0xF9,0x04,0x01,0x00,0x00,0x00,
            0x00,0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00,0x02,0x02,
            0x44,0x01,0x00,0x3B
        };

        string outputPath = "output.eps";

        // Prepare input GIF stream
        using (var inputStream = new MemoryStream(gifBytes))
        // Prepare output EPS stream
        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Configure save options for EPS
            var options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS;
            options.Transparent = true; // example custom option

            // Convert GIF image to EPS using streams
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
