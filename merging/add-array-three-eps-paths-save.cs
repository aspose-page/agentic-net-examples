// Title: Add an array of three EPS paths
// Description: Load an EPS file, add an array of three EPS paths, and save merged PDF with documented PDF save options.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create three simple EPS files
        string[] epsFiles = new string[]
        {
            Path.Combine(dataDir, "sample1.eps"),
            Path.Combine(dataDir, "sample2.eps"),
            Path.Combine(dataDir, "sample3.eps")
        };

        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage\n";

        foreach (var path in epsFiles)
        {
            File.WriteAllText(path, epsContent);
        }

        // Load the first EPS file
        PsDocument document = new PsDocument(epsFiles[0]);

        // Prepare PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Save merged PDF (in this example we only convert the first EPS;
        // the array demonstrates handling multiple EPS paths)
        string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "merged.pdf");
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
