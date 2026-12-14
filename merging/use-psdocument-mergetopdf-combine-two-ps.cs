// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine two PS files and five EPS files into a PDF, using default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // First PostScript file
        string firstPs = "data/sample.ps";

        // Files to merge: one additional PS and five EPS files
        string[] filesForMerge = new[]
        {
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.eps"
        };

        // Load the first PS document
        PsDocument document = new PsDocument(firstPs);

        // Merge all files into a single PDF using default page size
        PdfSaveOptions options = new PdfSaveOptions();
        document.MergeToPdf("merged.pdf", filesForMerge, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
