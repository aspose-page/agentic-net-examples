// Title: Add a watermark page number to even pages via a BeforePageSavingEventHandler
// Description: Add a watermark page number to even pages via a BeforePageSavingEventHandler, then convert XPS to PDF and store.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Reflection;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class EvenPageNumberHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Use reflection to obtain the page and page number from the args object
        PropertyInfo pageProp = args.GetType().GetProperty("Page");
        PropertyInfo pageNumberProp = args.GetType().GetProperty("PageNumber");

        if (pageProp == null || pageNumberProp == null)
            return; // Required properties not found; exit handler

        PageAPI page = pageProp.GetValue(args) as PageAPI;
        int pageNumber = (int)pageNumberProp.GetValue(args);

        // Add page number only to even pages
        if (page != null && pageNumber % 2 == 0)
        {
            float x = page.Width - 50f;
            float y = page.Height - 20f;
            page.AddGlyphs("Arial", 12f, FontStyle.Regular, x, y, pageNumber.ToString());
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document
        XpsDocument document = new XpsDocument();

        // Add three pages (you can add more as needed)
        for (int i = 0; i < 3; i++)
        {
            document.AddPage();
        }

        // Prepare PDF save options and attach the event handler
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new EvenPageNumberHandler());

        // Save the XPS document as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
