// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save PDF output using PdfSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        string inputPath = "input.xps";
        string outputPath = "output.pdf";

        // Create a simple XPS document and save it
        var doc = new XpsDocument();
        doc.Save(inputPath);

        // Load the XPS document
        var loadedDoc = new XpsDocument(inputPath);

        // Configure PDF save options
        var options = new PdfSaveOptions
        {
            JpegQualityLevel = 100,
            ImageCompression = PdfImageCompression.Jpeg,
            TextCompression = PdfTextCompression.Flate
        };

        // Save as PDF
        loadedDoc.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
