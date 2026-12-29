// Title: Add a footer showing the relative page number in a BeforePageSavingEventHandler
// Description: Add a footer showing the relative page number in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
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
        var page = args.ElementAPI;
        // Add footer with relative page number
        var glyphs = page.AddGlyphs("Arial", 12f, FontStyle.Regular, 40f, page.Height - 30f,
            $"Page {args.RelativePageNumber}");
        glyphs.Fill = page.CreateSolidColorBrush(Color.DarkGray);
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

        // Prepare PDF save options and register the footer handler
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new FooterHandler());

        // Convert to PDF
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
