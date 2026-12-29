// Title: Load XPS from a MemoryStream
// Description: Load XPS from a MemoryStream, rotate page content using XPS element transforms, and save PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        try
        {
            // Load XPS from a MemoryStream
            string inputPath = Path.Combine("data", "sample.xps");
            byte[] xpsBytes = File.ReadAllBytes(inputPath);
            using var xpsStream = new MemoryStream(xpsBytes);
            var document = new XpsDocument(xpsStream, new XpsLoadOptions());

            // Rotate all elements on each page by 45 degrees
            for (int pageNumber = 1; pageNumber <= document.PageCount; pageNumber++)
            {
                XpsPage page = document.SelectActivePage(pageNumber);
                for (int i = 0; i < page.Count; i++)
                {
                    var element = page[i];
                    var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
                    matrix.Rotate(45);
                    element.RenderTransform = matrix;
                }
            }

            // Save as PDF
            string outputPdf = "rotated.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
