// Title: Use PsDocument to open a PS file
// Description: Use PsDocument to open a PS file, merge two more PS files, then save using PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript files (must exist in the data folder)
        string firstFile = "data/sample.ps";
        string[] otherFiles = { "data/sample.alt.ps", "data/sample.eps" };

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Open the first PS document
        PsDocument document = new PsDocument(firstFile);

        // Create PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge the other PS files into the first one and save as PDF
        document.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
