// Title: Create a PsSaveOptions object
// Description: Create a PsSaveOptions object, keep defaults, and apply it while converting a GIF stream to EPS stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Minimal 1x1 pixel GIF data
        byte[] gifData = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61, // GIF89a header
            0x01,0x00,0x01,0x00, // width=1, height=1
            0x80,0x00,0x00, // GCT follows, 2 colors
            0x00,0x00,0x00, // color #0: black
            0xFF,0xFF,0xFF, // color #1: white
            0x21,0xF9,0x04,0x01,0x00,0x00,0x00,0x00, // Graphic Control Extension
            0x2C,0x00,0x00,0x00,0x00, // Image Descriptor
            0x01,0x00,0x01,0x00,0x00,
            0x02,0x02,0x44,0x01,0x00, // Image Data
            0x3B // Trailer
        };

        // Prepare input GIF stream
        using (var inputStream = new MemoryStream(gifData))
        {
            // Output EPS file path
            string outputPath = "output.eps";

            // Create output file stream
            using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Create default save options
                var options = new PsSaveOptions();

                // Convert GIF to EPS
                PsDocument.SaveImageAsEps(inputStream, outputStream, options);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
