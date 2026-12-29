// Title: Retrieve existing XMP metadata
// Description: Retrieve existing XMP metadata, add two new entries, modify one value, then save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify existing value
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;

            // Add two new entries
            if (!xmp.Contains("dc:rights"))
                xmp.Add("dc:rights", new XmpValue("Public domain"));

            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/1.0/");
            if (!xmp.Contains("ex:Reviewer"))
                xmp.Add("ex:Reviewer", new XmpValue("QA"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
