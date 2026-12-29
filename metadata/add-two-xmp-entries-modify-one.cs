// Title: Add two new XMP entries
// Description: Create PsDocument, add two new XMP entries, modify one existing value, and save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_with_xmp.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify an existing value (dc:title is known to exist)
            xmp["dc:title"] = new XmpValue("Modified Title");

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
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
