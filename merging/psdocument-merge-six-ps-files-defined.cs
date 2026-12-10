// Title: With PsDocument
// Description: Load PS file with PsDocument, merge six PS files defined in a string array, and save merged PDF.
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
        // Prepare sample PostScript files
        string[] psFiles = new string[6];
        for (int i = 0; i < 6; i++)
        {
            string fileName = $"ps{i + 1}.ps";
            psFiles[i] = fileName;
            string content = $"%!PS-Adobe-3.0\n/Helvetica findfont 12 scalefont setfont\n100 {700 - i * 100} moveto (File {i + 1}) show\nshowpage\n";
            File.WriteAllText(fileName, content);
        }

        // Merge the PS files into a single temporary PS file
        string mergedPsPath = "merged.ps";
        using (var writer = new StreamWriter(mergedPsPath, false))
        {
            foreach (var path in psFiles)
            {
                writer.WriteLine(File.ReadAllText(path));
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
