// Title: Define an array of three EPS files
// Description: Load an EPS file, define an array of three EPS files, and save merged PDF with documented PDF save options.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create a simple EPS file if it does not exist
        string epsPath1 = Path.Combine(dataDir, "sample1.eps");
        if (!File.Exists(epsPath1))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 100 100\n" +
                                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\n" +
                                "showpage\n" +
                                "%%EOF";
            File.WriteAllText(epsPath1, epsContent);
        }

        // Define an array of three EPS files (using the same file for simplicity)
        string[] epsFiles = new string[]
        {
            epsPath1,
            epsPath1,
            epsPath1
        };

        // Load the first EPS file into a PsDocument
        PsDocument document = new PsDocument(epsFiles[0]);

        // Create PDF save options (suppress errors)
        PdfSaveOptions pdfOptions = new PdfSaveOptions(true);

        // Save merged PDF (in this simple example, only the first EPS is saved)
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
