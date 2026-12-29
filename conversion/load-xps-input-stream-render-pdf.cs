// Title: Load XPS from an input stream
// Description: Load XPS from an input stream, render it to a PDF output stream, and save the PDF bytes locally.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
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
        // Create a simple XPS document in memory
        var xpsDoc = new XpsDocument();

        // Add a page (default size)
        var page = xpsDoc.AddPage();

        // Create a canvas and add it to the document (which adds it to the current page)
        var canvas = xpsDoc.CreateCanvas();
        xpsDoc.Add(canvas);

        // Create a rectangle geometry
        var rectGeometry = xpsDoc.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));

        // Create a path using the rectangle geometry
        var rectPath = xpsDoc.CreatePath(rectGeometry);

        // Set fill brush
        rectPath.Fill = xpsDoc.CreateSolidColorBrush(Color.Red);

        // Add the path to the canvas
        canvas.Add(rectPath);

        // Save the XPS document to a memory stream
        using (var xpsStream = new MemoryStream())
        {
            xpsDoc.Save(xpsStream);
            xpsStream.Position = 0;

            // Load XPS from the stream
            var loadOptions = new XpsLoadOptions();
            var loadedDoc = new XpsDocument(xpsStream, loadOptions);

            // Convert to PDF using a memory stream
            using (var pdfStream = new MemoryStream())
            {
                var pdfOptions = new PdfSaveOptions();
                loadedDoc.SaveAsPdf(pdfStream, pdfOptions);
                var pdfBytes = pdfStream.ToArray();
                var pdfPath = "output.pdf";
                File.WriteAllBytes(pdfPath, pdfBytes);
                Console.WriteLine($"Saved {pdfPath}");
            }
        }
    }
}
