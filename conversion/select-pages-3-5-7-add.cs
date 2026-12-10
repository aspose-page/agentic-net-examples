// Title: Select pages 3
// Description: Select pages 3,5,7 and add a header indicating position via a BeforePageSavingEventHandler, then save PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Reflection;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.Presentation.Pdf;

class HeaderHandler : BeforePageSavingEventHandler
{
    private int _pageCounter = 0;

    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        _pageCounter++;
        if (_pageCounter == 3 || _pageCounter == 5 || _pageCounter == 7)
        {
            // Use reflection to obtain the Page property from args
            PropertyInfo pageProp = args.GetType().GetProperty("Page");
            if (pageProp != null)
            {
                PageAPI page = pageProp.GetValue(args) as PageAPI;
                page?.AddGlyphs("Arial", 12f, FontStyle.Regular, 10f, 10f, $"Header page {_pageCounter}");
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document
        XpsDocument document = new XpsDocument();

        // Add 7 pages (blank)
        for (int i = 0; i < 7; i++)
        {
            document.AddPage(true);
        }

        // Prepare PDF save options with the custom before-page-saving handler
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new HeaderHandler());

        // Save the XPS document as PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
