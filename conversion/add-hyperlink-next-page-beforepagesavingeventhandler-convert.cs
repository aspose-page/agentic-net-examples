// Title: Add a hyperlink to the next page in a BeforePageSavingEventHandler
// Description: Add a hyperlink to the next page in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class HyperlinkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;

        RectangleF rect = new RectangleF(20, 20, 160, 30);
        XpsPathGeometry rectGeometry = page.Utils.CreateRectangle(rect);
        XpsPath linkPath = page.AddPath(rectGeometry);
        linkPath.Fill = page.CreateSolidColorBrush(Color.LightBlue);

        int nextPage = args.OutputPageNumber + 1;
        if (nextPage <= page.TotalPageCount)
        {
            linkPath.HyperlinkTarget = new XpsPageLinkTarget(nextPage);
        }
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPdf = "output.pdf";

        XpsDocument document = new XpsDocument(inputPath);

        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new HyperlinkHandler());

        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
