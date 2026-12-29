// Title: Render it with PDF save options
// Description: Load an EPS file, render it with PDF save options, and save a local PDF document.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.pdf";

        var document = new PsDocument(inputPath);
        document.SaveAsPdf(outputPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
