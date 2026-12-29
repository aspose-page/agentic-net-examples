// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine eight EPS files into a PDF, applying page size of 900x1200 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        // Prepare eight EPS input files by copying existing samples
        var inputFiles = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.eps" : "data/sample.alt.eps";
            string dest = $"input{i + 1}.eps";
            File.Copy(source, dest, true);
            inputFiles.Add(dest);
        }

        // First file is the base document
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.Skip(1).ToArray();

        // Create PDF save options with page size 900x1200 points
        var options = new PdfSaveOptions(true, new Size(900, 1200));

        // Merge EPS files into a single PDF
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
