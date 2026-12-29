// Title: Use PdfSaveOptions
// Description: Use PdfSaveOptions.PageNumbers to convert pages 2‑5, add navigation hyperlinks via a BeforePageSavingEventHandler, then save the PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class PageNumberHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Add a text label with a hyperlink to the first page
        XpsGlyphs glyphs = page.AddGlyphs(
            "Arial",
            12f,
            FontStyle.Regular,
            20f,
            page.Height - 30f,
            $"Page {args.OutputPageNumber}");

        glyphs.HyperlinkTarget = new XpsPageLinkTarget(1);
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

        // Configure PDF save options
        PdfSaveOptions options = new PdfSaveOptions
        {
            PageNumbers = new int[] { 2, 3, 4, 5 }
        };
        options.BeforePageSavingEventHandlers.Add(new PageNumberHandler());

        // Save selected pages as PDF with hyperlinks
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
