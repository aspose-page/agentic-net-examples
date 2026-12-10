// Title: Configure PdfSaveOptions with default settings
// Description: Load an EPS file, configure PdfSaveOptions with default settings, and save as PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string epsPath = "sample.eps";
        string pdfPath = "output.pdf";

        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage";
            File.WriteAllText(epsPath, epsContent);
        }

        PsDocument document = new PsDocument(epsPath);
        document.SaveAsPdf(pdfPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {pdfPath}");
    }
}
