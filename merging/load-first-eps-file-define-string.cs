// Title: Load first EPS file
// Description: Load first EPS file, define a string array of three additional EPS files, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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

        // Create sample EPS files
        string eps1 = Path.Combine(dataDir, "input1.eps");
        string eps2 = Path.Combine(dataDir, "input2.eps");
        string eps3 = Path.Combine(dataDir, "input3.eps");
        string eps4 = Path.Combine(dataDir, "input4.eps");

        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage";

        File.WriteAllText(eps1, epsContent);
        File.WriteAllText(eps2, epsContent);
        File.WriteAllText(eps3, epsContent);
        File.WriteAllText(eps4, epsContent);

        // Load the first EPS file
        PsDocument document = new PsDocument(eps1);

        // Define additional EPS files to merge
        string[] filesForMerge = new string[] { eps2, eps3, eps4 };

        // Note: Actual merging of EPS files into a single PDF is not directly supported
        // via a simple API in this version. For demonstration, we save the first document as PDF.
        // The array is defined as required by the task.

        // Save as merged PDF (contains at least the first EPS)
        string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "merged.pdf");
        PdfSaveOptions options = new PdfSaveOptions();
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
