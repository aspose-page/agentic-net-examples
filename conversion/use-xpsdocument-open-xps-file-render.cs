// Title: Use XpsDocument to open an XPS file
// Description: Use XpsDocument to open an XPS file and render directly to PDF with default options.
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
        string xpsPath = "sample.xps";
        string pdfPath = "output.pdf";

        try
        {
            // Create a simple XPS document with one blank page
            var creator = new XpsDocument();
            creator.AddPage(true);
            creator.Save(xpsPath);

            // Open the XPS document from file
            var document = new XpsDocument(xpsPath);

            // Convert to PDF with default options
            var options = new PdfSaveOptions();
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
