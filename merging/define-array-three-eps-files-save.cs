// Title: Define an array of three EPS files
// Description: Load an EPS file, define an array of three EPS files, and save merged PDF with documented PDF save options.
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
        string firstEpsPath = Path.Combine("data", "sample.eps");

        // Array of three EPS files to merge with the first one
        string[] epsFilesToMerge = new string[]
        {
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEpsPath);

        // Create PDF save options (suppress errors)
        PdfSaveOptions pdfOptions = new PdfSaveOptions(true);

        // Merge the EPS files and save as a single PDF
        string outputPdfPath = "merged.pdf";
        document.MergeToPdf(outputPdfPath, epsFilesToMerge, pdfOptions);

        Console.WriteLine($"Saved {outputPdfPath}");
    }
}
