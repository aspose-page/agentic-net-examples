// Title: Merge multiple PostScript files into a single PDF document
// Description: Merge multiple PostScript files into a single PDF document, providing an array of file paths for additional files.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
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
        // Define sample PostScript file paths
        string[] psFiles = new string[]
        {
            "data/input1.ps",
            "data/input2.ps",
            "data/input3.ps"
        };

        // Ensure data directory exists
        Directory.CreateDirectory("data");

        // Create simple PostScript content for each file
        for (int i = 0; i < psFiles.Length; i++)
        {
            string content = "%!PS-Adobe-3.0\n" +
                             "/Helvetica findfont 24 scalefont setfont\n" +
                             $"100 {700 - i * 100} moveto (Page {i + 1}) show\n" +
                             "showpage\n";
            File.WriteAllText(psFiles[i], content);
        }

        // Concatenate all PS files into a single temporary file
        string combinedPath = "combined.ps";
        using (var writer = new StreamWriter(combinedPath, false))
        {
            foreach (var file in psFiles)
            {
                writer.Write(File.ReadAllText(file));
                writer.WriteLine(); // Ensure separation
            }
        }

        // Load the combined PostScript document
        var document = new PsDocument(combinedPath);

        // Prepare PDF save options
        var pdfOptions = new PdfSaveOptions();

        // Save as PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
