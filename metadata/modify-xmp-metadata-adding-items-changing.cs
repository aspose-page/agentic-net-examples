// Title: Modify XMP metadata by adding items
// Description: Create PsDocument, modify XMP metadata by adding items and changing values, save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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
        string outputPath = "output_modified.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp["dc:title"] = new XmpValue("NewTitle");
            xmp["dc:creator"] = new XmpValue("NewCreator");

            // Add array item to dc:subject (create array if missing)
            if (!xmp.Contains("dc:subject"))
                xmp.Add("dc:subject", new XmpValue("InitialSubject"));
            xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));

            // Change named value in a structure
            if (xmp.Contains("xmpTPg:MaxPageSize"))
                xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            else
                xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            // Register custom namespace and add a custom property
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
            if (!xmp.Contains("ex:Reviewer"))
                xmp.Add("ex:Reviewer", new XmpValue("QA"));

            // Save modified EPS
            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
