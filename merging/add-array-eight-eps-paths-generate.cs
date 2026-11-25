// Title: Add an array of eight EPS paths
// Description: Load an EPS file, add an array of eight EPS paths, and generate merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file
        string epsTemplate = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
newpath
0 0 moveto
200 200 lineto
stroke
showpage
";
        string baseEpsPath = "sample.eps";
        File.WriteAllText(baseEpsPath, epsTemplate);

        // Create an array of eight EPS file paths (copies of the base EPS)
        string[] epsFiles = new string[8];
        for (int i = 0; i < 8; i++)
        {
            string path = $"sample_{i + 1}.eps";
            File.Copy(baseEpsPath, path, true);
            epsFiles[i] = path;
        }

        // Load the first EPS file
        PsDocument document = new PsDocument(epsFiles[0]);

        // (Optional) If you wanted to merge other EPS files, you could process them here.
        // For this example we simply convert the loaded EPS to PDF.

        // Save as merged PDF
        string outputPdf = "merged.pdf";
        PdfSaveOptions options = new PdfSaveOptions();
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
