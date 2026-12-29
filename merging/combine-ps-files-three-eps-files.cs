// Title: Combine PS files
// Description: Combine PS files and three EPS files into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string basePs = Path.Combine("data", "sample.ps");
        string altPs = Path.Combine("data", "sample.alt.ps");
        string eps1 = Path.Combine("data", "sample.eps");
        string eps2 = Path.Combine("data", "sample.alt.eps");
        string extraEps = "extra.eps";

        if (!File.Exists(extraEps))
        {
            File.Copy(eps1, extraEps, true);
        }

        var otherFiles = new string[] { altPs, eps1, eps2, extraEps };
        var document = new PsDocument(basePs);
        var options = new PdfSaveOptions(true);
        string outputPdf = "merged.pdf";

        document.MergeToPdf(outputPdf, otherFiles, options);
        Console.WriteLine($"Saved {outputPdf}");
    }
}
