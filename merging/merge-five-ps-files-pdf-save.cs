// Title: Merge five PS files into a PDF
// Description: Merge five PS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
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

        // Create five simple PostScript files
        string psTemplate = "%!PS-Adobe-3.0\n%%Pages: 1\n%%BoundingBox: 0 0 200 200\nnewpath 0 0 moveto 100 100 lineto stroke\nshowpage\n";
        for (int i = 1; i <= 5; i++)
        {
            string psPath = Path.Combine(dataDir, $"file{i}.ps");
            File.WriteAllText(psPath, psTemplate);
        }

        // Concatenate the PS files into one merged PS file
        string mergedPsPath = "merged.ps";
        using (var writer = new StreamWriter(mergedPsPath, false))
        {
            for (int i = 1; i <= 5; i++)
            {
                string psPath = Path.Combine(dataDir, $"file{i}.ps");
                string content = File.ReadAllText(psPath);
                writer.WriteLine(content);
            }
        }

        // Load the merged PS document and save as PDF
        var document = new PsDocument(mergedPsPath);
        var options = new PdfSaveOptions();
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
