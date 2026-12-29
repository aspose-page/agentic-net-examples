// Title: Add a footer with the absolute page number in Handle
// Description: Add a footer with the absolute page number in Handle, then convert XPS to PDF and save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string pdfPath = "output.pdf";

        // Load existing XPS document
        var document = new XpsDocument(inputPath);

        // Add footer with absolute page number to each page
        int pageCount = document.PageCount;
        for (int i = 1; i <= pageCount; i++)
        {
            // Select the page to work on
            document.SelectActivePage(i);
            var page = document.Page;

            // Add a new canvas to the active page
            XpsCanvas canvas = document.AddCanvas();

            // Position the footer near the bottom left corner
            float marginLeft = 10f;
            float marginBottom = 20f;
            float originX = marginLeft;
            float originY = page.Height - marginBottom;

            // Create glyphs for the page number
            XpsGlyphs glyphs = document.CreateGlyphs(
                "Arial",
                12f,
                FontStyle.Regular,
                originX,
                originY,
                i.ToString());

            // Set text color
            glyphs.Fill = document.CreateSolidColorBrush(Color.Black);

            // Add glyphs to the canvas
            canvas.Add(glyphs);
        }

        // Convert to PDF
        var options = new PdfSaveOptions();
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
