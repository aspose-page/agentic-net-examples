// Title: Define an array of two EPS files
// Description: Load an EPS file, define an array of two EPS files, and save merged PDF with documented PDF save options.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Path to the first EPS file
        string firstEps = Path.Combine("data", "sample.eps");

        // Array of other EPS files to merge
        string[] epsFilesToMerge = new string[]
        {
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Create PDF save options (suppress errors)
        PdfSaveOptions pdfOptions = new PdfSaveOptions(true);

        // Merge the EPS files and save as PDF
        document.MergeToPdf(outputPdf, epsFilesToMerge, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
