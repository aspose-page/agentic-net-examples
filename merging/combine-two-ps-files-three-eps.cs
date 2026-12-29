// Title: Combine two PS files
// Description: Combine two PS files and three EPS files into a single PDF using PsDocument.MergeToPdf without custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPdf = "merged.pdf";

        // Prepare extra EPS file to have three EPS inputs
        string extraEps = "extra.eps";
        File.Copy("data/sample.eps", extraEps, true);

        // Files to merge: second PS file and three EPS files
        string[] filesForMerge = new string[]
        {
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps",
            extraEps
        };

        // Create the first PS document
        PsDocument firstDoc = new PsDocument("data/sample.ps");

        // Initialize PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Merge to PDF
        firstDoc.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
