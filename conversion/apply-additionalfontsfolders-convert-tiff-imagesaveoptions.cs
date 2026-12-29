// Title: Apply AdditionalFontsFolders
// Description: Load an XPS document, apply AdditionalFontsFolders, and convert to TIFF using ImageSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, tiff, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        var document = new XpsDocument(inputPath);

        string fontsFolder = "fonts";
        Directory.CreateDirectory(fontsFolder);

        var options = new TiffSaveOptions
        {
            SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality,
            Resolution = 300,
            AdditionalFontsFolders = new string[] { fontsFolder }
        };

        string outDir = ".";
        string fileNameTemplate = "sample_{0}.tiff";

        document.SaveAsImage(options, outDir, fileNameTemplate);

        Console.WriteLine($"Saved TIFF images to {Path.GetFullPath(outDir)}");
    }
}
