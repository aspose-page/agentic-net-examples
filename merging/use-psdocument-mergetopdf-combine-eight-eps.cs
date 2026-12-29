// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine eight EPS files into a PDF, applying custom page size of 1000x1400 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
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
        // Prepare eight EPS input files
        var inputFiles = new List<string>();
        string dataDir = "data";
        string sample1 = Path.Combine(dataDir, "sample.eps");
        string sample2 = Path.Combine(dataDir, "sample.alt.eps");

        for (int i = 0; i < 8; i++)
        {
            string dest = $"input{i + 1}.eps";
            string source = (i % 2 == 0) ? sample1 : sample2;
            File.Copy(source, dest, true);
            inputFiles.Add(dest);
        }

        // First file is the base document
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.Skip(1).ToArray();

        // Set custom page size 1000x1400 points
        var options = new PdfSaveOptions(true, new Size(1000, 1400));

        // Merge to PDF
        var document = new PsDocument(firstFile);
        string outputPath = "merged.pdf";
        document.MergeToPdf(outputPath, otherFiles, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
