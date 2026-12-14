// Title: Add a string array of four EPS paths
// Description: Load an EPS file, add a string array of four EPS paths, and generate merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare four EPS files (copy existing samples if needed)
        string[] sourceSamples = { "data/sample.eps", "data/sample.alt.eps" };
        string[] epsFiles = new string[4];
        for (int i = 0; i < 4; i++)
        {
            string src = sourceSamples[i % sourceSamples.Length];
            string dest = $"temp{i + 1}.eps";
            File.Copy(src, dest, true);
            epsFiles[i] = dest;
        }

        // First EPS document
        PsDocument firstDoc = new PsDocument(epsFiles[0]);

        // Other EPS files to merge
        string[] otherFiles = epsFiles.Skip(1).ToArray();

        // PDF save options
        PdfSaveOptions options = new PdfSaveOptions();

        // Merge to PDF
        string outputPdf = "merged.pdf";
        firstDoc.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
