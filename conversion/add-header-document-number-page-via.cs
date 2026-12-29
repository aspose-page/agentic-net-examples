// Title: Add a header with document number to page via a BeforePageSavingEventHandler
// Description: Add a header with document number to page via a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class HeaderHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        string header = $"Document {args.DocumentNumber}";
        XpsGlyphs glyph = page.AddGlyphs("Arial", 14f, FontStyle.Regular, 40f, 40f, header);
        glyph.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new HeaderHandler());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
