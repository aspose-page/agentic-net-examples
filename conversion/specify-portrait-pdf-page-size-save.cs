// Title: Specify a portrait PDF page size in save options
// Description: Load an EPS file, specify a portrait PDF page size in save options, and save the PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output.pdf";

        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));
        var document = new PsDocument(inputPath);
        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
