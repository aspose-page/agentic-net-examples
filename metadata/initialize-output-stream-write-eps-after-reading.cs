// Title: Initialize output stream
// Description: Initialize output stream, write EPS after reading XMP metadata, adding array items, and changing values.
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
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change first title item if array exists, otherwise add a new title
            if (xmp.Contains("dc:title"))
                xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            else
                xmp.AddArrayItem("dc:title", new XmpValue("NewTitle"));

            // Add a new subject item to the dc:subject array
            xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));

            // Change a named value inside a structure
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));
            // Add a new named value to the same structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
