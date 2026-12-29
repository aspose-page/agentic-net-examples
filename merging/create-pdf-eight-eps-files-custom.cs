// Title: Create a PDF from eight EPS files
// Description: Create a PDF from eight EPS files, setting custom page size to 850x1100 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Prepare eight EPS files by copying existing samples
        var inputFiles = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.eps" : "data/sample.alt.eps";
            string destination = $"input{i + 1}.eps";
            File.Copy(source, destination, true);
            inputFiles.Add(destination);
        }

        // First file and the rest to merge
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.GetRange(1, 7).ToArray();

        // Set custom page size 850x1100 points via PdfSaveOptions
        var options = new PdfSaveOptions(true, new Size(850, 1100));

        // Merge EPS files into a single PDF
        var document = new PsDocument(firstFile);
        document.MergeToPdf("merged.pdf", otherFiles, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
