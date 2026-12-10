// Title: Render it with PDF save options
// Description: Load an EPS file, render it with PDF save options, and save a local PDF document.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file
        string epsPath = "input.eps";
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                            "%%BoundingBox: 0 0 100 100\n" +
                            "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath\n" +
                            "0.5 setgray fill\n" +
                            "showpage\n";
        File.WriteAllText(epsPath, epsContent);

        // Load the EPS document
        var document = new PsDocument(epsPath);

        // Set PDF save options (default options are sufficient)
        var pdfOptions = new PdfSaveOptions();

        // Save as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, pdfOptions);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
