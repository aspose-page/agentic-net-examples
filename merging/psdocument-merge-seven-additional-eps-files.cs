// Title: With PsDocument
// Description: Load EPS file with PsDocument, merge seven additional EPS files listed in a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string firstEps = "data/sample.eps";
        string[] additionalEps = new string[]
        {
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps"
        };
        string outputPdf = "merged_output.pdf";

        try
        {
            PsDocument document = new PsDocument(firstEps);
            PdfSaveOptions options = new PdfSaveOptions();
            document.MergeToPdf(outputPdf, additionalEps, options);
            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
