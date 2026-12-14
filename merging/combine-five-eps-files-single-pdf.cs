// Title: Combine five EPS files into a single PDF using default dimensions
// Description: Combine five EPS files into a single PDF using default dimensions, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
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
        // Prepare five EPS input files
        string[] sourceFiles = { "data/sample.eps", "data/sample.alt.eps" };
        string[] epsFiles = new string[5];
        for (int i = 0; i < epsFiles.Length; i++)
        {
            string dest = $"input{i + 1}.eps";
            string src = sourceFiles[i % sourceFiles.Length];
            File.Copy(src, dest, true);
            epsFiles[i] = dest;
        }

        // First document
        PsDocument firstDoc = new PsDocument(epsFiles[0]);

        // Other documents to merge
        string[] otherDocs = epsFiles.Skip(1).ToArray();

        // Merge to PDF with default options
        PdfSaveOptions options = new PdfSaveOptions();
        firstDoc.MergeToPdf("merged.pdf", otherDocs, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
