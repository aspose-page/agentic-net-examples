// Title: Add an array of three EPS paths
// Description: Load an EPS file, add an array of three EPS paths, and save merged PDF with documented PDF save options.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Load the first EPS file
        string firstEpsPath = Path.Combine("data", "sample.eps");
        PsDocument document = new PsDocument(firstEpsPath);

        // Array of three EPS files to merge with the first one
        string[] epsToMerge = new string[]
        {
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        // PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Output PDF path
        string outputPdfPath = "merged.pdf";

        // Merge the EPS files and save as PDF
        document.MergeToPdf(outputPdfPath, epsToMerge, options);

        Console.WriteLine($"Saved {outputPdfPath}");
    }
}
