// Title: Load a multi-page XPS file
// Description: Load a multi-page XPS file, render all pages with default PDF save options, and save one PDF document.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a multi-page XPS document
        string xpsPath = "multi_page.xps";
        var createDoc = new XpsDocument();
        createDoc.AddPage(true);
        createDoc.AddPage(true);
        createDoc.Save(xpsPath);

        // Load the XPS document
        var loadedDoc = new XpsDocument(xpsPath);

        // Save all pages to a single PDF with default options
        string pdfPath = "output.pdf";
        loadedDoc.SaveAsPdf(pdfPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {pdfPath}");
    }
}
