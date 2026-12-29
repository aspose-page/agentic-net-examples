// Title: Load a GIF image from a file path
// Description: Load a GIF image from a file path and convert to EPS with custom PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS;
using AsposeColor = Aspose.Page.Drawing.Color;

class Program
{
    static void Main()
    {
        // Create a minimal 1x1 GIF image file
        string inputPath = "input.gif";
        byte[] gifData = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61, // GIF89a header
            0x01,0x00,0x01,0x00, // Width=1, Height=1
            0x80,0x00,0x00, // GCT follows, 2 colors
            0x00,0x00,0x00, // Color #0: black
            0xFF,0xFF,0xFF, // Color #1: white
            0x21,0xF9,0x04,0x01,0x00,0x00,0x00,0x00, // Graphic Control Extension
            0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00, // Image Descriptor
            0x02,0x02,0x44,0x01,0x00, // Image Data
            0x3B // Trailer
        };
        File.WriteAllBytes(inputPath, gifData);

        // Prepare output EPS path
        string outputPath = "output.eps";

        // Configure PS/EPS save options
        PsSaveOptions options = new PsSaveOptions
        {
            SaveFormat = PsSaveFormat.EPS,
            Transparent = true,
            BackgroundColor = AsposeColor.FromArgb(System.Drawing.Color.White.ToArgb())
        };

        // Convert GIF to EPS
        try
        {
            PsDocument.SaveImageAsEps(inputPath, outputPath, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
