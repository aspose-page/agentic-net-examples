// Title: With PsDocument
// Description: Load a PS file with PsDocument, enable ConvertFontsToTTF in save options, and save PNG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript file
        string inputPath = Path.Combine("data", "sample.ps");
        // Load the PS document
        PsDocument document = new PsDocument(inputPath);

        // Prepare image save options with ConvertFontsToTTF enabled
        ImageSaveOptions options = new ImageSaveOptions();
        options.ConvertFontsToTTF = true;

        // Output directory for PNG files
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);
        string fileNameTemplate = "page";

        // Save each page as PNG
        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved PNG images to '{outputDir}' using ConvertFontsToTTF.");
    }
}
