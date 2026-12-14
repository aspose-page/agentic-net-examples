// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge twelve additional EPS files from a string array, and save PDF.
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
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Path to the first EPS file
        string firstEpsPath = Path.Combine("data", "sample.eps");
        if (!File.Exists(firstEpsPath))
            throw new FileNotFoundException("First EPS file not found.", firstEpsPath);

        // Prepare twelve additional EPS files (copy existing samples)
        var additionalEps = new List<string>();
        string sampleA = Path.Combine("data", "sample.eps");
        string sampleB = Path.Combine("data", "sample.alt.eps");

        for (int i = 0; i < 12; i++)
        {
            string tempPath = $"temp{i + 1}.eps";
            string source = (i % 2 == 0) ? sampleA : sampleB;
            File.Copy(source, tempPath, true);
            additionalEps.Add(tempPath);
        }

        // Load the first EPS document
        var psDoc = new PsDocument(firstEpsPath);

        // Merge the additional EPS files and save as PDF
        var pdfOptions = new Aspose.Page.EPS.Device.PdfSaveOptions();
        string outputPdf = "merged_output.pdf";
        psDoc.MergeToPdf(outputPdf, additionalEps.ToArray(), pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
