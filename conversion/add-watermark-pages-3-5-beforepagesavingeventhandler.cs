// Title: Add a watermark to pages 3‑5 using a BeforePageSavingEventHandler
// Description: Add a watermark to pages 3‑5 using a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        if (args.OutputPageNumber >= 3 && args.OutputPageNumber <= 5)
        {
            PageAPI page = args.ElementAPI;
            var glyph = page.AddGlyphs("Arial", 48, FontStyle.Bold, 100, 100, "WATERMARK");
            glyph.Fill = page.CreateSolidColorBrush(Color.FromArgb(64, Color.LightGray));
        }
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPdf = "output.pdf";

        // Load existing XPS document
        var document = new XpsDocument(inputPath);

        // Ensure the document has at least 5 pages
        while (document.TotalPageCount < 5)
        {
            document.AddPage(true);
        }

        // Set up PDF save options with the watermark handler
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        // Convert to PDF
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
