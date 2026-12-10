// Title: Stream objects for a GIF source
// Description: Create FileStream objects for a GIF source and EPS destination, then invoke SaveImageToEps.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Minimal 1x1 GIF data
        byte[] gifData = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61,0x01,0x00,0x01,0x00,0x80,0x00,0x00,
            0x00,0x00,0x00,0xFF,0xFF,0xFF,0x21,0xF9,0x04,0x01,0x00,0x00,0x00,
            0x00,0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00,0x02,0x02,
            0x44,0x01,0x00,0x3B
        };

        string sourcePath = "source.gif";
        string destPath = "output.eps";

        // Write GIF data to source file
        using (FileStream fs = new FileStream(sourcePath, FileMode.Create, FileAccess.Write))
        {
            fs.Write(gifData, 0, gifData.Length);
        }

        // Open streams for conversion
        using (FileStream sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
        using (FileStream destStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument.SaveImageAsEps(sourceStream, destStream, options);
        }

        Console.WriteLine($"Saved EPS to {destPath}");
    }
}
