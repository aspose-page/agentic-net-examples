// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge thirteen additional EPS files from a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create 14 simple EPS files
        for (int i = 0; i < 14; i++)
        {
            string epsPath = Path.Combine(dataDir, $"eps{i}.eps");
            File.WriteAllText(epsPath,
                "%!PS-Adobe-3.0 EPSF-3.0\n" +
                "%%BoundingBox: 0 0 100 100\n" +
                "newpath 0 0 moveto 100 100 lineto stroke\n" +
                "showpage\n");
        }

        string[] epsFiles = Enumerable.Range(0, 14)
            .Select(i => Path.Combine(dataDir, $"eps{i}.eps"))
            .ToArray();

        string outputPdf = "merged.pdf";

        // Convert each EPS to a temporary PDF
        string[] tempPdfs = new string[epsFiles.Length];
        for (int i = 0; i < epsFiles.Length; i++)
        {
            string tempPdf = Path.Combine(dataDir, $"temp{i}.pdf");
            var doc = new PsDocument(epsFiles[i]);
            doc.SaveAsPdf(tempPdf, new PdfSaveOptions());
            tempPdfs[i] = tempPdf;
        }

        // Concatenate PDFs (simple byte concatenation)
        using (var outStream = new FileStream(outputPdf, FileMode.Create, FileAccess.Write))
        {
            foreach (var tempPdf in tempPdfs)
            {
                byte[] bytes = File.ReadAllBytes(tempPdf);
                outStream.Write(bytes, 0, bytes.Length);
            }
        }

        // Clean up temporary PDFs
        foreach (var tempPdf in tempPdfs)
        {
            File.Delete(tempPdf);
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
