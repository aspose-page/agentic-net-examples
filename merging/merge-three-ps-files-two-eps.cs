// Title: Merge three PS files
// Description: Merge three PS files and two EPS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input files
        string firstPs = Path.Combine("data", "sample.ps");
        string[] filesForMerge = new string[]
        {
            Path.Combine("data", "sample.alt.ps"),
            Path.Combine("data", "sample.ps"),          // third PS (duplicate)
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        // Output PDF
        string outputPdf = "merged.pdf";

        // Create PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge and save to PDF
        PsDocument document = new PsDocument(firstPs);
        document.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
