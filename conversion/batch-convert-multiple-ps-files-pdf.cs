// Title: Batch convert multiple PS files to PDF while using default PdfSaveOptions configuration
// Description: Batch convert multiple PS files to PDF while using default PdfSaveOptions configuration.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string[] inputs = { "data/sample.ps", "data/sample.alt.ps" };
        foreach (var inputPath in inputs)
        {
            var document = new PsDocument(inputPath);
            string outputPath = Path.GetFileNameWithoutExtension(inputPath) + ".pdf";
            document.SaveAsPdf(outputPath, new PdfSaveOptions());
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
