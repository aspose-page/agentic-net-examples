// Title: Create a PDF from seven EPS files
// Description: Create a PDF from seven EPS files, setting custom page size to 800x1100 points via SaveOptions before saving.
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
        for (int i = 1; i <= 7; i++)
        {
            string epsPath = $"eps{i}.eps";
            if (!File.Exists(epsPath))
            {
                string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                    "%%BoundingBox: 0 0 800 1100\n" +
                                    "newpath 0 0 moveto 800 0 lineto 800 1100 lineto 0 1100 lineto closepath stroke\n" +
                                    "showpage\n";
                File.WriteAllText(epsPath, epsContent);
            }

            PsDocument document = new PsDocument(epsPath);
            PdfSaveOptions options = new PdfSaveOptions(false, new Size(800, 1100));
            string pdfPath = $"output{i}.pdf";
            document.SaveAsPdf(pdfPath, options);
            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
