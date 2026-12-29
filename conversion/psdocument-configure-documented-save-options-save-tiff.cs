// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save TIFF output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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
        string inputPath = "data/sample.ps";
        string outputDir = ".";
        string fileNameTemplate = "output_page";

        // Load the PostScript document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options for TIFF format
        ImageSaveOptions options = new ImageSaveOptions(Aspose.Page.Drawing.Imaging.ImageFormat.Tiff);

        // Save each page of the PS document as a TIFF image
        document.SaveAsImage(options, outputDir, fileNameTemplate);

        Console.WriteLine($"Saved TIFF images to {Path.GetFullPath(outputDir)}");
    }
}
