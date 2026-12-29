// Title: Iterate through a collection of PS files
// Description: Iterate through a collection of PS files, load each, and batch convert to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
        foreach (string inputPath in inputs)
        {
            var psDoc = new PsDocument(inputPath);
            var options = new ImageSaveOptions(Aspose.Page.Drawing.Imaging.ImageFormat.Tiff);
            byte[][] images = psDoc.SaveAsImagesBytes(options);
            for (int i = 0; i < images.Length; i++)
            {
                string outPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    $"{Path.GetFileNameWithoutExtension(inputPath)}_{i}.tiff");
                File.WriteAllBytes(outPath, images[i]);
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
