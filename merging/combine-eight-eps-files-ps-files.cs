// Title: Combine eight EPS files
// Description: Combine eight EPS files and PS files into a PDF using PsDocument.MergeToPdf, and save the merged PDF file.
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
        // Prepare input files (8 total, mixing EPS and PS)
        var inputFiles = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            string source;
            string dest;
            if (i % 2 == 0) // EPS
            {
                source = Path.Combine("data", "sample.eps");
                dest = $"input{i}.eps";
            }
            else // PS
            {
                source = Path.Combine("data", "sample.ps");
                dest = $"input{i}.ps";
            }
            File.Copy(source, dest, true);
            inputFiles.Add(dest);
        }

        // First document for merging
        string firstPath = inputFiles[0];
        var remaining = inputFiles.GetRange(1, inputFiles.Count - 1).ToArray();

        // Create PsDocument from the first file
        var document = new PsDocument(firstPath);

        // Merge all files into a single PDF
        string outputPdf = "merged.pdf";
        var options = new PdfSaveOptions(true);
        document.MergeToPdf(outputPdf, remaining, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
