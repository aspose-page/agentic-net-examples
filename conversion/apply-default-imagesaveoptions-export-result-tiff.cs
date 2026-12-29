// Title: Apply default ImageSaveOptions
// Description: Load an EPS file, apply default ImageSaveOptions, and export the result to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        var document = new PsDocument(inputPath);
        var options = new ImageSaveOptions(ImageFormat.Tiff);
        byte[][] images = document.SaveAsImagesBytes(options);
        for (int i = 0; i < images.Length; i++)
        {
            string outputPath = $"output_page{i}.tiff";
            File.WriteAllBytes(outputPath, images[i]);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
