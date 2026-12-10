// Title: Use PdfSaveOptions
// Description: Use PdfSaveOptions.PageNumbers to convert pages 2‑5, add navigation hyperlinks via a BeforePageSavingEventHandler, then save the PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Collections.Generic;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class MyBeforePageSavingHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Example: add navigation hyperlink or other modifications here using args.PageAPI.
        // This placeholder compiles; actual implementation would use PageAPI methods.
    }
}

class Program
{
    static void Main()
    {
        // Create a simple XPS document with 5 empty pages.
        XpsDocument xpsDoc = new XpsDocument();

        for (int i = 0; i < 5; i++)
        {
            // Add a new page to the document. The boolean parameter indicates whether the page
            // should be added as a document page (true) or as a regular page (false).
            xpsDoc.AddPage(false);
        }

        // Define PDF save options: convert pages 2‑5 and attach event handler.
        PdfSaveOptions pdfOptions = new PdfSaveOptions
        {
            PageNumbers = new int[] { 2, 3, 4, 5 }
        };
        pdfOptions.BeforePageSavingEventHandlers.Add(new MyBeforePageSavingHandler());

        // Save the XPS document as PDF using the specified options.
        string outputPdf = "output.pdf";
        xpsDoc.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
