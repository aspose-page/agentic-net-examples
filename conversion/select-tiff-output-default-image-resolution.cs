// Title: Select TIFF output with default image resolution
// Description: Load a PS file, select TIFF output with default image resolution, and save the rendered TIFF files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        string inputPath = Path.Combine("data", "sample.ps");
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
