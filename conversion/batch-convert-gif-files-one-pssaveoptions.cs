// Title: Batch convert GIF files using one PsSaveOptions configuration
// Description: Batch convert GIF files using one PsSaveOptions configuration and the stream overload of SaveImageToEps for all files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create sample GIF files (1x1 pixel transparent GIF)
        byte[] gifData = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61,0x01,0x00,0x01,0x00,
            0x80,0x00,0x00,0x00,0x00,0x00,0xFF,0xFF,0xFF,0x21,
            0xF9,0x04,0x01,0x00,0x00,0x00,0x00,0x2C,0x00,0x00,
            0x00,0x00,0x01,0x00,0x01,0x00,0x00,0x02,0x02,0x44,
            0x01,0x00,0x3B
        };

        for (int i = 1; i <= 2; i++)
        {
            string gifPath = $"sample{i}.gif";
            File.WriteAllBytes(gifPath, gifData);
        }

        // Configure a single PsSaveOptions instance
        PsSaveOptions options = new PsSaveOptions();
        options.Transparent = true; // example setting

        // Batch convert all GIF files in the current directory to EPS
        string[] gifFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.gif");
        foreach (string gifFile in gifFiles)
        {
            string epsFile = Path.ChangeExtension(gifFile, ".eps");
            using (FileStream input = File.OpenRead(gifFile))
            using (FileStream output = File.Create(epsFile))
            {
                PsDocument.SaveImageAsEps(input, output, options);
            }
            Console.WriteLine($"Converted {gifFile} to {epsFile}");
        }
    }
}
