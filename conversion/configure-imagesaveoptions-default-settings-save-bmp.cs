// Title: Configure ImageSaveOptions with default settings
// Description: Load an XPS document, configure ImageSaveOptions with default settings, and save as BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, bmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        string outputDir = ".";
        string fileNameTemplate = "sample_page";

        XpsDocument document = new XpsDocument(inputPath);
        BmpSaveOptions options = new BmpSaveOptions(); // default settings

        document.SaveAsImage(options, outputDir, fileNameTemplate);
        Console.WriteLine($"Saved BMP images using template '{fileNameTemplate}' in directory '{outputDir}'.");
    }
}
