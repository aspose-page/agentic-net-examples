// Title: Create a PDF from three EPS files
// Description: Create a PDF from three EPS files, setting custom page size to 800x600 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        string outputPath = "merged.pdf";

        // Prepare three EPS files (copy one to have a third file)
        string eps1 = "data/sample.eps";
        string eps2 = "data/sample.alt.eps";
        string eps3 = "temp3.eps";
        File.Copy(eps1, eps3, true);

        // Set custom page size 800x600 points
        var options = new PdfSaveOptions(true, new Size(800, 600));

        // Merge EPS files into a single PDF
        var doc = new PsDocument(eps1);
        doc.MergeToPdf(outputPath, new[] { eps2, eps3 }, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
