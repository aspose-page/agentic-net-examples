// Title: Instantiate PsSaveOptions
// Description: Instantiate PsSaveOptions and use it for GIF to EPS conversion using input and output streams.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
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
        // Minimal 1x1 pixel GIF (black)
        byte[] gifData = new byte[]
        {
            0x47, 0x49, 0x46, 0x38, 0x39, 0x61, // Header: GIF89a
            0x01, 0x00, 0x01, 0x00, // Logical Screen Width & Height: 1x1
            0x80, 0x00, 0x00, // GCT follows, 2 colors, background index 0
            0x00, 0x00, 0x00, // Color #0: black
            0xFF, 0xFF, 0xFF, // Color #1: white
            0x21, 0xF9, 0x04, 0x01, 0x00, 0x00, 0x00, 0x00, // Graphic Control Extension
            0x2C, // Image Descriptor
            0x00, 0x00, 0x00, 0x00, // Left, Top
            0x01, 0x00, 0x01, 0x00, // Width, Height
            0x00, // No local color table, no interlace
            0x02, // LZW Minimum Code Size
            0x02, // Block Size
            0x44, 0x01, // Image Data
            0x00, // Block Terminator
            0x3B // Trailer
        };

        try
        {
            using (var inputStream = new MemoryStream(gifData))
            using (var outputStream = new MemoryStream())
            {
                // Instantiate PsSaveOptions (default settings)
                var saveOptions = new PsSaveOptions();

                // Convert GIF (input stream) to EPS (output stream)
                PsDocument.SaveImageAsEps(inputStream, outputStream, saveOptions);

                // Write EPS data to a file in the current directory
                outputStream.Position = 0;
                const string outPath = "output.eps";
                using (var file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    outputStream.CopyTo(file);
                }

                Console.WriteLine($"Saved {outPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
