// Title: Use PdfSaveOptions to merge multiple XPS files into a single PDF document with a custom pa
// Description: Use PdfSaveOptions to merge multiple XPS files into a single PDF document with a custom page size defined.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XPS files
            string[] xpsFiles = { "doc1.xps", "doc2.xps" };
            foreach (string path in xpsFiles)
            {
                var doc = new XpsDocument();
                // Add a blank page
                doc.AddPage();
                doc.Save(path);
                Console.WriteLine($"Created {path}");
            }

            // Set custom page size (e.g., 600x800 points)
            var options = new PdfSaveOptions
            {
                Size = new Size(600, 800)
            };

            // Merge XPS files into a single PDF with the custom page size
            var merger = new XpsDocument();
            string outputPdf = "merged.pdf";
            merger.MergeToPdf(xpsFiles, outputPdf, options);

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
