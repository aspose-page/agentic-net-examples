// Title: Provide PostScript file paths
// Description: Provide PostScript file paths, merge them into a PDF document using PdfSaveOptions with custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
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
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Define sample PostScript file paths
        string[] psFiles = new string[]
        {
            Path.Combine("data", "sample1.ps"),
            Path.Combine("data", "sample2.ps"),
            Path.Combine("data", "sample3.ps")
        };

        // Ensure data directory exists
        Directory.CreateDirectory("data");

        // Minimal PostScript content
        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath 100 100 moveto 200 200 lineto stroke\n" +
                           "showpage\n";

        // Create sample PS files
        foreach (string path in psFiles)
        {
            File.WriteAllText(path, psContent);
        }

        // Concatenate PS files into a single combined file
        string combinedPath = Path.Combine("data", "combined.ps");
        using (var writer = new StreamWriter(combinedPath, false))
        {
            foreach (string path in psFiles)
            {
                writer.Write(File.ReadAllText(path));
                writer.WriteLine(); // Ensure separation
            }
        }

        // Load the combined PostScript document
        PsDocument document = new PsDocument(combinedPath);

        // Define custom page size (e.g., 800x600 points)
        Size customSize = new Size(800, 600);
        PdfSaveOptions options = new PdfSaveOptions(customSize);

        // Save merged PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
