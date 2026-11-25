// Title: Merge four EPS files into a PDF using default page dimensions
// Description: Merge four EPS files into a PDF using default page dimensions, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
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
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create four simple EPS files
        string[] epsFiles = new string[]
        {
            Path.Combine(dataDir, "eps1.eps"),
            Path.Combine(dataDir, "eps2.eps"),
            Path.Combine(dataDir, "eps3.eps"),
            Path.Combine(dataDir, "eps4.eps")
        };

        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\nshowpage\n";

        foreach (var file in epsFiles)
        {
            File.WriteAllText(file, epsContent);
        }

        // Combine EPS files into a single EPS file
        string combinedEpsPath = Path.Combine(dataDir, "combined.eps");
        using (var writer = new StreamWriter(combinedEpsPath, false))
        {
            foreach (var epsFile in epsFiles)
            {
                writer.WriteLine(File.ReadAllText(epsFile));
            }
        }

        // Load the combined EPS document
        PsDocument combinedDocument = new PsDocument(combinedEpsPath);

        // PDF save options with default settings
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Save the combined EPS as a single PDF
        string outputPdfPath = Path.Combine(dataDir, "merged.pdf");
        combinedDocument.SaveAsPdf(outputPdfPath, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
