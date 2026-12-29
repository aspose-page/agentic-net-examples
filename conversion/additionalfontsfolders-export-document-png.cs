// Title: Set AdditionalFontsFolders
// Description: Load an XPS file, set AdditionalFontsFolders, and export the document as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        XpsDocument document = new XpsDocument(inputPath, new XpsLoadOptions());

        var options = new PngSaveOptions
        {
            SmoothingMode = SmoothingMode.HighQuality,
            Resolution = 300,
            PageNumbers = new[] { 1, 2 },
            AdditionalFontsFolders = new[] { "data" }
        };

        string outDir = ".";
        string fileNameTemplate = "page";

        document.SaveAsImage(options, outDir, fileNameTemplate);
        Console.WriteLine($"Saved PNG images to {Path.GetFullPath(outDir)}");
    }
}
