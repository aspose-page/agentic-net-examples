// Title: Merge two PS files into a PDF
// Description: Merge two PS files into a PDF, explicitly setting custom page size to 650x900 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Paths to the two PostScript files
        string firstPs = "data/sample.ps";
        string secondPs = "data/sample.alt.ps";

        // Load the first PS document
        PsDocument document = new PsDocument(firstPs);

        // Prepare PDF save options with custom page size 650x900 points
        PdfSaveOptions options = new PdfSaveOptions(new Size(650, 900));

        // Merge the second PS file into the first and save as PDF
        document.MergeToPdf("merged.pdf", new[] { secondPs }, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
