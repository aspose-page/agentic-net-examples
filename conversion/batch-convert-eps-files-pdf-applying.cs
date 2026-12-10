// Title: Batch convert EPS files to PDF while applying PdfSaveOptions with default configuration
// Description: Batch convert EPS files to PDF while applying PdfSaveOptions with default configuration.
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
        // Ensure there is at least one EPS file; create sample files if none exist.
        string[] epsFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.eps");
        if (epsFiles.Length == 0)
        {
            CreateSampleEps("sample1.eps");
            CreateSampleEps("sample2.eps");
            epsFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.eps");
        }

        foreach (string epsPath in epsFiles)
        {
            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");
            try
            {
                var document = new PsDocument(epsPath);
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

    static void CreateSampleEps(string fileName)
    {
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                            "%%BoundingBox: 0 0 200 200\n" +
                            "newpath\n" +
                            "0 0 moveto\n" +
                            "200 0 lineto\n" +
                            "200 200 lineto\n" +
                            "0 200 lineto\n" +
                            "closepath\n" +
                            "0.5 setgray fill\n" +
                            "showpage\n";
        File.WriteAllText(fileName, epsContent);
    }
}
