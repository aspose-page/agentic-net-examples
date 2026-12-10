// Title: Convert an array of PostScript files to a single PDF document using PdfSaveOptions with cu
// Description: Convert an array of PostScript files to a single PDF document using PdfSaveOptions with custom page size defined.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Prepare sample PostScript files
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string[] psFiles = new string[3];
        for (int i = 0; i < 3; i++)
        {
            string path = Path.Combine(dataDir, $"sample{i + 1}.ps");
            File.WriteAllText(path,
                $"%!PS-Adobe-3.0\n" +
                $"/Helvetica findfont 24 scalefont setfont\n" +
                $"100 500 moveto (Page {i + 1}) show\n" +
                $"showpage\n");
            psFiles[i] = path;
        }

        // Combine the PS files into a single document
        string combinedPath = Path.Combine(dataDir, "combined.ps");
        using (var writer = new StreamWriter(combinedPath, false))
        {
            foreach (var file in psFiles)
            {
                writer.Write(File.ReadAllText(file));
                writer.Write("\n");
            }
        }

        // Load the combined PostScript document
        var document = new PsDocument(combinedPath);

        // Define custom page size (width x height)
        var customSize = new Size(600, 800);
        var options = new PdfSaveOptions(customSize);

        // Save as a single PDF
        string outputPath = "merged.pdf";
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
