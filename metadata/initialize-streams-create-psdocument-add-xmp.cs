// Title: Initialize streams
// Description: Initialize streams, create PsDocument, add new XMP entries, modify values, and save EPS file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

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

            // Modify existing simple value
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;

            // Add new simple properties
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Double1", new XmpValue(111.11D));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Add named value to an existing structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            // Register a custom namespace and add a property under it
            if (!xmp.Contains("ex:Reviewer"))
            {
                xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
                xmp.Add("ex:Reviewer", new XmpValue("QA"));
            }

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
