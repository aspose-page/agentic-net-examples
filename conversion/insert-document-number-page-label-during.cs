// Title: Insert its document number into a page label during conversion
// Description: Load an XPS file, insert its document number into a page label during conversion, and save PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);

        for (int docNum = 1; docNum <= document.DocumentCount; docNum++)
        {
            document.SelectActiveDocument(docNum);
            int pageCount = document.PageCount;

            for (int pageNum = 1; pageNum <= pageCount; pageNum++)
            {
                document.SelectActivePage(pageNum);
                string label = $"Doc {docNum}";
                document.AddGlyphs("Arial", 12f, FontStyle.Regular, 10f, 20f, label);
            }
        }

        var options = new PdfSaveOptions();
        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
