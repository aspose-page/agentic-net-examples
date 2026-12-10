// Title: Add a header with document number to page via a BeforePageSavingEventHandler
// Description: Add a header with document number to page via a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class HeaderHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Retrieve the PageAPI instance via reflection (the property name may vary across versions)
        var pageProp = args.GetType().GetProperty("Page");
        if (pageProp != null)
        {
            var pageApi = pageProp.GetValue(args) as PageAPI;
            if (pageApi != null)
            {
                // Add a simple text header to the page before it is saved.
                pageApi.AddGlyphs("Document 1", 12f, FontStyle.Regular, 10f, 10f, "Arial");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page.
        XpsDocument document = new XpsDocument();

        // Optionally set page size.
        document.Page.Width = 595f;   // A4 width in points
        document.Page.Height = 842f;  // A4 height in points

        // Prepare PDF save options and attach the header handler.
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new HeaderHandler());

        // Save the XPS document as PDF.
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
