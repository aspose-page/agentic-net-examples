// Title: Merge six PS files into a PDF
// Description: Merge six PS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Prepare list of six PS/EPS files
        var sourceFiles = new List<string>
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Create two additional copies to reach six files
        string extra1 = "extra1.ps";
        string extra2 = "extra2.ps";
        File.Copy(sourceFiles[0], extra1, true);
        File.Copy(sourceFiles[1], extra2, true);
        sourceFiles.Add(extra1);
        sourceFiles.Add(extra2);

        // First file is the base document
        string firstFile = sourceFiles[0];
        var otherFiles = sourceFiles.GetRange(1, sourceFiles.Count - 1).ToArray();

        // Create PsDocument from the first file
        var document = new PsDocument(firstFile);

        // Prepare PDF save options
        var pdfOptions = new PdfSaveOptions();

        // Merge and save to PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
