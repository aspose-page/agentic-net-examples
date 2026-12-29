// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, enable ConvertFontsToTTF in save options, and save PDF output using PdfSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        string outputPath = "output.pdf";

        // Create a simple XPS document and save it to a file
        var tempDoc = new XpsDocument();
        tempDoc.Save(inputPath);

        // Load the XPS document from the file
        var document = new XpsDocument(inputPath);

        // Configure PDF save options with ConvertFontsToTTF enabled
        var options = new PdfSaveOptions();
        options.ConvertFontsToTTF = true;

        // Save as PDF
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
