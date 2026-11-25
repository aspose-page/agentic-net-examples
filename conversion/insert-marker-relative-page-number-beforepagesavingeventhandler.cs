// Title: Insert a marker using the relative page number in a BeforePageSavingEventHandler
// Description: Insert a marker using the relative page number in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page
        XpsDocument document = new XpsDocument();
        document.AddPage();

        // Add some initial content to the page
        document.AddGlyphs("Sample Content", 24, FontStyle.Bold, 100, 200, "Arial");

        // Prepare PDF save options and attach the before-page-saving handler
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new PageMarkerHandler(document));

        // Save the XPS document as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }

    // Custom handler that inserts a red rectangle and page number text before each page is saved
    private class PageMarkerHandler : BeforePageSavingEventHandler
    {
        private readonly XpsDocument _doc;

        public PageMarkerHandler(XpsDocument doc)
        {
            _doc = doc;
        }

        public override void Handle(BeforeSavingEventArgs<PageAPI> args)
        {
            // Insert a red rectangle as a visual marker
            RectangleF rect = new RectangleF(10, 10, 120, 30);
            var geometry = _doc.Utils.CreateRectangle(rect);
            var path = _doc.AddPath(geometry);
            path.Fill = _doc.CreateSolidColorBrush(Color.Red);

            // Add page number text inside the rectangle
            int pageNumber = _doc.ActivePage + 1; // pages are zero‑based internally
            string text = $"Page {pageNumber}";
            _doc.AddGlyphs(text, 12, FontStyle.Regular, 15, 30, "Arial");
        }
    }
}
