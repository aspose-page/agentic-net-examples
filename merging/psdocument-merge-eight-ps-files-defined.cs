// Title: With PsDocument
// Description: Load PS file with PsDocument, merge eight PS files defined in a string array, and save merged PDF.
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
        // Create eight simple PS files
        string[] psFiles = new string[8];
        for (int i = 0; i < 8; i++)
        {
            string fileName = $"ps{i + 1}.ps";
            psFiles[i] = fileName;
            string content = "%!PS-Adobe-3.0\n" +
                             "/Helvetica findfont 24 scalefont setfont\n" +
                             $"100 {100 + i * 50} moveto\n" +
                             $"({i + 1}) show\n" +
                             "showpage\n";
            File.WriteAllText(fileName, content);
        }

        // Combine the PS files into one
        string combinedPath = "combined.ps";
        using (var writer = new StreamWriter(combinedPath, false))
        {
            foreach (var path in psFiles)
            {
                writer.Write(File.ReadAllText(path));
            }
        }

        // Load the combined PS document
        var document = new PsDocument(combinedPath);

        // Save as PDF
        string pdfPath = "merged.pdf";
        document.SaveAsPdf(pdfPath, new PdfSaveOptions());

        Console.WriteLine($"Saved {pdfPath}");
    }
}
