// Title: Set image resolution to 150 DPI
// Description: Load an EPS file, set image resolution to 150 DPI, and save the rendered PNG image.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputPath = Path.Combine("data", "sample.eps");
        var document = new PsDocument(inputPath);

        var options = new ImageSaveOptions(ImageFormat.Png);
        options.Resolution = 150f;

        string outputDir = ".";
        string fileNameTemplate = "output.png";

        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved {Path.Combine(outputDir, fileNameTemplate)}");
    }
}
