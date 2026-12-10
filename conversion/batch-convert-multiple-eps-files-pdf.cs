// Title: Batch convert multiple EPS files to PDF by iterating through a directory
// Description: Batch convert multiple EPS files to PDF by iterating through a directory and invoking Save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputDir = "eps";
        string outputDir = "pdf";

        Directory.CreateDirectory(inputDir);
        Directory.CreateDirectory(outputDir);

        // Ensure at least one EPS file exists for demonstration
        string[] existingEps = Directory.GetFiles(inputDir, "*.eps");
        if (existingEps.Length == 0)
        {
            string sampleEpsPath = Path.Combine(inputDir, "sample.eps");
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 100 lineto stroke\nshowpage\n";
            File.WriteAllText(sampleEpsPath, epsContent);
        }

        string[] epsFiles = Directory.GetFiles(inputDir, "*.eps");
        foreach (string epsPath in epsFiles)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(epsPath);
            string pdfPath = Path.Combine(outputDir, fileNameWithoutExt + ".pdf");

            try
            {
                PsDocument document = new PsDocument(epsPath);
                document.SaveAsPdf(pdfPath, new PdfSaveOptions());
                Console.WriteLine($"Saved {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {epsPath}: {ex.Message}");
                throw;
            }
        }
    }
}
