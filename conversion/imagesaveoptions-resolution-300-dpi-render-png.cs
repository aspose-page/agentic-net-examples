// Title: Set ImageSaveOptions
// Description: Load a PS file, set ImageSaveOptions.Resolution to 300 DPI, and render a PNG file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        string outputDir = ".";
        string fileNameTemplate = "output_page_{0}.png";

        // Load the PostScript document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options with 300 DPI resolution
        ImageSaveOptions options = new ImageSaveOptions();
        options.Resolution = 300f;

        // Render the document pages to PNG files
        document.SaveAsImage(options, outputDir, fileNameTemplate);

        // Confirmation output
        string firstOutput = Path.Combine(outputDir, "output_page_0.png");
        Console.WriteLine($"Saved {firstOutput}");
    }
}
