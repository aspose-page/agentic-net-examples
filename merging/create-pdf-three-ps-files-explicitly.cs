// Title: Create a PDF from three PS files
// Description: Create a PDF from three PS files, explicitly setting custom page size to 650x900 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/ps/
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
        // Input PS files
        string ps1 = Path.Combine("data", "sample.ps");
        string ps2 = Path.Combine("data", "sample.alt.ps");
        string ps3 = "sample3.ps";

        // Ensure third file exists by copying an existing one
        File.Copy(ps1, ps3, true);

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create PDF save options with custom page size 650x900 points
        var pdfOptions = new PdfSaveOptions(true, new Size(650, 900));

        // Load the first PS document
        var document = new PsDocument(ps1);

        // Merge the remaining PS files into a single PDF
        document.MergeToPdf(outputPdf, new[] { ps2, ps3 }, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
