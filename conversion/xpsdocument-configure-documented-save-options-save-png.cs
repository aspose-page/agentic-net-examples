// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save PNG output using PngSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputDir = ".";
        string fileNameTemplate = "output_{0}_{1}.png";

        // Load XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Configure PNG save options
        PngSaveOptions options = new PngSaveOptions
        {
            SmoothingMode = SmoothingMode.HighQuality,
            Resolution = 300,
            // PageNumbers = new int[] { 1, 2 } // optional: specify pages to render
        };

        // Save each page as PNG image files
        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved PNG images using template '{fileNameTemplate}' in '{outputDir}'.");
    }
}
