// Title: Merge four EPS files into a PDF using page size of 650x900 points
// Description: Merge four EPS files into a PDF using page size of 650x900 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare four EPS input files
        var sourceFiles = new[] { "data/sample.eps", "data/sample.alt.eps" };
        var inputFiles = new List<string>();
        for (int i = 0; i < 4; i++)
        {
            string src = sourceFiles[i % sourceFiles.Length];
            string dest = $"input{i + 1}.eps";
            File.Copy(src, dest, true);
            inputFiles.Add(dest);
        }

        // First EPS document
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.Skip(1).ToArray();

        // Create PsDocument from the first EPS
        PsDocument document = new PsDocument(firstFile);

        // Set PDF save options with required page size (650x900 points)
        var pdfOptions = new PdfSaveOptions(new Size(650, 900));

        // Merge the remaining EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
