// Title: Use PsDocument to open an EPS file
// Description: Use PsDocument to open an EPS file and save directly as PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output.pdf";

        PsDocument document = new PsDocument(inputPath);
        document.SaveAsPdf(outputPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
