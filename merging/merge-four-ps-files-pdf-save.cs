// Title: Merge four PS files into a PDF
// Description: Merge four PS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        string outputPdf = "merged.pdf";

        var firstDoc = new PsDocument(inputs[0]);
        string[] otherDocs = new string[] { inputs[1], inputs[2], inputs[3] };
        var options = new PdfSaveOptions(true);
        firstDoc.MergeToPdf(outputPdf, otherDocs, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
