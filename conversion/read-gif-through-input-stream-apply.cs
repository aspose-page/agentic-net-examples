// Title: Read a GIF through an input stream
// Description: Read a GIF through an input stream, apply EPS save options, and persist the EPS output stream.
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
        // Minimal 1x1 pixel GIF data
        byte[] gifData = new byte[]
        {
            0x47, 0x49, 0x46, 0x38, 0x39, 0x61, // Header: GIF89a
            0x01, 0x00, 0x01, 0x00, // Logical Screen Width & Height: 1x1
            0x80, 0x00, 0x00, // GCT follows, 2 colors, background index 0
            0x00, 0x00, 0x00, // Color #0: black
            0xFF, 0xFF, 0xFF, // Color #1: white
            0x21, 0xF9, 0x04, 0x01, 0x00, 0x00, 0x00, 0x00, // Graphic Control Extension
            0x2C, 0x00, 0x00, 0x00, 0x00, // Image Descriptor (left, top, width, height)
            0x01, 0x00, 0x01, 0x00,
            0x00, // No local color table, no interlace
            0x02, 0x02, 0x44, 0x01, 0x00, // Image Data
            0x3B // Trailer
        };

        string inputPath = "input.gif";
        File.WriteAllBytes(inputPath, gifData);

        string outputPath = "output.eps";

        using (FileStream inputStream = File.OpenRead(inputPath))
        using (MemoryStream epsStream = new MemoryStream())
        {
            var saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(inputStream, epsStream, saveOptions);
            File.WriteAllBytes(outputPath, epsStream.ToArray());
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
