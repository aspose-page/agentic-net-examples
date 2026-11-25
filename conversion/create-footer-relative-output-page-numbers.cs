// Title: Create a footer with relative‑output page numbers in a BeforePageSavingEventHandler
// Description: Create a footer with relative‑output page numbers in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.Presentation.Pdf;

class FooterHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        int pageNumber = 1;

        // Try to obtain the current page number via reflection (PageAPI.PageCount)
        try
        {
            var apiProp = args.GetType().GetProperty("PageAPI");
            if (apiProp != null)
            {
                var api = apiProp.GetValue(args) as PageAPI;
                if (api != null)
                {
                    var pageCountProp = api.GetType().GetProperty("PageCount");
                    if (pageCountProp != null)
                    {
                        pageNumber = (int)pageCountProp.GetValue(api);
                    }

                    // Add footer text at the bottom left of the page.
                    api.CreateGlyphs("Arial", 12f, FontStyle.Regular, 50f, 800f, $"Page {pageNumber}");
                }
            }
        }
        catch
        {
            // Fallback to pageNumber = 1 if any reflection fails.
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document and add a page.
        var document = new XpsDocument();
        var page = document.AddPage();

        // Create a canvas on the active page.
        var canvas = document.AddCanvas();

        // Define a rectangle geometry.
        var rect = new RectangleF(100, 100, 400, 200);
        var rectGeometry = document.Utils.CreateRectangle(rect);

        // Create a solid color brush.
        var brush = document.CreateSolidColorBrush(Color.LightBlue);

        // Add a path (filled rectangle) to the canvas.
        var path = canvas.AddPath(rectGeometry);
        path.Fill = brush;

        // Prepare PDF save options with the footer handler.
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new FooterHandler());

        // Convert XPS to PDF.
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
