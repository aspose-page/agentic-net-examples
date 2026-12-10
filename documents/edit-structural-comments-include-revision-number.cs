// Title: Edit structural comments to include revision number
// Description: Load an EPS file, edit structural comments to include revision number, and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "output.eps";

        // Ensure an EPS file exists
        if (!File.Exists(inputPath))
        {
            string[] defaultContent = new string[]
            {
                "%!PS-Adobe-3.0 EPSF-3.0",
                "%%BoundingBox: 0 0 100 100",
                "%%Creator: Example",
                "%%Title: Sample EPS",
                "%%EndComments",
                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke",
                "%%EOF"
            };
            File.WriteAllLines(inputPath, defaultContent);
        }

        // Load the EPS using Aspose.Page (demonstration of loading)
        PsDocument document = new PsDocument(inputPath);
        // No modifications via Aspose.Page API for structural comments

        // Read all lines, insert revision comment after the Title line
        string[] lines = File.ReadAllLines(inputPath);
        using (var writer = new StreamWriter(outputPath, false))
        {
            for (int i = 0; i < lines.Length; i++)
            {
                writer.WriteLine(lines[i]);
                if (lines[i].StartsWith("%%Title:", StringComparison.OrdinalIgnoreCase))
                {
                    writer.WriteLine("%%Revision: 1");
                }
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
