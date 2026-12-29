// Title: Create a footer with relative‑output page numbers in a BeforePageSavingEventHandler
// Description: Create a footer with relative‑output page numbers in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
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
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class FooterHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        string text = $"Page {args.OutputPageNumber} of {page.TotalPageCount}";
        // Position near bottom center
        float fontSize = 12f;
        float marginBottom = 30f;
        // Approximate text width for centering (not exact, but sufficient for example)
        float textWidth = text.Length * fontSize * 0.6f;
        float originX = (page.Width - textWidth) / 2f;
        float originY = page.Height - marginBottom;
        var glyphs = page.AddGlyphs("Arial", fontSize, FontStyle.Regular, originX, originY, text);
        glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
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
        options.BeforePageSavingEventHandlers.Add(new FooterHandler());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
