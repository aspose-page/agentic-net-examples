// Title: Configure PdfSaveOptions to select odd pages
// Description: Configure PdfSaveOptions to select odd pages and add a watermark to each via a BeforePageSavingEventHandler, then generate PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        float x = page.Width / 2f;
        float y = page.Height / 2f;
        var glyph = page.AddGlyphs("Arial", 48f, FontStyle.Regular, x, y, "WATERMARK");
        glyph.Fill = page.CreateSolidColorBrush(Color.FromArgb(80, Color.LightGray));
    }
}

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xps");
        XpsDocument document = new XpsDocument(inputPath);

        var options = new PdfSaveOptions();
        options.PageNumbers = new int[] { 1, 3, 5, 7, 9 };
        options.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
