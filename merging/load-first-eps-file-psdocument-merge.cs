// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge nine additional EPS files from a string array, and save PDF.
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

        // Create the first EPS file
        string firstEpsPath = Path.Combine(dataDir, "first.eps");
        File.WriteAllText(firstEpsPath, @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
newpath
0 0 moveto
200 0 lineto
200 200 lineto
0 200 lineto
closepath
0.5 setgray
fill
showpage
");

        // Create nine additional EPS files
        string[] additionalEpsPaths = new string[9];
        for (int i = 0; i < additionalEpsPaths.Length; i++)
        {
            string path = Path.Combine(dataDir, $"additional{i + 1}.eps");
            additionalEpsPaths[i] = path;
            File.WriteAllText(path, $@"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
newpath
{20 * i} {20 * i} moveto
{180 - 20 * i} {20 * i} lineto
{180 - 20 * i} {180 - 20 * i} lineto
{20 * i} {180 - 20 * i} lineto
closepath
{0.1 * (i + 1)} setgray
fill
showpage
");
        }

        // Combine EPS files into one
        string combinedEpsPath = Path.Combine(dataDir, "combined.eps");
        using (var writer = new StreamWriter(combinedEpsPath, false))
        {
            // Write the first EPS completely
            writer.Write(File.ReadAllText(firstEpsPath));

            // Append bodies of additional EPS files (skip the first line header)
            foreach (var epsPath in additionalEpsPaths)
            {
                string[] lines = File.ReadAllLines(epsPath);
                for (int i = 1; i < lines.Length; i++)
                {
                    writer.WriteLine(lines[i]);
                }
            }
        }

        // Load combined EPS with PsDocument
        var document = new PsDocument(combinedEpsPath);

        // Save as PDF
        string outputPdfPath = "output.pdf";
        var pdfOptions = new PdfSaveOptions();
        document.SaveAsPdf(outputPdfPath, pdfOptions);

        Console.WriteLine($"Saved {outputPdfPath}");
    }
}
