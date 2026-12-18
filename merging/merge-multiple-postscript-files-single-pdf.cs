// Title: Merge multiple PostScript files into a single PDF document using PdfSaveOptions with the d
// Description: Merge multiple PostScript files into a single PDF document using PdfSaveOptions with the default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Input PostScript files (ensure they exist in the data folder)
        string firstFile = "data/sample.ps";
        string[] otherFiles = { "data/sample.alt.ps", "data/sample.eps" };

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Create the first document
        PsDocument document = new PsDocument(firstFile);

        // Create PDF save options with default page size
        PdfSaveOptions options = new PdfSaveOptions();

        // Merge the documents into a single PDF
        document.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
