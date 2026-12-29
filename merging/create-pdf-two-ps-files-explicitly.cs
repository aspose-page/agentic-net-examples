// Title: Create a PDF from two PS files
// Description: Create a PDF from two PS files, explicitly setting custom page size to 600x800 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/ps/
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
        string psFile1 = Path.Combine("data", "sample.ps");
        string psFile2 = Path.Combine("data", "sample.alt.ps");
        string outputPdf = "merged.pdf";

        var document = new PsDocument(psFile1);
        var options = new PdfSaveOptions(true, new Size(600, 800));
        document.MergeToPdf(outputPdf, new[] { psFile2 }, options);
        Console.WriteLine($"Saved {outputPdf}");
    }
}
