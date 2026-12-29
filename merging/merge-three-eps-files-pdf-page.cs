// Title: Merge three EPS files into a PDF with page size of 595x842 points
// Description: Merge three EPS files into a PDF with page size of 595x842 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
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
        // Input EPS files
        string firstEps = Path.Combine("data", "sample.eps");
        string secondEps = Path.Combine("data", "sample.alt.eps");
        string thirdEps = "temp3.eps";

        // Ensure the third file exists by copying one of the existing samples
        File.Copy(secondEps, thirdEps, true);

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Create PDF save options with required page size (595x842 points)
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(595, 842));

        // Merge the remaining EPS files into a single PDF
        document.MergeToPdf(outputPdf, new[] { secondEps, thirdEps }, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
