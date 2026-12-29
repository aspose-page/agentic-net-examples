// Title: Combine two EPS files
// Description: Combine two EPS files and PS files into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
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
        string eps1 = Path.Combine("data", "sample.eps");
        string eps2 = Path.Combine("data", "sample.alt.eps");
        string ps1 = Path.Combine("data", "sample.ps");
        string ps2 = Path.Combine("data", "sample.alt.ps");

        // Output PDF
        string outputPdf = "merged.pdf";

        // Create the first document (using the first EPS file)
        PsDocument document = new PsDocument(eps1);

        // Files to merge with the first document
        string[] filesForMerge = new string[] { eps2, ps1, ps2 };

        // PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge and save as PDF
        document.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
