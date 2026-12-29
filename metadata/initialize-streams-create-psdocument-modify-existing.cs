// Title: Initialize streams
// Description: Initialize streams, create PsDocument, modify an existing XMP value, then save EPS with new data.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "modified.eps";

        using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(input);
            var xmp = document.GetXmpMetadata();

            // Modify a simple XMP value
            xmp["dc:title"] = new XmpValue("Modified Title");

            // Modify a named value inside a structure if it exists
            if (xmp.Contains("xmpTPg:MaxPageSize"))
            {
                xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            }

            using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
