// Title: Create a PDF from eight EPS files
// Description: Create a PDF from eight EPS files, setting custom page size to 850x1100 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create 8 simple EPS files
        for (int i = 1; i <= 8; i++)
        {
            string epsPath = Path.Combine(dataDir, $"input{i}.eps");
            using (var writer = new StreamWriter(epsPath, false))
            {
                writer.WriteLine("%!PS-Adobe-3.0 EPSF-3.0");
                writer.WriteLine("%%BoundingBox: 0 0 100 100");
                writer.WriteLine("newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke");
                writer.WriteLine("showpage");
            }
        }

        // Convert each EPS to PDF with custom page size 850x1100 points
        for (int i = 1; i <= 8; i++)
        {
            string epsPath = Path.Combine(dataDir, $"input{i}.eps");
            string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), $"output{i}.pdf");

            // Load EPS document
            var document = new PsDocument(epsPath);

            // Prepare PDF save options with custom size
            var pdfOptions = new PdfSaveOptions(new Size(850, 1100));

            // Save as PDF
            document.SaveAsPdf(pdfPath, pdfOptions);

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
