// Title: Merge three PS files into a PDF document
// Description: Merge three PS files into a PDF document, setting custom page size to 550x750 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input PostScript files (first file is the base document)
        string basePs = "data/sample.ps";
        string[] otherPs = new string[]
        {
            "data/sample.alt.ps",
            "data/sample.eps"
        };

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Create PDF save options with custom page size 550x750 points
        var pdfOptions = new PdfSaveOptions(new Size(550, 750));

        // Load the base PS document
        var document = new PsDocument(basePs);

        // Merge the base document with the other PS files into a single PDF
        document.MergeToPdf(outputPdf, otherPs, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
