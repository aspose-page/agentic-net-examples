// Title: Merge multiple PostScript files into a single PDF document
// Description: Merge multiple PostScript files into a single PDF document, using default Flate compression where applicable.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
        string outputPath = "merged.pdf";

        // Load the first PostScript document
        PsDocument document = new PsDocument(inputs[0]);

        // Merge the remaining PostScript files into a single PDF
        PdfSaveOptions options = new PdfSaveOptions(true);
        document.MergeToPdf(outputPath, new[] { inputs[1] }, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
