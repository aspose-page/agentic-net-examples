// Title: Apply ImageSaveOptions
// Description: Load a PS file, apply ImageSaveOptions, and convert to PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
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
        string inputPath = "data/sample.ps";
        PsDocument document = new PsDocument(inputPath);
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outputPath = Path.GetFullPath($"output_page{i}.png");
            File.WriteAllBytes(outputPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
