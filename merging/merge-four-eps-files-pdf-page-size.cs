// Title: Merge four EPS files into a PDF with page size of 720x960 points
// Description: Merge four EPS files into a PDF with page size of 720x960 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input EPS files (first file is used to create the document)
        string firstEps = "data/sample.eps";
        string[] otherEps = new string[]
        {
            "data/sample.alt.eps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Create PDF save options with page size 720x960 points
        var pdfOptions = new PdfSaveOptions(true, new Size(720, 960));

        // Load the first EPS document
        var document = new PsDocument(firstEps);

        // Merge the other EPS files and save as PDF
        document.MergeToPdf(outputPdf, otherEps, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
