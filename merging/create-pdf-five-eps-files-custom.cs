// Title: Create a PDF from five EPS files
// Description: Create a PDF from five EPS files, setting custom page size to 700x900 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Prepare five EPS files (copy existing samples)
        string[] sampleFiles = { "data/sample.eps", "data/sample.alt.eps" };
        var epsFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string dest = $"eps{i + 1}.eps";
            string src = sampleFiles[i % sampleFiles.Length];
            File.Copy(src, dest, true);
            epsFiles.Add(dest);
        }

        // First EPS is the base document, the rest will be merged
        string firstEps = epsFiles[0];
        string[] otherEps = epsFiles.Skip(1).ToArray();

        // Set custom page size 700x900 points
        var options = new PdfSaveOptions(true, new Size(700, 900));

        // Merge EPS files into a single PDF
        string outputPdf = "merged.pdf";
        var document = new PsDocument(firstEps);
        document.MergeToPdf(outputPdf, otherEps, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
