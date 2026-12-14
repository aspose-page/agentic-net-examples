// Title: Merge three EPS files into a PDF with page size of 650x900 points
// Description: Merge three EPS files into a PDF with page size of 650x900 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input EPS files (two provided, copy one to create a third)
        string firstEps = "data/sample.eps";
        string secondEps = "data/sample.alt.eps";
        string thirdEps = "temp3.eps";
        File.Copy(firstEps, thirdEps, true);

        // Files to merge after the first one
        string[] filesForMerge = new[] { secondEps, thirdEps };

        // Create PsDocument from the first EPS
        PsDocument document = new PsDocument(firstEps);

        // Set PDF page size to 650x900 points
        PdfSaveOptions options = new PdfSaveOptions(new Size(650, 900));

        // Merge EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
