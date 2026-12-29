// Title: Merge nine EPS files into a PDF using page size of 950x1300 points
// Description: Merge nine EPS files into a PDF using page size of 950x1300 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare nine EPS input files
        var inputFiles = new List<string>();
        string sample1 = Path.Combine("data", "sample.eps");
        string sample2 = Path.Combine("data", "sample.alt.eps");
        for (int i = 0; i < 9; i++)
        {
            string dest = $"input{i + 1}.eps";
            string source = (i % 2 == 0) ? sample1 : sample2;
            File.Copy(source, dest, true);
            inputFiles.Add(dest);
        }

        // First file is used to create the document
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.GetRange(1, inputFiles.Count - 1).ToArray();

        // Create PDF save options with required page size
        var options = new PdfSaveOptions(true, new Size(950, 1300));

        // Merge EPS files into a single PDF
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
