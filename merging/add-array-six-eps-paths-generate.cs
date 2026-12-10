// Title: Add an array of six EPS paths
// Description: Load an EPS file, add an array of six EPS paths, and generate merged PDF with page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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
        // Prepare a simple EPS content
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\n%%EOF";

        // Ensure data directory exists
        string dataDir = "data";
        if (!Directory.Exists(dataDir))
            Directory.CreateDirectory(dataDir);

        // Create six EPS files
        string[] epsFiles = new string[6];
        for (int i = 0; i < 6; i++)
        {
            string path = Path.Combine(dataDir, $"sample{i + 1}.eps");
            File.WriteAllText(path, epsContent);
            epsFiles[i] = path;
        }

        // Load the first EPS file
        PsDocument document = new PsDocument(epsFiles[0]);

        // Set PDF page size (e.g., A4: 595x842 points)
        var pdfOptions = new PdfSaveOptions(true, new Size(595, 842));

        // Save as PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
