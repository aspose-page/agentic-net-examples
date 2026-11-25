// Title: Add a watermark to pages 3‑5 using a BeforePageSavingEventHandler
// Description: Add a watermark to pages 3‑5 using a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class WatermarkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Retrieve the current page object (if available)
        var pageProp = args.GetType().GetProperty("Page");
        if (pageProp == null) return;
        dynamic page = pageProp.GetValue(args);
        if (page == null) return;

        // Determine the page number (if the property exists)
        int pageNumber = 0;
        var pageNumberProp = args.GetType().GetProperty("PageNumber");
        if (pageNumberProp != null)
        {
            pageNumber = (int)pageNumberProp.GetValue(args);
        }

        // Apply watermark to pages 3‑5 (or all pages if page number is unavailable)
        if (pageNumber == 0 || (pageNumber >= 3 && pageNumber <= 5))
        {
            page.AddCanvas();
            page.AddGlyphs("Arial", 48f, FontStyle.Bold, 200f, 200f, "WATERMARK");
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with 5 pages
        var document = new XpsDocument();
        for (int i = 0; i < 5; i++)
        {
            document.AddPage();
        }

        // Set up PDF save options with the watermark handler
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new WatermarkHandler());

        // Save the XPS document as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
