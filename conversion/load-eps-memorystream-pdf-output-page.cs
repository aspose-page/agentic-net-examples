// Title: Load EPS from a MemoryStream
// Description: Load EPS from a MemoryStream, set the PDF output page size in save options, and save a PDF file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Minimal EPS content
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\nnewpath 0 0 moveto 200 0 lineto 200 200 lineto 0 200 lineto closepath stroke\n%%EOF";
        byte[] epsBytes = System.Text.Encoding.ASCII.GetBytes(epsContent);

        // Load EPS from MemoryStream
        using (var epsStream = new MemoryStream(epsBytes))
        {
            var document = new PsDocument(epsStream);

            // Set PDF page size (e.g., 595x842 points)
            var pdfOptions = new PdfSaveOptions(new Size(595, 842));

            string outputPath = "output.pdf";

            try
            {
                document.SaveAsPdf(outputPath, pdfOptions);
                Console.WriteLine($"Saved {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
