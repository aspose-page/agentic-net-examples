// Title: Insert a navigation hyperlink on the first page using a BeforePageSavingEventHandler
// Description: Insert a navigation hyperlink on the first page using a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class FirstPageLinkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Apply only to the first page (absolute page numbers start at 1)
        if (args.AbsolutePageNumber == 1)
        {
            PageAPI page = args.ElementAPI;

            // Create a rectangular path geometry for the hyperlink area
            XpsPathGeometry geometry = page.CreatePathGeometry("M 20,20 L 180,20 L 180,50 L 20,50 Z");

            // Add the path to the page
            XpsPath linkPath = page.AddPath(geometry);
            linkPath.Fill = page.CreateSolidColorBrush(Color.LightBlue);

            // Set hyperlink target to the second page (page numbers are 1‑based)
            linkPath.HyperlinkTarget = new XpsPageLinkTarget(2);
        }
    }
}

class Program
{
    static void Main()
    {
        // Load the source XPS document (two‑page sample)
        XpsDocument document = new XpsDocument("data/sample.xps");

        // Prepare PDF save options and register the page‑saving handler
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new FirstPageLinkHandler());

        // Convert to PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
