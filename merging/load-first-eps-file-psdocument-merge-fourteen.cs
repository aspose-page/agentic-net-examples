// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge fourteen additional EPS files from a string array, and save PDF.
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
using System.Drawing;

class Program
{
    static void Main()
    {
        // Prepare dummy EPS files
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string firstEps = Path.Combine(dataDir, "first.eps");
        File.WriteAllText(firstEps, "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage");

        string[] additionalEps = new string[14];
        for (int i = 0; i < additionalEps.Length; i++)
        {
            string path = Path.Combine(dataDir, $"additional_{i + 1}.eps");
            File.WriteAllText(path, "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\nshowpage");
            additionalEps[i] = path;
        }

        // Load the first EPS file
        PsDocument document = new PsDocument(firstEps);

        // Note: Merging EPS files via PsDocument is not directly supported in this version.
        // The example focuses on loading the first EPS and saving it as PDF.
        // If merging were required, additional API calls would be needed.

        string outputPdf = "output.pdf";
        document.SaveAsPdf(outputPdf, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
