// Title: Merge five EPS files into a PDF
// Description: Merge five EPS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/merge/xps/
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
        // Prepare five EPS input files (use existing samples and copy them to create additional files)
        string[] epsFiles = new string[5];
        epsFiles[0] = "data/sample.eps";
        epsFiles[1] = "data/sample.alt.eps";

        // Create three additional EPS files by copying the existing samples
        for (int i = 2; i < 5; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.eps" : "data/sample.alt.eps";
            string dest = $"temp{i}.eps";
            File.Copy(source, dest, true);
            epsFiles[i] = dest;
        }

        // First EPS file to open as PsDocument
        string firstFile = epsFiles[0];
        string[] otherFiles = epsFiles.Skip(1).ToArray();

        // Load the first EPS document
        PsDocument document = new PsDocument(firstFile);

        // Prepare PDF save options (default options)
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Merge all EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
