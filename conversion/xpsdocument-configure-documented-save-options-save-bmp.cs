// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save BMP output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        var document = new XpsDocument(inputPath, new XpsLoadOptions());

        var options = new BmpSaveOptions
        {
            SmoothingMode = SmoothingMode.HighQuality,
            Resolution = 300,
            PageNumbers = new[] { 1, 2, 3, 4, 5, 6 }
        };

        string outputDir = ".";
        string fileNameTemplate = "sample_page";

        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved BMP images using template '{fileNameTemplate}' in directory '{Path.GetFullPath(outputDir)}'");
    }
}
