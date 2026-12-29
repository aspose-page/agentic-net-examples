// Title: Merge multiple PostScript files into a single PDF document while specifying a custom page 
// Description: Merge multiple PostScript files into a single PDF document while specifying a custom page size in PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // List of PostScript/EPS files to merge
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps" };
        string outputPdf = "merged.pdf";

        // Create PDF save options with custom page size (e.g., 650x900 points)
        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(650, 900));

        // Merge the first document with the rest into a single PDF
        var firstDoc = new PsDocument(inputs[0]);
        string[] otherFiles = new string[inputs.Length - 1];
        Array.Copy(inputs, 1, otherFiles, 0, otherFiles.Length);
        firstDoc.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
