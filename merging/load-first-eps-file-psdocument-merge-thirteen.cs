// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge thirteen additional EPS files from a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string firstEpsPath = Path.Combine("data", "sample.eps");
        string[] additionalEps = new string[13];
        for (int i = 0; i < additionalEps.Length; i++)
        {
            additionalEps[i] = Path.Combine("data", "sample.alt.eps");
        }

        PsDocument document = new PsDocument(firstEpsPath);
        string outputPdf = "merged.pdf";
        PdfSaveOptions options = new PdfSaveOptions(true);
        document.MergeToPdf(outputPdf, additionalEps, options);
        Console.WriteLine($"Saved {outputPdf}");
    }
}
