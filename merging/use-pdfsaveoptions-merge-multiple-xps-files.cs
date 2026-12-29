// Title: Use PdfSaveOptions to merge multiple XPS files into a single PDF document with default Fla
// Description: Use PdfSaveOptions to merge multiple XPS files into a single PDF document with default Flate compression.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create sample XPS files to merge
        string doc1Path = "doc1.xps";
        string doc2Path = "doc2.xps";

        var doc1 = new XpsDocument();
        doc1.Save(doc1Path);

        var doc2 = new XpsDocument();
        doc2.Save(doc2Path);

        // Load the first XPS document
        var document = new XpsDocument(doc1Path);

        // Files to merge with the first document
        string[] filesToMerge = new string[] { doc2Path };

        // PdfSaveOptions with default Flate compression (no changes needed)
        var options = new PdfSaveOptions();

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Merge XPS files into a single PDF
        document.MergeToPdf(filesToMerge, outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
