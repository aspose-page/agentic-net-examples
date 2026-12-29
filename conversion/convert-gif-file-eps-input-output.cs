// Title: Convert a GIF file to EPS using input
// Description: Convert a GIF file to EPS using input and output streams with default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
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
        string inputPath = "input.gif";
        string outputPath = "output.eps";

        if (!File.Exists(inputPath))
        {
            byte[] gifData = new byte[]
            {
                0x47,0x49,0x46,0x38,0x39,0x61, // Header "GIF89a"
                0x01,0x00,0x01,0x00,         // Width=1, Height=1
                0x80,0x00,0x00,               // GCT follows, 2 colors, background index 0
                0x00,0x00,0x00,               // Color #0 = black
                0xFF,0xFF,0xFF,               // Color #1 = white
                0x21,0xF9,0x04,0x01,0x00,0x00,0x00,0x00, // Graphic Control Extension
                0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00, // Image Descriptor
                0x02,0x02,0x44,0x01,0x00, // Image Data
                0x3B // Trailer
            };
            File.WriteAllBytes(inputPath, gifData);
        }

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, new PsSaveOptions());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
