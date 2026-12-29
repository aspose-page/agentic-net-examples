// Title: Add a hyperlink on page to last page via a BeforePageSavingEventHandler
// Description: Add a hyperlink on page to last page via a BeforePageSavingEventHandler, then convert XPS to PDF and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class LinkToLastPageHandler : BeforePageSavingEventHandler
{
    private readonly XpsDocument _doc;

    public LinkToLastPageHandler(XpsDocument doc)
    {
        _doc = doc;
    }

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;

        // Create a rectangle geometry for the hyperlink area
        RectangleF rect = new RectangleF(20, 20, 160, 30);
        XpsPathGeometry geometry = _doc.Utils.CreateRectangle(rect);

        // Add the path to the page
        XpsPath linkPath = page.AddPath(geometry);
        linkPath.Fill = _doc.CreateSolidColorBrush(Color.LightBlue);

        // Set hyperlink target to the last page of the document
        linkPath.HyperlinkTarget = new XpsPageLinkTarget(_doc.TotalPageCount);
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
        options.BeforePageSavingEventHandlers.Add(new LinkToLastPageHandler(document));

        // Convert XPS to PDF
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
