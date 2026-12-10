// Title: Convert XPS files to a PDF document
// Description: Convert XPS files to a PDF document, providing an array of file paths and using default Flate compression.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create sample XPS files to ensure they exist
        string[] sampleXps = { "sample1.xps", "sample2.xps" };
        foreach (var path in sampleXps)
        {
            var doc = new XpsDocument();
            doc.Save(path);
        }

        // Convert the XPS files to a single PDF using default Flate compression
        string outputPdf = "merged.pdf";
        var options = new PdfSaveOptions(); // defaults use Flate text compression
        var converter = new XpsDocument();
        converter.MergeToPdf(sampleXps, outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
