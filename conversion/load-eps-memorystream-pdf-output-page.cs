// Title: Load EPS from a MemoryStream
// Description: Load EPS from a MemoryStream, set the PDF output page size in save options, and save a PDF file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.pdf";

        byte[] epsBytes = File.ReadAllBytes(inputPath);
        using (var ms = new MemoryStream(epsBytes))
        {
            var document = new PsDocument(ms);
            var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));
            document.SaveAsPdf(outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
