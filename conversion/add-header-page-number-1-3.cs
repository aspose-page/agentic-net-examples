// Title: Add a header with page number to 1‑3 via a BeforePageSavingEventHandler
// Description: Add a header with page number to 1‑3 via a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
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
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class HeaderHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Add header only to pages 1‑3
        if (args.OutputPageNumber >= 1 && args.OutputPageNumber <= 3)
        {
            PageAPI page = args.ElementAPI;
            // Add page number glyphs near the top left corner
            XpsGlyphs glyphs = page.AddGlyphs("Arial", 12f, FontStyle.Regular, 40f, 20f,
                $"Page {args.OutputPageNumber}");
            glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
        }
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        XpsDocument document = new XpsDocument(inputPath);
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new HeaderHandler());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
