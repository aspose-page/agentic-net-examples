// Title: Save EPS generated from a PNG image to a memory stream for further processing
// Description: Save EPS generated from a PNG image to a memory stream for further processing.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        const string pngPath = "input.png";

        // Minimal 1x1 transparent PNG
        byte[] pngBytes = new byte[]
        {
            0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
            0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
            0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
            0x08,0x06,0x00,0x00,0x00,0x1F,0x15,0xC4,
            0x89,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,
            0x54,0x78,0x9C,0x63,0x00,0x01,0x00,0x00,
            0x05,0x00,0x01,0x0D,0x0A,0x2D,0xB4,0x00,
            0x00,0x00,0x00,0x49,0x45,0x4E,0x44,0xAE,
            0x42,0x60,0x82
        };

        // Write PNG to disk
        File.WriteAllBytes(pngPath, pngBytes);

        try
        {
            using (FileStream pngStream = new FileStream(pngPath, FileMode.Open, FileAccess.Read))
            using (MemoryStream epsStream = new MemoryStream())
            {
                // Convert PNG to EPS and write to memory stream
                PsDocument.SaveImageAsEps(pngStream, epsStream, new PsSaveOptions());

                // Ensure the stream is ready for reading
                epsStream.Position = 0;

                Console.WriteLine($"Saved EPS to memory stream, length = {epsStream.Length} bytes");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
