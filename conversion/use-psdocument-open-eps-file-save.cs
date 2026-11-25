// Title: Use PsDocument to open an EPS file
// Description: Use PsDocument to open an EPS file and save directly as PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string epsPath = "input.eps";
        string pdfPath = "output.pdf";

        // Create a simple EPS file if it does not exist
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 100 100\n" +
                                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath\n" +
                                "0.5 setgray fill\n" +
                                "showpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        try
        {
            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Save as PDF
            document.SaveAsPdf(pdfPath, new PdfSaveOptions());

            Console.WriteLine($"Saved {pdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
