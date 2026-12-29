// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file and merge PS files into one PDF using custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string firstPs = Path.Combine("data", "sample.ps");
        string secondPs = Path.Combine("data", "sample.alt.ps");
        string outputPdf = "merged.pdf";

        // Initialize the first PostScript document
        var document = new PsDocument(firstPs);

        // Create PDF save options with custom page size (650 x 900 points)
        var pageSize = new Size(650, 900);
        var options = new PdfSaveOptions(true, pageSize);

        // Merge the second PS file and save as PDF
        document.MergeToPdf(outputPdf, new[] { secondPs }, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
