// Title: Prefix each page title with the document number in a BeforePageSavingEventHandler
// Description: Prefix each page title with the document number in a BeforePageSavingEventHandler, then convert XPS to PDF and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class PrefixTitleHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Add a glyph at the top of the page with document number prefix
        XpsGlyphs glyph = page.AddGlyphs(
            "Arial",
            14f,
            FontStyle.Regular,
            20f,
            page.Height - 30f,
            $"Doc {args.DocumentNumber} - Page {args.OutputPageNumber}");
        glyph.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPdf = "output.pdf";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Prepare PDF save options and register the event handler
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new PrefixTitleHandler());

        // Convert to PDF
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
