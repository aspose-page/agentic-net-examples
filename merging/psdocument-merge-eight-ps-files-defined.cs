// Title: With PsDocument
// Description: Load PS file with PsDocument, merge eight PS files defined in a string array, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare eight PS files (use existing samples and copy them to temporary names)
        string[] sourceSamples = { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps", "data/sample.alt.eps" };
        string[] psFiles = new string[8];
        for (int i = 0; i < 8; i++)
        {
            string tempPath = $"temp{i + 1}.ps";
            string src = sourceSamples[i % sourceSamples.Length];
            File.Copy(src, tempPath, true);
            psFiles[i] = tempPath;
        }

        // First document
        PsDocument document = new PsDocument(psFiles[0]);

        // Files to merge (the remaining seven)
        string[] filesForMerge = new string[7];
        Array.Copy(psFiles, 1, filesForMerge, 0, 7);

        // PDF save options with suppress errors and page size
        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));

        // Merge to PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
