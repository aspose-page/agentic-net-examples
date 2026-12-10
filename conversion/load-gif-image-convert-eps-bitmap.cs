// Title: Load GIF image
// Description: Load GIF image, convert to EPS using Bitmap source overload, and place EPS output into a designated folder.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        // Create a minimal 1x1 GIF image
        string inputGifPath = "input.gif";
        byte[] gifBytes = new byte[]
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
        File.WriteAllBytes(inputGifPath, gifBytes);

        // Define output EPS path
        string outputEpsPath = "output.eps";

        // Create save options (default)
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Convert GIF to EPS using the file path overload
        PsDocument.SaveImageAsEps(inputGifPath, outputEpsPath, saveOptions);

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
