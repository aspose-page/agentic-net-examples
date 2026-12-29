// Title: Create a PDF from six EPS files
// Description: Create a PDF from six EPS files, specifying custom page size of 800x1100 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Paths to EPS files (use available samples, repeat to reach six files)
        string firstEps = Path.Combine("data", "sample.eps");
        string[] otherEps = new string[]
        {
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        // Create PsDocument from the first EPS file
        PsDocument document = new PsDocument(firstEps);

        // Create PDF save options with custom page size 800x1100 points
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(800, 1100));

        // Merge all EPS files into a single PDF
        string outputPdf = "merged_output.pdf";
        document.MergeToPdf(outputPdf, otherEps, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
