// Title: Merge three PS files into a PDF
// Description: Merge three PS files into a PDF, setting custom page size to 560x800 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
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
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps" };
        string outputPath = "merged.pdf";

        PsDocument firstDoc = new PsDocument(inputs[0]);

        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(560, 800));

        firstDoc.MergeToPdf(outputPath, new[] { inputs[1], inputs[2] }, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
