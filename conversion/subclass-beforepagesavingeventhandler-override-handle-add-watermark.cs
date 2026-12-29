// Title: Subclass BeforePageSavingEventHandler
// Description: Subclass BeforePageSavingEventHandler, override Handle to add a watermark to each page during XPS to PDF conversion, then save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.Presentation.Pdf;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        float centerX = page.Width / 2f;
        float centerY = page.Height / 2f;

        // Add the watermark glyphs
        var watermark = page.AddGlyphs("Arial", 48f, FontStyle.Bold, centerX, centerY, "CONFIDENTIAL");
        // Set semi‑transparent red fill
        watermark.Fill = page.CreateSolidColorBrush(Color.FromArgb(128, 255, 0, 0));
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
        options.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
