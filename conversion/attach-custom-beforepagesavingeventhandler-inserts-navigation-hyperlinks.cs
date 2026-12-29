// Title: Attach a custom BeforePageSavingEventHandler that inserts navigation hyperlinks
// Description: Load an XPS file, attach a custom BeforePageSavingEventHandler that inserts navigation hyperlinks, then convert to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;
using Aspose.Page.XPS.XpsModel;

class NavigationLinkHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;

        // Create a simple rectangular path geometry
        XpsPathGeometry geometry = page.CreatePathGeometry("M 20,20 L 180,20 L 180,50 L 20,50 Z");

        // Add the path to the page
        XpsPath linkPath = page.AddPath(geometry);
        linkPath.Fill = page.CreateSolidColorBrush(Color.LightBlue);

        // Set hyperlink to the first page of the document
        linkPath.HyperlinkTarget = new XpsPageLinkTarget(1);
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPdf = "output.pdf";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Prepare PDF save options and attach the event handler
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new NavigationLinkHandler());

        // Convert to PDF
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
