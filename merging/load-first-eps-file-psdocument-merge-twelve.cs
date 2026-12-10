// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge twelve additional EPS files from a string array, and save PDF.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Simple EPS content
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\nshowpage\n";

        // Create first EPS file
        string firstEpsPath = Path.Combine(dataDir, "first.eps");
        File.WriteAllText(firstEpsPath, epsContent);

        // Create additional EPS files
        string[] additionalEpsPaths = new string[12];
        for (int i = 0; i < 12; i++)
        {
            string path = Path.Combine(dataDir, $"eps{i + 1}.eps");
            File.WriteAllText(path, epsContent);
            additionalEpsPaths[i] = path;
        }

        // Combine EPS files by concatenating their contents
        string combinedEpsPath = Path.Combine(dataDir, "combined.eps");
        using (var writer = new StreamWriter(combinedEpsPath, false))
        {
            writer.Write(File.ReadAllText(firstEpsPath));
            foreach (var epsPath in additionalEpsPaths)
            {
                writer.Write(File.ReadAllText(epsPath));
            }
        }

        // Load combined EPS with PsDocument
        var document = new PsDocument(combinedEpsPath);

        // Save as PDF
        string outputPdfPath = "output.pdf";
        document.SaveAsPdf(outputPdfPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdfPath}");
    }
}
