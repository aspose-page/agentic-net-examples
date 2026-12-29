// Title: Retrieve XMP metadata
// Description: Create PsDocument, retrieve XMP metadata, add a named value and an XML namespace, then save EPS with data.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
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
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register a new XML namespace
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");

            // Add a new property in the new namespace
            xmp.Add("ex:newKey", new XmpValue("NewValue"));

            // Ensure the structure exists before setting a named value
            if (!xmp.Contains("xmpTPg:MaxPageSize"))
            {
                // Create minimal structure with required fields
                xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:w", new XmpValue("0"));
                xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:h", new XmpValue("0"));
                xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            }

            // Add or update a named value inside the existing structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.eps")}");
    }
}
