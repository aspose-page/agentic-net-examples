// Title: Retrieve metadata
// Description: Retrieve metadata, add new XMP entry, modify two values, then set and save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
            var psDoc = new PsDocument(input);
            var xmp = psDoc.GetXmpMetadata();

            // Modify existing values
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = new XmpValue(now);

            if (xmp.Contains("dc:title"))
            {
                xmp.SetArrayItem("dc:title", 0, new XmpValue("New Title"));
            }
            else
            {
                xmp.AddArrayItem("dc:title", new XmpValue("New Title"));
            }

            // Register custom namespace and add new entry
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
            if (!xmp.Contains("ex:Reviewer"))
            {
                xmp.Add("ex:Reviewer", new XmpValue("QA"));
            }

            // Save while input stream is still open
            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                psDoc.Save(output);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
