// Title: Insert a label with the document number on pages 2
// Description: Insert a label with the document number on pages 2,4,6 using PdfSaveOptions.PageNumbers and a BeforePageSavingEventHandler, then generate PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.Presentation.Pdf;

class StampHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        int pageNum = args.OutputPageNumber;
        if (pageNum == 2 || pageNum == 4 || pageNum == 6)
        {
            PageAPI page = args.ElementAPI;
            var glyphs = page.AddGlyphs("Arial", 12, FontStyle.Regular, 40, page.Height - 30, $"Doc {pageNum}");
            glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
        }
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
        options.PageNumbers = new int[] { 2, 4, 6 };
        options.BeforePageSavingEventHandlers.Add(new StampHandler());

        document.SaveAsPdf(outputPath, options);
        Console.WriteLine($"Saved {outputPath}");
    }
}
