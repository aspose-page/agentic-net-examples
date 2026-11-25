// Title: Set AdditionalFontsFolders
// Description: Load an EPS file, set AdditionalFontsFolders, and export to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare EPS input file
        string epsDir = Path.Combine("data");
        Directory.CreateDirectory(epsDir);
        string epsPath = Path.Combine(epsDir, "sample.eps");
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\nnewpath\n0 0 moveto\n200 200 lineto\nstroke\nshowpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Load EPS document
        PsDocument document = new PsDocument(epsPath);

        // Configure PDF save options with additional fonts folder
        PdfSaveOptions options = new PdfSaveOptions();
        options.AdditionalFontsFolders = new string[] { "fonts" };

        // Save as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
