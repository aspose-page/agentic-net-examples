// Title: Add a watermark to each page by overriding Handle in a BeforePageSavingEventHandler
// Description: Add a watermark to each page by overriding Handle in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.Presentation.Pdf;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Add watermark text near the top-left corner
        var glyph = page.AddGlyphs("Arial", 48, FontStyle.Bold, 100, 100, "WATERMARK");
        glyph.Fill = page.CreateSolidColorBrush(Color.FromArgb(128, Color.Red));
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        // Load the XPS document
        var document = new XpsDocument(inputPath);

        // Prepare PDF save options and register the watermark handler
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        // Convert to PDF
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
