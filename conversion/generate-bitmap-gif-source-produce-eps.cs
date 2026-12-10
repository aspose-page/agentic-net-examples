// Title: Generate a Bitmap from a GIF source
// Description: Generate a Bitmap from a GIF source and produce EPS file using custom PsSaveOptions and an output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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

        // Minimal 1x1 GIF data
        byte[] gifData = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61, // GIF89a
            0x01,0x00,0x01,0x00, // Width=1, Height=1
            0x80,0x00,0x00, // GCT follows, 2 colors
            0x00,0x00,0x00, // Black
            0xFF,0xFF,0xFF, // White
            0x21,0xF9,0x04,0x01,0x00,0x00,0x00,0x00, // Graphic Control Extension
            0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00, // Image Descriptor
            0x02,0x02,0x44,0x01,0x00, // Image Data
            0x3B // Trailer
        };

        // Write GIF file
        File.WriteAllBytes(inputPath, gifData);

        // Configure EPS save options
        PsSaveOptions options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS;

        try
        {
            using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsDocument.SaveImageAsEps(inStream, outStream, options);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
