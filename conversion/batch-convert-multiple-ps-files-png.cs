// Title: Batch convert multiple PS files to PNG while using default ImageSaveOptions settings
// Description: Batch convert multiple PS files to PNG while using default ImageSaveOptions settings.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
        foreach (string inputPath in inputs)
        {
            PsDocument document = new PsDocument(inputPath);
            ImageSaveOptions options = new ImageSaveOptions(); // default settings
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string baseName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = $"{baseName}_page{i}.png";
                File.WriteAllBytes(outputPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
