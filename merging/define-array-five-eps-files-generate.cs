// Title: Define an array of five EPS files
// Description: Load an EPS file, define an array of five EPS files, and generate merged PDF with page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare an array of five EPS files (copying existing samples to distinct names)
        var epsFiles = new List<string>();
        string[] sampleSources = new[]
        {
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };
        for (int i = 0; i < 5; i++)
        {
            string src = sampleSources[i % sampleSources.Length];
            string dest = $"temp{i + 1}.eps";
            File.Copy(src, dest, true);
            epsFiles.Add(dest);
        }

        // First EPS document (the one to load)
        string firstEpsPath = epsFiles[0];
        // Remaining EPS files to merge
        string[] otherEps = epsFiles.Skip(1).ToArray();

        // Load the first EPS file
        var psDocument = new PsDocument(firstEpsPath);

        // Create PDF save options with page size (e.g., 595x842 points)
        var pdfOptions = new PdfSaveOptions(true, new Size(595, 842));

        // Merge all EPS files into a single PDF
        psDocument.MergeToPdf("merged.pdf", otherEps, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
