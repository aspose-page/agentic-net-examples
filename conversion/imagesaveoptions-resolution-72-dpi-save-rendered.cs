// Title: Set ImageSaveOptions
// Description: Load a PS file, set ImageSaveOptions.Resolution to 72 DPI, and save the rendered PNG output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        string outputPath = "output.png";

        PsDocument document = new PsDocument(inputPath);

        ImageSaveOptions options = new ImageSaveOptions();
        options.Resolution = 72f;
        options.ImageFormat = Aspose.Page.Drawing.Imaging.ImageFormat.Png;

        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        if (imagesBytes.Length > 0)
        {
            File.WriteAllBytes(outputPath, imagesBytes[0]);
            Console.WriteLine($"Saved {outputPath}");
        }
        else
        {
            Console.WriteLine("No images were generated.");
        }
    }
}
