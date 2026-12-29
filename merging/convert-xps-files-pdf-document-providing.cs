// Title: Convert XPS files to a PDF document
// Description: Convert XPS files to a PDF document, providing an array of file paths and using default Flate compression.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Input XPS files (relative paths)
        string[] xpsFiles = { "data/sample.xps", "data/sample.alt.xps" };
        // Output PDF file
        string outputPdf = "merged.pdf";

        // Load the first XPS document
        XpsDocument firstDoc = new XpsDocument(xpsFiles[0]);

        // Prepare PDF save options (default Flate compression)
        PdfSaveOptions options = new PdfSaveOptions();

        // Files to merge (exclude the first one already loaded)
        string[] filesToMerge = new string[] { xpsFiles[1] };

        // Merge the XPS files and save as a single PDF
        firstDoc.MergeToPdf(filesToMerge, outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
