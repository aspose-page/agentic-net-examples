// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge nine additional EPS files from a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Paths to the first EPS and the output PDF
        string firstEps = Path.Combine("data", "sample.eps");
        string outputPdf = "merged.pdf";

        // Prepare nine additional EPS files (copy existing samples to temporary files)
        string[] additionalEps = new string[9];
        for (int i = 0; i < additionalEps.Length; i++)
        {
            string source = (i % 2 == 0) ? Path.Combine("data", "sample.alt.eps") : Path.Combine("data", "sample.eps");
            string dest = $"temp{i}.eps";
            File.Copy(source, dest, true);
            additionalEps[i] = dest;
        }

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Merge the additional EPS files and save as PDF
        Aspose.Page.EPS.Device.PdfSaveOptions options = new Aspose.Page.EPS.Device.PdfSaveOptions();
        document.MergeToPdf(outputPdf, additionalEps, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
