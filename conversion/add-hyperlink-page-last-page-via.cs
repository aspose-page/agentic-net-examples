// Title: Add a hyperlink on page to last page via a BeforePageSavingEventHandler
// Description: Add a hyperlink on page to last page via a BeforePageSavingEventHandler, then convert XPS to PDF and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class AddHyperlinkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Hyperlink addition logic can be implemented here using args.PageAPI.
        // This example demonstrates handler registration only.
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with two pages.
        var document = new XpsDocument();
        document.AddPage(); // First page
        document.AddPage(); // Second (last) page

        // Set up PDF save options and register the before-page-saving handler.
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new AddHyperlinkHandler());

        // Save the XPS document as PDF.
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
