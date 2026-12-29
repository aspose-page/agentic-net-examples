// Title: Using PsDocument
// Description: Load an EPS file using PsDocument, configure ImageSaveOptions, and save as BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.eps");
        string outputDir = ".";
        string fileNameTemplate = "output";

        var document = new PsDocument(inputPath);
        var options = new ImageSaveOptions();
        options.ImageFormat = ImageFormat.Bmp;

        document.SaveAsImage(options, outputDir, fileNameTemplate);

        string outputPath = Path.Combine(outputDir, "output0.bmp");
        Console.WriteLine($"Saved {outputPath}");
    }
}
