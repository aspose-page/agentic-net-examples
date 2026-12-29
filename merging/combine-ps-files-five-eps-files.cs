// Title: Combine PS files
// Description: Combine PS files and five EPS files into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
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
        string[] sourceEps = { "data/sample.eps", "data/sample.alt.eps" };
        for (int i = 0; i < 5; i++)
        {
            string dest = $"eps{i + 1}.eps";
            string src = sourceEps[i % sourceEps.Length];
            File.Copy(src, dest, true);
            epsFiles.Add(dest);
        }

        // PS files: first one will be the base document
        string firstPs = "data/sample.ps";
        string secondPs = "data/sample.alt.ps";

        // Files to merge (excluding the first PS)
        var filesForMerge = new List<string>();
        filesForMerge.Add(secondPs);
        filesForMerge.AddRange(epsFiles);

        // PDF save options (suppress errors)
        var options = new PdfSaveOptions(true);

        // Create PsDocument from the first PS file and merge others into a PDF
        var document = new PsDocument(firstPs);
        document.MergeToPdf("merged.pdf", filesForMerge.ToArray(), options);

        Console.WriteLine("Saved merged.pdf");
    }
}
