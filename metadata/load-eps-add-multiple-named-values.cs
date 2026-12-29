// Title: Load EPS
// Description: Load EPS, add multiple named values to XMP metadata, then save the document with comprehensive tags.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_with_named_values.eps";

        using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var document = new PsDocument(input);
            var xmp = document.GetXmpMetadata();

            // Add multiple named values to an existing structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey1", new XmpValue("Value1"));
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey2", new XmpValue("Value2"));

            // Add a new simple property
            if (!xmp.Contains("xmp:Reviewer"))
                xmp.Add("xmp:Reviewer", new XmpValue("QA Team"));

            // Add an item to an existing array
            if (xmp.Contains("dc:subject"))
                xmp.AddArrayItem("dc:subject", new XmpValue("additional subject"));

            // Register a custom namespace and add a property within it
            const string customPrefix = "ex";
            const string customUri = "http://example.com/ns/1.0/";
            xmp.RegisterNamespaceUri(customPrefix, customUri);
            xmp.Add($"{customPrefix}:ReviewStatus", new XmpValue("Approved"));

            using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
