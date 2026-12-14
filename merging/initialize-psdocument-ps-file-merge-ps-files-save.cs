// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file, merge PS files, and save result as PDF with default settings.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string firstPsPath = Path.Combine("data", "sample.ps");
        string[] otherPsPaths = new[]
        {
            Path.Combine("data", "sample.alt.ps"),
            Path.Combine("data", "sample.eps")
        };
        string outputPdfPath = "merged.pdf";

        var psDocument = new PsDocument(firstPsPath);
        var pdfOptions = new PdfSaveOptions();

        psDocument.MergeToPdf(outputPdfPath, otherPsPaths, pdfOptions);

        Console.WriteLine($"Saved {outputPdfPath}");
    }
}
