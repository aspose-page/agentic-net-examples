// Title: Load the first PS file using PsDocument
// Description: Load the first PS file using PsDocument, merge three more PS files, and save the PDF with PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string firstPs = Path.Combine("data", "sample.ps");
        string[] otherPs = new string[]
        {
            Path.Combine("data", "sample.alt.ps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps")
        };

        var document = new PsDocument(firstPs);
        var pdfOptions = new PdfSaveOptions();

        document.MergeToPdf("merged.pdf", otherPs, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
