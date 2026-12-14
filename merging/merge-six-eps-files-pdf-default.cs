// Title: Merge six EPS files into a PDF using default page size
// Description: Merge six EPS files into a PDF using default page size, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare six EPS input files by copying existing samples
        string[] sourceSamples = { "data/sample.eps", "data/sample.alt.eps" };
        List<string> epsFiles = new List<string>();
        for (int i = 0; i < 6; i++)
        {
            string destPath = $"input{i + 1}.eps";
            File.Copy(sourceSamples[i % sourceSamples.Length], destPath, true);
            epsFiles.Add(destPath);
        }

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create PdfSaveOptions with default settings
        var pdfOptions = new PdfSaveOptions();

        // Open the first EPS document
        var firstDoc = new PsDocument(epsFiles[0]);

        // Merge the remaining EPS files into a single PDF
        firstDoc.MergeToPdf(outputPdf, epsFiles.Skip(1).ToArray(), pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
