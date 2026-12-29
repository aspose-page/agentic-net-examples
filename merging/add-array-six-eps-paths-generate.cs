// Title: Add an array of six EPS paths
// Description: Load an EPS file, add an array of six EPS paths, and generate merged PDF with page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Base EPS file
        string baseEps = Path.Combine("data", "sample.eps");
        if (!File.Exists(baseEps))
            throw new FileNotFoundException("Base EPS not found", baseEps);

        // Array of six EPS files to merge
        string[] epsFiles = new string[6];
        string[] sampleFiles = new string[]
        {
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.eps")
        };
        for (int i = 0; i < 6; i++)
            epsFiles[i] = sampleFiles[i];

        // Load the first EPS document
        PsDocument document = new PsDocument(baseEps);

        // PDF save options with page size (595x842 points)
        var pageSize = new Size(595, 842);
        var options = new PdfSaveOptions(true, pageSize);

        // Merge EPS files and save as PDF
        string outputPdf = "merged_output.pdf";
        document.MergeToPdf(outputPdf, epsFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
