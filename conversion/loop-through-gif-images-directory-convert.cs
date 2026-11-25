// Title: Loop through GIF images in a directory
// Description: Loop through GIF images in a directory, convert to EPS using a custom PsSaveOptions instance, and store results.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        // Prepare directories
        string inputDir = "gifs";
        string outputDir = "eps";
        Directory.CreateDirectory(inputDir);
        Directory.CreateDirectory(outputDir);

        // Create sample GIF files if none exist
        string[] sampleNames = { "sample1.gif", "sample2.gif", "sample3.gif" };
        byte[] minimalGif = new byte[]
        {
            0x47,0x49,0x46,0x38,0x39,0x61,0x01,0x00,0x01,0x00,0x80,0x00,0x00,
            0x00,0x00,0x00,0xFF,0xFF,0xFF,0x21,0xF9,0x04,0x01,0x00,0x00,0x00,
            0x00,0x2C,0x00,0x00,0x00,0x00,0x01,0x00,0x01,0x00,0x00,0x02,0x02,
            0x44,0x01,0x00,0x3B
        };

        foreach (var name in sampleNames)
        {
            string path = Path.Combine(inputDir, name);
            if (!File.Exists(path))
            {
                File.WriteAllBytes(path, minimalGif);
            }
        }

        // Prepare custom PsSaveOptions
        PsSaveOptions options = new PsSaveOptions();
        options.Transparent = true; // example custom setting

        // Process each GIF
        foreach (string gifPath in Directory.GetFiles(inputDir, "*.gif"))
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(gifPath);
            string epsPath = Path.Combine(outputDir, fileNameWithoutExt + ".eps");

            try
            {
                PsDocument.SaveImageAsEps(gifPath, epsPath, options);
                Console.WriteLine($"Saved {epsPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
