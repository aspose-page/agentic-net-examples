// Title: Configure PdfSaveOptions to specify AdditionalFontsFolders
// Description: Configure PdfSaveOptions to specify AdditionalFontsFolders, then convert a PS file to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        string inputPath = "data/sample.ps";
        string outputPath = "output.pdf";

        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            PdfSaveOptions options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));
            options.AdditionalFontsFolders = new string[] { "data" };

            document.SaveAsPdf(outputPath, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
