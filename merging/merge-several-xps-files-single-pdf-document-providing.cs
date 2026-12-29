// Title: Merge several XPS files into a single PDF document
// Description: Merge several XPS files into a single PDF document, providing an array of XPS file paths for content.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Prepare sample XPS files
        string[] xpsFiles = { "doc1.xps", "doc2.xps", "doc3.xps" };
        foreach (string file in xpsFiles)
        {
            var doc = new XpsDocument();
            doc.Save(file);
        }

        // Merge XPS files into a single PDF
        string outputPdf = "merged.pdf";
        var options = new PdfSaveOptions();

        // Load the first XPS document (required to invoke instance method)
        var baseDoc = new XpsDocument(xpsFiles[0]);

        try
        {
            baseDoc.MergeToPdf(xpsFiles, outputPdf, options);
            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
