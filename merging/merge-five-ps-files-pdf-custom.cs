// Title: Merge five PS files into a PDF
// Description: Merge five PS files into a PDF, setting custom page size to 560x800 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare input files
        string[] baseFiles = new string[]
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Ensure a fifth file exists by copying an existing sample
        string extraFile = "input5.ps";
        if (!File.Exists(extraFile))
        {
            File.Copy("data/sample.ps", extraFile, true);
        }

        var allFiles = baseFiles.Concat(new[] { extraFile }).ToArray();

        // First file is the primary document, the rest are merged into it
        string firstFile = allFiles[0];
        string[] filesForMerge = allFiles.Skip(1).ToArray();

        // Set custom page size 560x800 points
        var options = new PdfSaveOptions(new Size(560, 800));

        // Merge PS files into a single PDF
        new PsDocument(firstFile).MergeToPdf("merged.pdf", filesForMerge, options);

        Console.WriteLine("Saved merged.pdf");
    }
}
