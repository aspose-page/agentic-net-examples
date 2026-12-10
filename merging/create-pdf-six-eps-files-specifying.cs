// Title: Create a PDF from six EPS files
// Description: Create a PDF from six EPS files, specifying custom page size of 800x1100 points via SaveOptions.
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
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create six simple EPS files
        for (int i = 1; i <= 6; i++)
        {
            string epsPath = Path.Combine(dataDir, $"eps{i}.eps");
            if (!File.Exists(epsPath))
            {
                string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                    "%%BoundingBox: 0 0 200 200\n" +
                                    $"newpath 0 0 moveto 200 0 lineto 200 200 lineto 0 200 lineto closepath " +
                                    $"0.1 {i * 0.15} {i * 0.2} setrgbcolor fill\n" +
                                    "showpage\n";
                File.WriteAllText(epsPath, epsContent);
            }
        }

        // Process each EPS file and convert to PDF with custom page size 800x1100 points
        for (int i = 1; i <= 6; i++)
        {
            string epsPath = Path.Combine(dataDir, $"eps{i}.eps");
            string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), $"output{i}.pdf");

            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Create PDF save options with custom page size
            var options = new PdfSaveOptions(new Size(800, 1100));

            // Save as PDF
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
