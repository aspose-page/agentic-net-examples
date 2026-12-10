// Title: With PsDocument
// Description: Load PS file with PsDocument, merge nine additional PS files from a string array, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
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
        // Create simple PostScript content
        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath 0 0 moveto 200 200 lineto stroke\n" +
                           "showpage\n";

        // Prepare file names
        string[] psFiles = new string[10];
        for (int i = 0; i < psFiles.Length; i++)
        {
            psFiles[i] = $"ps{i + 1}.ps";
            File.WriteAllText(psFiles[i], psContent);
        }

        // Merge all PS files into one temporary file
        string mergedPsPath = "merged.ps";
        using (var writer = new StreamWriter(mergedPsPath, false))
        {
            foreach (var file in psFiles)
            {
                writer.Write(File.ReadAllText(file));
            }
        }

        // Load the merged PS document
        PsDocument document = new PsDocument(mergedPsPath);

        // Save as PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
