// Title: Set AdditionalFontsFolders
// Description: Load a PS file, set AdditionalFontsFolders, and save the converted image as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.ps");
        string outputDir = ".";
        string fileTemplate = "output";

        // Load the PostScript document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options and set additional fonts folder
        ImageSaveOptions options = new ImageSaveOptions();
        options.AdditionalFontsFolders = new string[] { "." };

        // Convert PS to PNG images
        document.SaveAsImage(options, outputDir, fileTemplate);

        // Assume at least one page was converted; first page file name follows the template with a page index
        string savedPath = Path.Combine(outputDir, fileTemplate + "0.png");
        Console.WriteLine($"Saved {savedPath}");
    }
}
