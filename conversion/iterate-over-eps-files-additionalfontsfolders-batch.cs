// Title: Iterate over EPS files
// Description: Iterate over EPS files, set AdditionalFontsFolders, and batch export each to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Ensure there is at least one EPS file to process
        string[] epsFiles = Directory.GetFiles(dataDir, "*.eps");
        if (epsFiles.Length == 0)
        {
            string sampleEpsPath = Path.Combine(dataDir, "sample.eps");
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 100 100\n" +
                                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\n" +
                                "showpage\n" +
                                "%%EOF";
            File.WriteAllText(sampleEpsPath, epsContent);
            epsFiles = new string[] { sampleEpsPath };
        }

        // Create a fonts folder (can be empty)
        string fontsDir = Path.Combine(dataDir, "fonts");
        Directory.CreateDirectory(fontsDir);

        foreach (string epsPath in epsFiles)
        {
            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Configure PDF save options with additional fonts folder
            PdfSaveOptions options = new PdfSaveOptions();
            options.AdditionalFontsFolders = new string[] { fontsDir };

            // Determine output PDF path
            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");

            // Save as PDF
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
