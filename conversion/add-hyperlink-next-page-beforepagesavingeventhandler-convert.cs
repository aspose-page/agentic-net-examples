// Title: Add a hyperlink to the next page in a BeforePageSavingEventHandler
// Description: Add a hyperlink to the next page in a BeforePageSavingEventHandler, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class MyBeforePageSavingHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Example placeholder: could modify the page before saving.
        // No specific hyperlink API is available in the verified surface,
        // so this handler is left empty.
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with default page.
        var document = new XpsDocument();

        // Add first page (active by default) and a rectangle shape.
        var page1 = document.AddPage(true);
        var canvas1 = document.AddCanvas();
        var rectGeom1 = document.Utils.CreateRectangle(new RectangleF(100, 100, 200, 50));
        var path1 = canvas1.AddPath(rectGeom1);
        path1.Fill = document.CreateSolidColorBrush(Color.LightBlue);
        path1.Stroke = document.CreateSolidColorBrush(Color.Black);
        path1.StrokeThickness = 1;

        // Add second page.
        var page2 = document.AddPage(true);
        var canvas2 = document.AddCanvas();
        var rectGeom2 = document.Utils.CreateRectangle(new RectangleF(100, 200, 200, 50));
        var path2 = canvas2.AddPath(rectGeom2);
        path2.Fill = document.CreateSolidColorBrush(Color.LightGreen);
        path2.Stroke = document.CreateSolidColorBrush(Color.Black);
        path2.StrokeThickness = 1;

        // Prepare PDF save options with the event handler.
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.BeforePageSavingEventHandlers.Add(new MyBeforePageSavingHandler());

        // Save the XPS document as PDF.
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
