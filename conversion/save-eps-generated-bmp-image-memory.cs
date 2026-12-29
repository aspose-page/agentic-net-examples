// Title: Save EPS generated from a BMP image to a memory stream for further processing
// Description: Save EPS generated from a BMP image to a memory stream for further processing.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        // BMP byte array for a 1x1 red pixel image (24-bit)
        byte[] bmpBytes = new byte[]
        {
            0x42,0x4D,
            0x3A,0x00,0x00,0x00,
            0x00,0x00,
            0x00,0x00,
            0x36,0x00,0x00,0x00,
            0x28,0x00,0x00,0x00,
            0x01,0x00,0x00,0x00,
            0x01,0x00,0x00,0x00,
            0x01,0x00,
            0x18,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            0x00,0x00,0x00,0x00,
            // Pixel data (B, G, R) + padding to 4-byte boundary
            0x00,0x00,0xFF,0x00
        };

        using (var bmpStream = new MemoryStream(bmpBytes))
        {
            using (var epsStream = new MemoryStream())
            {
                var saveOptions = new PsSaveOptions();
                PsDocument.SaveImageAsEps(bmpStream, epsStream, saveOptions);

                // Example of further processing: write EPS to a file
                string epsPath = "output.eps";
                File.WriteAllBytes(epsPath, epsStream.ToArray());
                Console.WriteLine($"Saved {epsPath}");
            }
        }
    }
}
