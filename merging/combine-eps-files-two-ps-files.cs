// Title: Combine EPS files
// Description: Combine EPS files and two PS files into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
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
        string outputPath = "merged.pdf";
        try
        {
            // First document (EPS)
            var firstDoc = new PsDocument("data/sample.eps");

            // Files to merge: another EPS and two PS files
            string[] filesForMerge = new string[]
            {
                "data/sample.alt.eps",
                "data/sample.ps",
                "data/sample.alt.ps"
            };

            // PDF save options (suppress errors)
            var options = new PdfSaveOptions(true);

            // Merge and save to PDF
            firstDoc.MergeToPdf(outputPath, filesForMerge, options);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
