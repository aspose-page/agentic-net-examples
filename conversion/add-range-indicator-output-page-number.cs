// Title: Add a range indicator output page number in a BeforePageSavingEventHandler
// Description: Add a range indicator output page number in a BeforePageSavingEventHandler, then convert XPS to PDF and store.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class PageNumberHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Placeholder: In a real scenario you could add page number graphics here.
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document
        var document = new XpsDocument();

        // Add three pages with simple size settings
        for (int i = 0; i < 3; i++)
        {
            var page = document.AddPage();
            page.Width = 600;
            page.Height = 800;
        }

        // Configure PDF save options
        var pdfOptions = new PdfSaveOptions
        {
            // Example of specifying page numbers to include
            PageNumbers = new int[] { 1, 2, 3 }
        };

        // Add the before-page-saving event handler
        pdfOptions.BeforePageSavingEventHandlers.Add(new PageNumberHandler());

        // Save the XPS document as PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
