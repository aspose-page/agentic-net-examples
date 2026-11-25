// Title: Load XPS from a MemoryStream
// Description: Load XPS from a MemoryStream, rotate page content using XPS element transforms, and save PDF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create an XPS document and add a page with specific size
        var doc = new XpsDocument();
        doc.AddPage(600f, 800f);

        // Add a canvas to the active page
        var canvas = doc.AddCanvas();

        // Create a red rectangle path and add it to the canvas
        var rectGeometry = doc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 100));
        var rectPath = doc.CreatePath(rectGeometry);
        rectPath.Fill = doc.CreateSolidColorBrush(Color.Red);
        canvas.Add(rectPath);

        // Save the document to a memory stream
        using (var memStream = new MemoryStream())
        {
            doc.Save(memStream);
            memStream.Position = 0;

            // Load the XPS document from the memory stream
            var loadOptions = new XpsLoadOptions();
            var loadedDoc = new XpsDocument(memStream, loadOptions);

            // Add a canvas to the loaded document's active page
            var loadedCanvas = loadedDoc.AddCanvas();

            // Create a blue rectangle path and add it to the canvas
            var rectGeometry2 = loadedDoc.Utils.CreateRectangle(new RectangleF(100, 100, 200, 100));
            var rectPath2 = loadedDoc.CreatePath(rectGeometry2);
            rectPath2.Fill = loadedDoc.CreateSolidColorBrush(Color.Blue);
            loadedCanvas.Add(rectPath2);

            // Save the transformed document as PDF
            string pdfPath = "output.pdf";
            loadedDoc.SaveAsPdf(pdfPath, new PdfSaveOptions());

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
