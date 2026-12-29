// Title: Add several named values to an XMP structure
// Description: Load an EPS file, add several named values to an XMP structure, and save the updated EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add named values to existing structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey1", new XmpValue("Value1"));
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey2", new XmpValue("Value2"));

            // Register a custom namespace and add a property
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
            xmp.Add("ex:Reviewer", new XmpValue("QA"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
