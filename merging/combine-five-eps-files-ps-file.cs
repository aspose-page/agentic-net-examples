// Title: Combine five EPS files
// Description: Combine five EPS files and PS file into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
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
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare five EPS files by copying existing samples
        var epsFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.eps" : "data/sample.alt.eps";
            string destination = $"eps{i + 1}.eps";
            File.Copy(source, destination, true);
            epsFiles.Add(destination);
        }

        // Load the first PS file
        var psDocument = new PsDocument("data/sample.ps");

        // Merge the EPS files into a single PDF
        var pdfOptions = new PdfSaveOptions(true);
        string outputPdf = "merged.pdf";
        psDocument.MergeToPdf(outputPdf, epsFiles.ToArray(), pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
