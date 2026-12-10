// Title: Apply a watermark output page number to pages via a BeforePageSavingEventHandler
// Description: Apply a watermark output page number to pages via a BeforePageSavingEventHandler, then convert XPS to PDF and store.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Reflection;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class WatermarkHandler : BeforePageSavingEventHandler
{
    private readonly XpsDocument _doc;

    public WatermarkHandler(XpsDocument doc)
    {
        _doc = doc;
    }

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Retrieve the PageAPI instance via reflection (members not exposed directly)
        var pageProp = args.GetType().GetProperty("Page", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var page = pageProp?.GetValue(args) as PageAPI;

        // Retrieve the page number via reflection (if available)
        int pageNumber = 0;
        var pageNumberProp = args.GetType().GetProperty("PageNumber", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (pageNumberProp != null && pageNumberProp.PropertyType == typeof(int))
        {
            pageNumber = (int)pageNumberProp.GetValue(args);
        }

        if (page != null)
        {
            // Position the watermark 50 units from the right edge and 20 units from the bottom edge
            float x = page.Width - 50f;
            float y = page.Height - 20f;

            var glyphs = page.AddGlyphs("Arial", 12f, FontStyle.Regular, x, y, $"Page {pageNumber}");
            // Use Aspose color creation to avoid System.Drawing.Color
            var redColor = page.CreateColor(255, 0, 0);
            glyphs.Fill = page.CreateSolidColorBrush(redColor);
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page
        var document = new XpsDocument();
        document.AddPage();

        // Draw a simple rectangle on the page for visual reference
        var canvas = document.AddCanvas();
        var rect = new RectangleF(100f, 100f, 200f, 100f);
        var rectGeometry = document.Utils.CreateRectangle(rect);
        var rectPath = canvas.AddPath(rectGeometry);
        // Use Aspose color creation instead of System.Drawing.Color
        var lightBlue = document.CreateColor(173, 216, 230);
        var black = document.CreateColor(0, 0, 0);
        rectPath.Fill = document.CreateSolidColorBrush(lightBlue);
        rectPath.Stroke = document.CreateSolidColorBrush(black);
        rectPath.StrokeThickness = 1f;

        // Set up PDF save options with the watermark event handler
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new WatermarkHandler(document));

        // Save the XPS document as PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
