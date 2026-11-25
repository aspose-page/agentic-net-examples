// Title: Add a comment document number to page via a BeforePageSavingEventHandler
// Description: Add a comment document number to page via a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class CommentBeforePageSavingHandler : BeforePageSavingEventHandler
{
    private readonly XpsPage _page;

    public CommentBeforePageSavingHandler(XpsPage page)
    {
        _page = page;
    }

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        if (_page != null)
        {
            _page.XmlLang = "Document number: 1";
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page.
        var document = new XpsDocument();
        var page = document.AddPage(true);
        page.Width = 600;
        page.Height = 800;

        // Add a simple rectangle to the page so the PDF is not empty.
        var canvas = document.AddCanvas(); // Adds canvas to the active page.
        var brush = document.CreateSolidColorBrush(Color.LightBlue);
        var rect = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 150));
        var path = canvas.AddPath(rect);
        path.Fill = brush;

        // Prepare PDF save options and attach the before-page-saving handler.
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new CommentBeforePageSavingHandler(page));

        // Save the XPS document as PDF.
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
