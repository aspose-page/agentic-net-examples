// Title: Add a watermark containing the page number in a BeforePageSavingEventHandler
// Description: Add a watermark containing the page number in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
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

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page and some sample text
        var document = new XpsDocument();
        document.AddPage(true);
        document.AddGlyphs("Arial", 24f, FontStyle.Bold, 100f, 200f, "Sample XPS Content");

        // Prepare PDF save options and attach the watermark handler
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new WatermarkHandler(document));

        // Save the XPS document as PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}

// Event handler that adds a page number watermark before each page is saved
class WatermarkHandler : BeforePageSavingEventHandler
{
    private readonly XpsDocument _doc;

    public WatermarkHandler(XpsDocument document)
    {
        _doc = document;
    }

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Add a simple text watermark with the current page number
        // Position the watermark at (50,50) on the page
        int pageNumber = _doc.ActivePage + 1;
        _doc.AddGlyphs("Arial", 12f, FontStyle.Regular, 50f, 50f, $"Page {pageNumber}");
    }
}
