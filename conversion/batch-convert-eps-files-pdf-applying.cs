// Title: Batch convert EPS files to PDF while applying PdfSaveOptions with default configuration
// Description: Batch convert EPS files to PDF while applying PdfSaveOptions with default configuration.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string[] epsFiles = { "data/sample.eps", "data/sample.alt.eps", "data/sample.xmp.eps" };
        foreach (var epsPath in epsFiles)
        {
            if (!File.Exists(epsPath))
            {
                Console.WriteLine($"Input file not found: {epsPath}");
                continue;
            }

            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");
            try
            {
                var document = new PsDocument(epsPath);
                document.SaveAsPdf(pdfPath, new PdfSaveOptions());
                Console.WriteLine($"Saved {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {epsPath}: {ex.Message}");
                throw;
            }
        }
    }
}
