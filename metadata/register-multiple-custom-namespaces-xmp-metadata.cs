// Title: Register multiple custom namespaces in XMP metadata
// Description: Load an EPS file, register multiple custom namespaces in XMP metadata, and save the resulting EPS file.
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
        string inputPath = "data/sample.eps";
        string outputPath = "output.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Register custom namespaces
            xmp.RegisterNamespaceUri("ex", "http://example.com/ns/");
            xmp.RegisterNamespaceUri("my", "http://mycompany.com/schema#");

            // Add properties in the custom namespaces
            xmp.Add("ex:customKey", new XmpValue("CustomValue"));
            xmp.Add("my:anotherKey", new XmpValue("AnotherValue"));

            // Save to a new EPS file while the input stream remains open
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
