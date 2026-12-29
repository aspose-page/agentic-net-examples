// Title: Merge five EPS files into a PDF using page size of 700x950 points
// Description: Merge five EPS files into a PDF using page size of 700x950 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare list of five EPS files (use existing samples, duplicate as needed)
        var epsFiles = new List<string>
        {
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.eps"
        };

        // Ensure all files exist (they should be present in the data folder)
        foreach (var path in epsFiles)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Input file not found: {path}");
        }

        // First file is the base document
        string firstFile = epsFiles[0];
        string[] otherFiles = epsFiles.Skip(1).ToArray();

        // Create PsDocument from the first EPS
        PsDocument document = new PsDocument(firstFile);

        // Set PDF save options with required page size (700x950 points)
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(700, 950));

        // Merge all EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
