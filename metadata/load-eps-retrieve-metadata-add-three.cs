// Title: Load EPS
// Description: Load EPS, retrieve metadata, add three new entries, modify simple values, then save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        try
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify existing simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp["dc:title"] = new XmpValue("Updated Title");

            // Register custom namespace if not already present
            if (!xmp.Contains("ex:Reviewer"))
                xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");

            // Add three new entries
            xmp.Add("ex:Reviewer", new XmpValue("QA Engineer"));
            xmp.Add("ex:Rating", new XmpValue(5));
            xmp.Add("ex:Comment", new XmpValue("Metadata updated by Aspose.Page example"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            input.Close();
        }
    }
}
