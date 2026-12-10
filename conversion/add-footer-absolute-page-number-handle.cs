// Title: Add a footer with the absolute page number in Handle
// Description: Add a footer with the absolute page number in Handle, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        XpsDocument document = new XpsDocument();

        // Add an additional page (optional, ensures we have a page to work with)
        XpsPage page = document.AddPage();

        // Determine the absolute page number (1‑based)
        int pageNumber = document.TotalPageCount;

        // Position for the footer (bottom left of the page)
        float originX = 50f;
        float originY = page.Height - 30f; // 30 units above the bottom edge

        // Add page number as text using Arial font
        document.AddGlyphs("Arial", 12f, FontStyle.Regular, originX, originY, pageNumber.ToString());

        // Save the XPS document
        string xpsPath = "output.xps";
        document.Save(xpsPath);
        Console.WriteLine($"Saved {xpsPath}");

        // Convert the XPS document to PDF
        string pdfPath = "output.pdf";
        PdfSaveOptions pdfOptions = new PdfSaveOptions();
        document.SaveAsPdf(pdfPath, pdfOptions);
        Console.WriteLine($"Saved {pdfPath}");
    }
}
