// Title: Select even-numbered pages with PdfSaveOptions
// Description: Select even-numbered pages with PdfSaveOptions and add a watermark to each via a BeforePageSavingEventHandler, then save PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Center position
        float x = page.Width / 2;
        float y = page.Height / 2;
        // Add watermark text
        var glyphs = page.AddGlyphs("Arial", 48, FontStyle.Regular, x, y, "WATERMARK");
        // Semi‑transparent red brush
        var brush = page.CreateSolidColorBrush(Color.FromArgb(128, Color.Red));
        glyphs.Fill = brush;
    }
}

class Program
{
    static void Main()
    {
        // Load source XPS document (two‑page sample)
        var xpsPath = Path.Combine("data", "sample.xps");
        XpsDocument document = new XpsDocument(xpsPath);

        // Determine even page numbers
        int totalPages = document.PageCount;
        int[] evenPages = Enumerable.Range(1, totalPages)
                                    .Where(p => p % 2 == 0)
                                    .ToArray();

        // Configure PDF save options
        var options = new PdfSaveOptions();
        options.PageNumbers = evenPages;
        options.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        // Save as PDF with watermark on even pages
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
