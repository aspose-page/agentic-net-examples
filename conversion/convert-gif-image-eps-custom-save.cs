// Title: Convert a GIF image to EPS with custom save options
// Description: Convert a GIF image to EPS with custom save options and save the EPS file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a minimal 1x1 GIF image (transparent)
        byte[] gifBytes = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61,0x01,0x00,0x01,0x00,0x80,0x00,0x00,
            0x00,0x00,0x00,0xFF,0xFF,0xFF,0x21,0xF9,0x04,0x01,0x00,0x00,0x00,
            0x00,0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00,0x02,0x02,
            0x44,0x01,0x00,0x3B
        };

        string inputPath = "input.gif";
        string outputPath = "output.eps";

        // Write the GIF to disk
        File.WriteAllBytes(inputPath, gifBytes);

        // Configure save options
        var saveOptions = new PsSaveOptions();
        saveOptions.Transparent = true;
        saveOptions.BackgroundColor = Color.FromArgb(-1); // White (0xFFFFFFFF)

        // Convert GIF to EPS
        PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
