// Title: Draw a page‑number stamp using the page number in a BeforePageSavingEventHandler
// Description: Draw a page‑number stamp using the page number in a BeforePageSavingEventHandler, then convert XPS to PDF and store.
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
using System.Reflection;

class PageNumberHandler : BeforePageSavingEventHandler
{
    private static int _pageCounter = 0;

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        _pageCounter++;

        // Retrieve the PageAPI instance via reflection (the property name is "Page")
        var pageProp = args.GetType().GetProperty("Page", BindingFlags.Instance | BindingFlags.Public);
        if (pageProp == null) return;
        var page = pageProp.GetValue(args) as PageAPI;
        if (page == null) return;

        // Add page number glyphs near the bottom right corner
        page.AddGlyphs("Arial", 12f, FontStyle.Regular, 500f, 20f, $"Page {_pageCounter}");
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page
        var document = new XpsDocument();
        document.AddPage(true);

        // Prepare PDF save options with the page-number handler
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new PageNumberHandler());

        // Save the XPS document as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
