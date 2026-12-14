// Title: Load the first EPS file with PsDocument
// Description: Load the first EPS file with PsDocument, add four additional EPS paths, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Paths to EPS files
        string firstEps = "data/sample.eps";
        string[] additionalEps = new string[]
        {
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps",
            "data/sample.alt.eps"
        };

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Prepare PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Merge the EPS files and save as PDF
        document.MergeToPdf(outputPdf, additionalEps, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
