// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and EPS file into a PDF with size of 650x900 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // First PostScript document
        var psDocument = new PsDocument("data/sample.ps");

        // PDF save options with page size 650x900 points
        var pdfOptions = new PdfSaveOptions(true, new Size(650, 900));

        // Files to merge: two additional PS files and one EPS file
        string[] filesForMerge = new[]
        {
            "data/sample.alt.ps",
            "data/sample.ps",
            "data/sample.eps"
        };

        // Merge and save as PDF
        psDocument.MergeToPdf("merged.pdf", filesForMerge, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
