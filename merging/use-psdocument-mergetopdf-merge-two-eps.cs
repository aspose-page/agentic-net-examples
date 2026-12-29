// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to merge two EPS files and one PS file into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Paths to input files (relative to the current working directory)
        string firstInput = "data/sample.ps";
        string[] otherInputs = new string[]
        {
            "data/sample.alt.eps",
            "data/sample.eps"
        };

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create the first PsDocument
        PsDocument document = new PsDocument(firstInput);

        // Create PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge the documents into a single PDF
        document.MergeToPdf(outputPdf, otherInputs, options);

        // Confirmation message
        Console.WriteLine($"Saved {outputPdf}");
    }
}
