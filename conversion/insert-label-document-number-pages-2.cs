// Title: Insert a label with the document number on pages 2
// Description: Insert a label with the document number on pages 2,4,6 using PdfSaveOptions.PageNumbers and a BeforePageSavingEventHandler, then generate PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Collections.Generic;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        XpsDocument document = new XpsDocument();

        // Add six empty pages
        for (int i = 0; i < 6; i++)
        {
            document.AddPage();
        }

        // Configure PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        pdfOptions.PageNumbers = new int[] { 2, 4, 6 };
        // Add the custom event handler to the read‑only collection
        pdfOptions.BeforePageSavingEventHandlers.Add(new InsertLabelHandler());

        // Save the XPS document as PDF with the configured options
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }

    // Custom event handler to insert a label before saving specified pages
    class InsertLabelHandler : BeforePageSavingEventHandler
    {
        public override void Handle(BeforeSavingEventArgs<PageAPI> args)
        {
            // Use reflection to obtain the Page property (since it is not exposed directly)
            var pageProp = args.GetType().GetProperty("Page");
            if (pageProp != null)
            {
                var page = (PageAPI)pageProp.GetValue(args);
                // Insert a label with the document number on the page being saved
                page.AddGlyphs("Arial", 12f, FontStyle.Regular, 50f, 50f, "Document 1");
            }
        }
    }
}
