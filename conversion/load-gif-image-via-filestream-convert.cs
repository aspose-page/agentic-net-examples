// Title: Load GIF image via FileStream
// Description: Load GIF image via FileStream, convert to EPS with custom PsSaveOptions, and write EPS to a new FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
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

        // Create a minimal 1x1 pixel GIF if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] gifData = new byte[]
            {
                0x47,0x49,0x46,0x38,0x39,0x61, // GIF89a header
                0x01,0x00,0x01,0x00, // Width=1, Height=1
                0x80,0x00,0x00, // GCT follows, 1 color, background index 0
                0x00,0x00,0x00, // Black color table entry
                0xFF,0xFF,0xFF, // White color table entry
                0x21,0xF9,0x04,0x01,0x00,0x00,0x00,0x00, // Graphic Control Extension
                0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00, // Image Descriptor
                0x02,0x02,0x44,0x01,0x00, // Image Data
                0x3B // Trailer
            };
            File.WriteAllBytes(inputPath, gifData);
        }

        // Prepare save options
        var saveOptions = new PsSaveOptions();
        // Example customizations (optional)
        // saveOptions.Transparent = true;
        // saveOptions.EmbedFonts = true;

        // Convert GIF to EPS using streams
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, saveOptions);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
