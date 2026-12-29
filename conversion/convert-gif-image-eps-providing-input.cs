// Title: Convert a GIF image to EPS by providing input
// Description: Convert a GIF image to EPS by providing input and output file path strings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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

        // Create a minimal 1x1 GIF if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] gifData = new byte[]
            {
                0x47, 0x49, 0x46, 0x38, 0x39, 0x61, // Header: GIF89a
                0x01, 0x00, 0x01, 0x00, // Logical Screen Width & Height: 1x1
                0x80, 0x00, 0x00, // GCT follows, 2 colors, background index 0
                0x00, 0x00, 0x00, // Color #0: black
                0xFF, 0xFF, 0xFF, // Color #1: white
                0x21, 0xF9, 0x04, 0x01, 0x00, 0x00, 0x00, 0x00, // Graphic Control Extension
                0x2C, // Image Descriptor
                0x00, 0x00, 0x00, 0x00, // Image left, top
                0x01, 0x00, 0x01, 0x00, // Image width, height
                0x00, // No local color table, no interlace
                0x02, // LZW minimum code size
                0x02, // Block size
                0x44, 0x01, // Image data
                0x00, // Block terminator
                0x3B // Trailer
            };
            File.WriteAllBytes(inputPath, gifData);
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
