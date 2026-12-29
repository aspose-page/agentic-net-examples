// Title: Merge four PS files into a PDF
// Description: Merge four PS files into a PDF, setting custom page size to 560x800 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input PostScript files (four files)
        string[] psFiles = new string[]
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Ensure all input files exist
        foreach (var path in psFiles)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Input file not found: {path}");
        }

        // Create a PsDocument from the first file
        PsDocument firstDoc = new PsDocument(psFiles[0]);

        // Prepare PDF save options with custom page size 560x800 points
        var pdfOptions = new PdfSaveOptions(true, new Size(560, 800));

        // Merge the remaining files and save as a single PDF
        string outputPdf = "merged.pdf";
        firstDoc.MergeToPdf(outputPdf, new string[] { psFiles[1], psFiles[2], psFiles[3] }, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
