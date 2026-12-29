// Title: Merge several XPS files into a single PDF document using default Flate compression
// Description: Merge several XPS files into a single PDF document using default Flate compression and the default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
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

        // Load the first XPS as the base document
        var baseDoc = new XpsDocument("doc1.xps");

        // Files to merge with the base document
        string[] filesToMerge = new string[] { "doc2.xps" };

        // Default PDF save options (Flate compression, default page size)
        var pdfOptions = new PdfSaveOptions();

        // Merge to PDF
        baseDoc.MergeToPdf(filesToMerge, "merged.pdf", pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
