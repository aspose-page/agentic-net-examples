// Title: Render its content with PDF save options
// Description: Load an XPS file, render its content with PDF save options, and save the resulting PDF file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        string inputPath = "sample.xps";
        string outputPath = "output.pdf";

        try
        {
            // Create a simple XPS document and save it to a file
            var doc = new XpsDocument();
            doc.AddPage(true);
            doc.Save(inputPath);

            // Load the XPS document from the file
            var loadedDoc = new XpsDocument(inputPath);

            // Prepare PDF save options (default options are sufficient)
            var pdfOptions = new PdfSaveOptions();

            // Save the XPS content as PDF
            loadedDoc.SaveAsPdf(outputPath, pdfOptions);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
