// Title: Set AdditionalFontsFolders
// Description: Load an EPS file, set AdditionalFontsFolders, and export to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.pdf";

        PsDocument document = new PsDocument(inputPath);

        var options = new PdfSaveOptions();
        options.AdditionalFontsFolders = new string[] { "fonts" };

        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
