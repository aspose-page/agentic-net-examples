// Title: Provide an array of XPS file paths
// Description: Provide an array of XPS file paths and merge them into a PDF document with custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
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
        string dataDir = "data";
        string[] xpsFiles = new[]
        {
            Path.Combine(dataDir, "sample.xps"),
            Path.Combine(dataDir, "sample.alt.xps")
        };

        // Load the first XPS document
        var document = new XpsDocument(xpsFiles[0]);

        // Set custom page size for the active page
        document.Page.Width = 650f;
        document.Page.Height = 900f;

        // Files to merge (excluding the first one already loaded)
        string[] filesToMerge = new[] { xpsFiles[1] };

        // PDF save options (default)
        var pdfOptions = new PdfSaveOptions();

        // Output PDF path
        string outputPdf = "merged_custom.pdf";

        // Merge XPS files and save as PDF
        document.MergeToPdf(filesToMerge, outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
