// Title: Convert a GIF image to EPS without requesting font embedding
// Description: Convert a GIF image to EPS without requesting font embedding, and save the EPS file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a minimal 1x1 GIF image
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

        string inputPath = "input.gif";
        string outputPath = "output.eps";

        // Write the GIF to disk
        File.WriteAllBytes(inputPath, gifData);

        // Set save options: do not embed fonts
        var saveOptions = new PsSaveOptions();
        saveOptions.EmbedFonts = false;

        try
        {
            // Convert GIF to EPS
            PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
