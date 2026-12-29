// Title: Initialize streams
// Description: Initialize streams, create PsDocument, add an XML namespace, and save the EPS including custom schema.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string inputPath = "data/sample.eps";
        string outputPath = "output_with_namespace.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            XmpMetadata xmp = document.GetXmpMetadata();

            // Add new XML namespace "tmp"
            xmp.RegisterNamespaceUri("tmp", "http://www.some.org/schema/tmp#");

            // Add a sample property in the new namespace
            xmp.Add("tmp:newKey", new XmpValue("NewValue"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
