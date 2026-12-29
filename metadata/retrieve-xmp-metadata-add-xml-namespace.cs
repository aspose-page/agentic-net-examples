// Title: Retrieve XMP metadata
// Description: Retrieve XMP metadata, add an XML namespace, then save the EPS file including custom schema.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        string outputPath = "output_with_namespace.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register a custom XML namespace
            string prefix = "ex";
            string uri = "http://example.com/ns/1.0/";
            xmp.RegisterNamespaceUri(prefix, uri);

            // Add a property in the new namespace
            string key = $"{prefix}:Reviewer";
            if (!xmp.Contains(key))
            {
                xmp.Add(key, new XmpValue("QA"));
            }

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
