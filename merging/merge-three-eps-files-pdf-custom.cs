// Title: Merge three EPS files into a PDF
// Description: Merge three EPS files into a PDF, setting custom page size to 800x1000 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        // Prepare input EPS files
        string eps1 = Path.Combine("data", "sample.eps");
        string eps2 = Path.Combine("data", "sample.alt.eps");
        string eps3 = "temp3.eps";

        // Copy an existing EPS to create a third file if it does not exist
        if (!File.Exists(eps3))
        {
            File.Copy(eps2, eps3, true);
        }

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create PDF save options with custom page size 800x1000 points
        var options = new PdfSaveOptions(true, new Size(800, 1000));

        try
        {
            // Load the first EPS document
            var document = new PsDocument(eps1);

            // Merge the other EPS files and save as PDF
            document.MergeToPdf(outputPdf, new[] { eps2, eps3 }, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
