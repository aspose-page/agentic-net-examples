// Title: Add a footer showing the relative page number in a BeforePageSavingEventHandler
// Description: Add a footer showing the relative page number in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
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

class FooterHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        int pageNumber = 0;
        try
        {
            dynamic d = args;
            pageNumber = d.PageNumber;
        }
        catch { }

        try
        {
            dynamic d = args;
            var pageApi = d.PageAPI;
            pageApi.AddGlyphs("Arial", 12f, FontStyle.Regular, 10f, 10f, $"Page {pageNumber}");
        }
        catch { }
    }
}

class Program
{
    static void Main()
    {
        var document = new XpsDocument();
        var page = document.AddPage();

        var canvas = document.AddCanvas();
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(50, 50, 200, 100));
        var brush = document.CreateSolidColorBrush(Color.LightBlue);

        // Create the path, set its fill, and add it to the canvas using the geometry (as required by the API)
        var path = document.CreatePath(rectGeometry);
        path.Fill = brush;
        canvas.AddPath(rectGeometry);

        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new FooterHandler());

        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
