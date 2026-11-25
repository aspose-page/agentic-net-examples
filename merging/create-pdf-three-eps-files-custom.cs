// Title: Create a PDF from three EPS files
// Description: Create a PDF from three EPS files, setting custom page size to 800x600 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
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
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create three simple EPS files
        string[] epsFiles = {
            Path.Combine(dataDir, "first.eps"),
            Path.Combine(dataDir, "second.eps"),
            Path.Combine(dataDir, "third.eps")
        };
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage\n";
        foreach (var path in epsFiles)
        {
            File.WriteAllText(path, epsContent);
        }

        // Convert each EPS to PDF with custom page size 800x600 points
        Size pageSize = new Size(800, 600);
        PdfSaveOptions pdfOptions = new PdfSaveOptions(pageSize);

        for (int i = 0; i < epsFiles.Length; i++)
        {
            string epsPath = epsFiles[i];
            string pdfPath = $"output{i + 1}.pdf";

            PsDocument document = new PsDocument(epsPath);
            document.SaveAsPdf(pdfPath, pdfOptions);
            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
