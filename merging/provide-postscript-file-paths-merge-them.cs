// Title: Provide PostScript file paths
// Description: Provide PostScript file paths, merge them into a PDF document using PdfSaveOptions with custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript files (must exist in the data folder)
        string firstFile = "data/sample.ps";
        string[] otherFiles = { "data/sample.alt.ps", "data/sample.eps" };

        // Create PDF save options with custom page size (650x900 points)
        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(650, 900));

        // Merge the PS files into a single PDF
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
