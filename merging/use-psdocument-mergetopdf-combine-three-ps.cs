// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and EPS file into a PDF with size of 650x900 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/merge/ps/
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
        try
        {
            string dataDir = "data";
            Directory.CreateDirectory(dataDir);

            // Create simple PS files
            string ps1Path = Path.Combine(dataDir, "ps1.ps");
            string ps2Path = Path.Combine(dataDir, "ps2.ps");
            string ps3Path = Path.Combine(dataDir, "ps3.ps");
            string psContent = "%!PS-Adobe-3.0\nnewpath 0 0 moveto 100 100 lineto stroke\nshowpage";
            File.WriteAllText(ps1Path, psContent);
            File.WriteAllText(ps2Path, psContent);
            File.WriteAllText(ps3Path, psContent);

            // Convert sample.tif to EPS
            string sampleTif = Path.Combine(dataDir, "sample.tif");
            string epsPath = Path.Combine(dataDir, "image.eps");
            PsDocument.SaveImageAsEps(sampleTif, epsPath, new PsSaveOptions());

            // Load the first PS document
            PsDocument document = new PsDocument(ps1Path);

            // Files to merge (the other two PS files and the EPS file)
            string[] filesForMerge = new string[] { ps2Path, ps3Path, epsPath };

            // PDF save options with page size 650x900 points
            PdfSaveOptions options = new PdfSaveOptions(true, new Size(650, 900));

            // Output PDF path
            string outputPdf = "merged.pdf";

            // Merge to PDF (correct parameter order)
            document.MergeToPdf(outputPdf, filesForMerge, options);

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
