// Title: Load a multi-page XPS file
// Description: Load a multi-page XPS file, transform first-page content using XPS element transforms, and save PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/convert/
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
        using (var document = new XpsDocument("data/sample.xps"))
        {
            // Select the first page (1‑based)
            XpsPage firstPage = document.SelectActivePage(1);

            // Create transformation matrix and apply translation and rotation
            XpsMatrix transform = document.CreateMatrix(1, 0, 0, 1, 0, 0);
            transform.Translate(100, 200);
            transform.Rotate(30);

            // Get the root element of the page
            XpsContentElement rootElement = null;
            foreach (XpsContentElement element in firstPage)
            {
                rootElement = element;
                break;
            }

            // Apply the transform to the root element
            if (rootElement != null)
            {
                rootElement.RenderTransform = transform;
            }

            // Save the modified document as PDF
            var pdfOptions = new PdfSaveOptions();
            document.SaveAsPdf("output.pdf", pdfOptions);
        }

        Console.WriteLine("Saved output.pdf");
    }
}
