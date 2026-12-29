// Title: Load first PS file with PsDocument
// Description: Load first PS file with PsDocument, add an array of three additional PS paths, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript files (first file and additional files to merge)
        string firstPs = "data/sample.ps";
        string[] additionalPs = new string[]
        {
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Load the first PS document
        PsDocument document = new PsDocument(firstPs);

        // Create PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge the additional PS files and save as PDF
        document.MergeToPdf(outputPdf, additionalPs, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
