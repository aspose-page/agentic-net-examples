// Title: Insert a marker using the relative page number in a BeforePageSavingEventHandler
// Description: Insert a marker using the relative page number in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class PageNumberStamp : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        var glyphs = page.AddGlyphs("Arial", 12f, FontStyle.Regular, 20f, 20f, $"Page {args.OutputPageNumber}");
        glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = System.IO.Path.Combine("data", "sample.xps");
        string outputPath = "output.pdf";

        var document = new XpsDocument(inputPath);
        var options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new PageNumberStamp());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
