// Title: Convert the first
// Description: Convert the first and last pages, adding a header with page position via a BeforePageSavingEventHandler, then save PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class HeaderHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Add header text near the top of the page
        var glyphs = page.AddGlyphs(
            "Arial",
            12f,
            FontStyle.Regular,
            10f,
            page.Height - 20f,
            $"Page {args.OutputPageNumber} of {page.TotalPageCount}");
        glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Prepare PDF save options: include only first and last pages
        PdfSaveOptions options = new PdfSaveOptions();
        int totalPages = document.TotalPageCount;
        options.PageNumbers = new int[] { 1, totalPages };
        options.BeforePageSavingEventHandlers.Add(new HeaderHandler());

        // Save selected pages as PDF with header
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
