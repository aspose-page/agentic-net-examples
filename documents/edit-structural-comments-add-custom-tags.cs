// Title: Edit structural comments to add custom tags
// Description: Load an EPS file, edit structural comments to add custom tags, and save the EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string inputPath = Path.Combine(dataDir, "sample.eps");
        string outputPath = "output.eps";

        // Ensure a minimal EPS file exists
        if (!File.Exists(inputPath))
        {
            var minimalEps = new[]
            {
                "%!PS-Adobe-3.0 EPSF-3.0",
                "%%BoundingBox: 0 0 200 200",
                "%%EndComments",
                "%%BeginProlog",
                "%%EndProlog",
                "%%Page: 1 1",
                "newpath",
                "0 0 moveto",
                "200 0 lineto",
                "200 200 lineto",
                "0 200 lineto",
                "closepath",
                "stroke",
                "showpage",
                "%%EOF"
            };
            File.WriteAllLines(inputPath, minimalEps);
        }

        // Load the EPS file using Aspose.Page
        PsDocument document = new PsDocument(inputPath);

        // Read all lines, insert a custom structural comment
        List<string> lines = File.ReadAllLines(inputPath).ToList();
        int insertIndex = lines.FindIndex(l => l.StartsWith("%%BoundingBox"));
        if (insertIndex >= 0)
        {
            lines.Insert(insertIndex + 1, "%%CustomTag: MyValue");
        }
        else
        {
            // If no BoundingBox comment, prepend the custom tag
            lines.Insert(0, "%%CustomTag: MyValue");
        }

        // Save the modified EPS content
        File.WriteAllLines(outputPath, lines);
        Console.WriteLine($"Saved {outputPath}");
    }
}
