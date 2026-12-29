// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine six PS files into a PDF, specifying custom page size of 850x1100 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        // Prepare input files
        string dataDir = "data";
        string firstFile = Path.Combine(dataDir, "sample.ps");

        var otherFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string source = (i % 2 == 1) ? Path.Combine(dataDir, "sample.alt.ps") : Path.Combine(dataDir, "sample.ps");
            string copyPath = $"copy{i}.ps";
            File.Copy(source, copyPath, true);
            otherFiles.Add(copyPath);
        }

        // Set PDF save options with custom page size 850x1100 points
        var options = new PdfSaveOptions(true, new Size(850, 1100));

        // Merge PS files into a single PDF
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles.ToArray(), options);

        Console.WriteLine("Saved merged.pdf");
    }
}
