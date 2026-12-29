// Title: Provide an array of XPS file paths
// Description: Provide an array of XPS file paths and merge them into a single PDF document using default compression.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create first XPS file
        var doc1 = new XpsDocument();
        doc1.Save("doc1.xps");

        // Create second XPS file
        var doc2 = new XpsDocument();
        doc2.Save("doc2.xps");

        // Load the first XPS document
        var document = new XpsDocument("doc1.xps");

        // Prepare array of XPS files to merge (excluding the first one already loaded)
        string[] filesToMerge = new string[] { "doc2.xps" };

        // Use default PDF save options
        var pdfOptions = new PdfSaveOptions();

        // Merge XPS files into a single PDF
        document.MergeToPdf(filesToMerge, "merged.pdf", pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
