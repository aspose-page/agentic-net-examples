// Title: Add a watermark page number to even pages via a BeforePageSavingEventHandler
// Description: Add a watermark page number to even pages via a BeforePageSavingEventHandler, then convert XPS to PDF and store.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Stamp : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Add page number only on even pages
        if (args.OutputPageNumber % 2 == 0)
        {
            var page = args.ElementAPI;
            // Position the watermark near the bottom left corner
            var glyph = page.AddGlyphs("Arial", 14f, FontStyle.Regular, 40f, page.Height - 30f,
                $"Page {args.OutputPageNumber}");
            glyph.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
        }
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);

        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new Stamp());

        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
