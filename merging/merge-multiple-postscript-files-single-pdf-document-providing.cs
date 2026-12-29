// Title: Merge multiple PostScript files into a single PDF document
// Description: Merge multiple PostScript files into a single PDF document, providing an array of file paths for additional files.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputFiles = { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps" };
        string outputPdf = "merged.pdf";

        var firstDoc = new PsDocument(inputFiles[0]);
        string[] otherFiles = inputFiles.Skip(1).ToArray();

        var options = new PdfSaveOptions(true);
        firstDoc.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
