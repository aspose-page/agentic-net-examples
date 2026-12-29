// Title: Merge several XPS files into a single PDF document
// Description: Merge several XPS files into a single PDF document, using Flate compression and a custom page size together.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Prepare sample XPS files to merge
        string[] sampleFiles = { "doc1.xps", "doc2.xps" };
        CreateSampleXps(sampleFiles[0], Color.Red);
        CreateSampleXps(sampleFiles[1], Color.Green);

        // Create base XPS document with a custom page size
        XpsDocument baseDoc = new XpsDocument();
        // Add a page with custom dimensions (width: 600, height: 800)
        baseDoc.AddPage(600f, 800f, true);
        // Add a simple rectangle to the custom-sized page
        var rectGeom = baseDoc.Utils.CreateRectangle(new RectangleF(50, 50, 200, 100));
        var path = baseDoc.AddPath(rectGeom);
        path.Fill = baseDoc.CreateSolidColorBrush(Color.Blue);

        // Set PDF save options with Flate text compression
        PdfSaveOptions pdfOptions = new PdfSaveOptions
        {
            TextCompression = PdfTextCompression.Flate
        };

        // Merge the sample XPS files into the base document and save as PDF
        string outputPdf = "merged.pdf";
        baseDoc.MergeToPdf(sampleFiles, outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }

    static void CreateSampleXps(string filePath, Color fillColor)
    {
        XpsDocument doc = new XpsDocument();
        // Add a rectangle to the default page
        var rectGeom = doc.Utils.CreateRectangle(new RectangleF(100, 100, 300, 200));
        var path = doc.AddPath(rectGeom);
        path.Fill = doc.CreateSolidColorBrush(fillColor);
        doc.Save(filePath);
    }
}
